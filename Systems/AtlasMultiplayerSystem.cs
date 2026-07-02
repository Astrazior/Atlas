using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Atlas.Configs;
using Atlas.Data.Models;
using Atlas.Networking;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;
using Terraria.ModLoader.IO;

namespace Atlas.Systems;

public sealed class AtlasMultiplayerSystem : ModSystem
{
    private static readonly Dictionary<int, AtlasPlayerIdentity> ServerIdentitiesBySlot = [];
    private static readonly Dictionary<string, AtlasMultiplayerRole> RolesByIdentityId = [];
    private static readonly List<AtlasPlayerIdentity> ClientPlayerIdentities = [];

    private static string _localIdentityId = string.Empty;
    private static AtlasMultiplayerRole _localRole = AtlasMultiplayerRole.ManageAllMarkers;
    private static bool _localPlayerIsHost = true;

    public static int Version { get; private set; }

    public override void ClearWorld()
    {
        ServerIdentitiesBySlot.Clear();
        ClientPlayerIdentities.Clear();
        RolesByIdentityId.Clear();
        _localIdentityId = string.Empty;
        _localRole = AtlasMultiplayerRole.ManageAllMarkers;
        _localPlayerIsHost = true;
        Version++;
    }

    public override void SaveWorldData(TagCompound tag)
    {
        if (RolesByIdentityId.Count == 0)
        {
            return;
        }

        tag["multiplayerRoles"] = RolesByIdentityId
            .OrderBy(static pair => pair.Key, StringComparer.Ordinal)
            .Select(static pair => new TagCompound
            {
                ["identityId"] = pair.Key,
                ["role"] = pair.Value.ToString()
            })
            .ToList();
    }

    public override void LoadWorldData(TagCompound tag)
    {
        RolesByIdentityId.Clear();
        if (!tag.ContainsKey("multiplayerRoles"))
        {
            Version++;
            return;
        }

        foreach (var roleTag in tag.GetList<TagCompound>("multiplayerRoles"))
        {
            var identityId = NormalizeIdentityId(roleTag.GetString("identityId"));
            if (identityId.Length == 0
                || !Enum.TryParse(roleTag.GetString("role"), out AtlasMultiplayerRole role))
            {
                continue;
            }

            RolesByIdentityId[identityId] = role;
        }

        Version++;
    }

    public static string LocalIdentityId => EnsureLocalIdentityId();

    public static bool ShowMarkerOwners => ModContent.GetInstance<AtlasClientConfig>().ShowMarkerOwners;

    public static bool ShowOtherPlayersMarkers => ModContent.GetInstance<AtlasClientConfig>().ShowOtherPlayersMarkers;

    public static bool LocalPlayerIsHost =>
        Main.netMode != NetmodeID.MultiplayerClient
        || _localPlayerIsHost;

    public static void RegisterLocalPlayer()
    {
        var identityId = EnsureLocalIdentityId();
        var playerName = Main.LocalPlayer?.name ?? string.Empty;

        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            _localRole = AtlasMultiplayerRole.OwnMarkers;
            _localPlayerIsHost = false;
            ClientPlayerIdentities.Clear();
            Version++;
            SendIdentityHello(identityId, playerName);
            return;
        }

        _localRole = AtlasMultiplayerRole.ManageAllMarkers;
        _localPlayerIsHost = true;
        ClientPlayerIdentities.Clear();
        ClientPlayerIdentities.Add(new AtlasPlayerIdentity(
            identityId,
            NormalizeDisplayName(playerName, Main.myPlayer),
            Main.myPlayer,
            AtlasMultiplayerRole.ManageAllMarkers,
            true));
        Version++;
    }

    public static void UnregisterPlayer(int playerSlot)
    {
        if (Main.netMode != NetmodeID.Server || !ServerIdentitiesBySlot.Remove(playerSlot))
        {
            return;
        }

        Version++;
        SendPermissionSnapshotToAll();
    }

    public static List<AtlasPlayerIdentity> GetActivePlayerIdentities()
    {
        if (Main.netMode == NetmodeID.Server)
        {
            PruneDisconnectedServerIdentities();
            return ServerIdentitiesBySlot.Values
                .OrderBy(static identity => identity.PlayerSlot)
                .ToList();
        }

        if (ClientPlayerIdentities.Count > 0)
        {
            return ClientPlayerIdentities
                .OrderBy(static identity => identity.PlayerSlot)
                .ToList();
        }

        return
        [
            new AtlasPlayerIdentity(
                LocalIdentityId,
                NormalizeDisplayName(Main.LocalPlayer?.name ?? string.Empty, Main.myPlayer),
                Main.myPlayer,
                Main.netMode == NetmodeID.MultiplayerClient ? _localRole : AtlasMultiplayerRole.ManageAllMarkers,
                Main.netMode != NetmodeID.MultiplayerClient || _localPlayerIsHost)
        ];
    }

    public static bool IsOwnPoint(AtlasCustomPointInfo point)
    {
        return !string.IsNullOrWhiteSpace(point.CreatorIdentityId)
            && string.Equals(point.CreatorIdentityId, LocalIdentityId, StringComparison.Ordinal);
    }

    public static bool ShouldShowPoint(AtlasCustomPointInfo point)
    {
        if (IsOwnPoint(point))
        {
            return true;
        }

        return point.Shared && ShowOtherPlayersMarkers;
    }

    public static bool CanCreatePoint()
    {
        return Main.netMode == NetmodeID.SinglePlayer || _localRole != AtlasMultiplayerRole.ViewOnly;
    }

    public static bool CanEditPoint(AtlasCustomPointInfo point)
    {
        if (Main.netMode == NetmodeID.SinglePlayer)
        {
            return true;
        }

        return _localRole == AtlasMultiplayerRole.ManageAllMarkers
            || _localRole == AtlasMultiplayerRole.OwnMarkers && IsOwnPoint(point);
    }

    public static void ToggleShowMarkerOwners()
    {
        SaveClientConfigChange(config => config.ShowMarkerOwners = !config.ShowMarkerOwners);
        AtlasCustomPointSystem.NotifyVisibilityChanged();
        Version++;
    }

    public static void ToggleShowOtherPlayersMarkers()
    {
        SaveClientConfigChange(config => config.ShowOtherPlayersMarkers = !config.ShowOtherPlayersMarkers);
        AtlasCustomPointSystem.NotifyVisibilityChanged();
        Version++;
    }

    public static void SetPlayerRole(string identityId, AtlasMultiplayerRole role)
    {
        identityId = NormalizeIdentityId(identityId);
        if (identityId.Length == 0 || !LocalPlayerIsHost)
        {
            return;
        }

        if (Main.netMode == NetmodeID.MultiplayerClient)
        {
            SendPermissionChangeRequest(identityId, role);
            return;
        }

        SetRole(identityId, role);
    }

    public static void RequestCreateMarker(
        string name,
        Vector2 worldPosition,
        string iconKey,
        bool hidden,
        bool shared)
    {
        var packet = ModContent.GetInstance<Atlas>().GetPacket();
        packet.Write((byte)AtlasPacketType.CreateMarkerRequest);
        WriteMarkerPayload(packet, name, worldPosition, iconKey, hidden, shared);
        packet.Send();
    }

    public static void RequestUpdateMarker(
        int id,
        string name,
        string iconKey,
        bool hidden,
        bool shared)
    {
        var packet = ModContent.GetInstance<Atlas>().GetPacket();
        packet.Write((byte)AtlasPacketType.UpdateMarkerRequest);
        packet.Write(id);
        packet.Write(name);
        packet.Write(iconKey);
        packet.Write(hidden);
        packet.Write(shared);
        packet.Send();
    }

    public static void RequestDeleteMarker(int id)
    {
        var packet = ModContent.GetInstance<Atlas>().GetPacket();
        packet.Write((byte)AtlasPacketType.DeleteMarkerRequest);
        packet.Write(id);
        packet.Send();
    }

    public static void HandlePacket(BinaryReader reader, int whoAmI)
    {
        var packetType = (AtlasPacketType)reader.ReadByte();
        switch (packetType)
        {
            case AtlasPacketType.IdentityHello:
                HandleIdentityHello(reader, whoAmI);
                break;
            case AtlasPacketType.FullMarkerSync:
                HandleFullMarkerSync(reader);
                break;
            case AtlasPacketType.CreateMarkerRequest:
                HandleCreateMarkerRequest(reader, whoAmI);
                break;
            case AtlasPacketType.UpdateMarkerRequest:
                HandleUpdateMarkerRequest(reader, whoAmI);
                break;
            case AtlasPacketType.DeleteMarkerRequest:
                HandleDeleteMarkerRequest(reader, whoAmI);
                break;
            case AtlasPacketType.PermissionSnapshot:
                HandlePermissionSnapshot(reader);
                break;
            case AtlasPacketType.PermissionChangeRequest:
                HandlePermissionChangeRequest(reader, whoAmI);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public static void BroadcastMarkers()
    {
        if (Main.netMode != NetmodeID.Server)
        {
            return;
        }

        PruneDisconnectedServerIdentities();
        foreach (var identity in ServerIdentitiesBySlot.Values)
        {
            SendFullMarkerSync(identity.PlayerSlot);
        }
    }

    private static void HandleIdentityHello(BinaryReader reader, int whoAmI)
    {
        if (Main.netMode != NetmodeID.Server)
        {
            return;
        }

        var identityId = NormalizeIdentityId(reader.ReadString());
        var displayName = NormalizeDisplayName(reader.ReadString(), whoAmI);
        if (identityId.Length == 0)
        {
            return;
        }

        ServerIdentitiesBySlot[whoAmI] = new AtlasPlayerIdentity(
            identityId,
            displayName,
            whoAmI,
            GetRoleForServerPlayer(whoAmI, identityId),
            IsHostSlot(whoAmI));

        Version++;
        SendFullMarkerSync(whoAmI);
        SendPermissionSnapshotToAll();
    }

    private static void HandleCreateMarkerRequest(BinaryReader reader, int whoAmI)
    {
        var name = reader.ReadString();
        var worldPosition = new Vector2(reader.ReadSingle(), reader.ReadSingle());
        var iconKey = reader.ReadString();
        var hidden = reader.ReadBoolean();
        var shared = reader.ReadBoolean();

        if (Main.netMode != NetmodeID.Server || !TryGetServerIdentity(whoAmI, out var identity))
        {
            return;
        }

        if (identity.Role == AtlasMultiplayerRole.ViewOnly)
        {
            SendFullMarkerSync(whoAmI);
            return;
        }

        AtlasCustomPointSystem.CreatePointFromAuthority(
            name,
            worldPosition,
            iconKey,
            hidden,
            shared,
            identity.IdentityId,
            identity.DisplayName);
        BroadcastMarkers();
    }

    private static void HandleUpdateMarkerRequest(BinaryReader reader, int whoAmI)
    {
        var id = reader.ReadInt32();
        var name = reader.ReadString();
        var iconKey = reader.ReadString();
        var hidden = reader.ReadBoolean();
        var shared = reader.ReadBoolean();

        if (Main.netMode != NetmodeID.Server
            || !TryGetServerIdentity(whoAmI, out var identity)
            || !AtlasCustomPointSystem.TryGetPoint(id, out var point)
            || !CanServerEditPoint(identity, point))
        {
            SendFullMarkerSync(whoAmI);
            return;
        }

        AtlasCustomPointSystem.UpdatePointFromAuthority(id, name, iconKey, hidden, shared);
        BroadcastMarkers();
    }

    private static void HandleDeleteMarkerRequest(BinaryReader reader, int whoAmI)
    {
        var id = reader.ReadInt32();

        if (Main.netMode != NetmodeID.Server
            || !TryGetServerIdentity(whoAmI, out var identity)
            || !AtlasCustomPointSystem.TryGetPoint(id, out var point)
            || !CanServerEditPoint(identity, point))
        {
            SendFullMarkerSync(whoAmI);
            return;
        }

        AtlasCustomPointSystem.RemovePointFromAuthority(id);
        BroadcastMarkers();
    }

    private static void HandleFullMarkerSync(BinaryReader reader)
    {
        if (Main.netMode == NetmodeID.Server)
        {
            return;
        }

        var count = reader.ReadInt32();
        var points = new List<AtlasCustomPointInfo>(count);
        for (var i = 0; i < count; i++)
        {
            points.Add(ReadPoint(reader));
        }

        AtlasCustomPointSystem.ApplyNetworkSnapshot(points);
    }

    private static void HandlePermissionSnapshot(BinaryReader reader)
    {
        if (Main.netMode == NetmodeID.Server)
        {
            return;
        }

        _localRole = (AtlasMultiplayerRole)reader.ReadByte();
        _localPlayerIsHost = reader.ReadBoolean();
        ClientPlayerIdentities.Clear();

        var count = reader.ReadInt32();
        for (var i = 0; i < count; i++)
        {
            ClientPlayerIdentities.Add(new AtlasPlayerIdentity(
                reader.ReadString(),
                reader.ReadString(),
                reader.ReadInt32(),
                (AtlasMultiplayerRole)reader.ReadByte(),
                reader.ReadBoolean()));
        }

        Version++;
    }

    private static void HandlePermissionChangeRequest(BinaryReader reader, int whoAmI)
    {
        if (Main.netMode != NetmodeID.Server
            || !TryGetServerIdentity(whoAmI, out var requester)
            || !requester.IsHost)
        {
            return;
        }

        var identityId = NormalizeIdentityId(reader.ReadString());
        var role = (AtlasMultiplayerRole)reader.ReadByte();
        if (identityId.Length == 0)
        {
            return;
        }

        SetRole(identityId, role);
        SendPermissionSnapshotToAll();
    }

    private static void SendIdentityHello(string identityId, string displayName)
    {
        var packet = ModContent.GetInstance<Atlas>().GetPacket();
        packet.Write((byte)AtlasPacketType.IdentityHello);
        packet.Write(identityId);
        packet.Write(displayName);
        packet.Send();
    }

    private static void SendPermissionChangeRequest(string identityId, AtlasMultiplayerRole role)
    {
        var packet = ModContent.GetInstance<Atlas>().GetPacket();
        packet.Write((byte)AtlasPacketType.PermissionChangeRequest);
        packet.Write(identityId);
        packet.Write((byte)role);
        packet.Send();
    }

    private static void SaveClientConfigChange(Action<AtlasClientConfig> applyChange)
    {
        var config = ModContent.GetInstance<AtlasClientConfig>();
        var pendingConfig = (AtlasClientConfig)ConfigManager.GeneratePopulatedClone(config);
        applyChange(pendingConfig);
        config.SaveChanges(pendingConfig, static (_, _) => { }, silent: true, broadcast: false);
    }

    private static void SendFullMarkerSync(int toClient)
    {
        if (Main.netMode != NetmodeID.Server || !TryGetServerIdentity(toClient, out var identity))
        {
            return;
        }

        var points = AtlasCustomPointSystem.GetPoints()
            .Where(point => ShouldSendPointToIdentity(point, identity))
            .ToList();
        var packet = ModContent.GetInstance<Atlas>().GetPacket();
        packet.Write((byte)AtlasPacketType.FullMarkerSync);
        packet.Write(points.Count);

        foreach (var point in points)
        {
            WritePoint(packet, point);
        }

        packet.Send(toClient);
    }

    private static void SendPermissionSnapshotToAll()
    {
        if (Main.netMode != NetmodeID.Server)
        {
            return;
        }

        PruneDisconnectedServerIdentities();
        foreach (var identity in ServerIdentitiesBySlot.Values)
        {
            SendPermissionSnapshot(identity.PlayerSlot);
        }
    }

    private static void SendPermissionSnapshot(int toClient)
    {
        if (!TryGetServerIdentity(toClient, out var receiver))
        {
            return;
        }

        var identities = ServerIdentitiesBySlot.Values
            .OrderBy(static identity => identity.PlayerSlot)
            .ToList();
        var packet = ModContent.GetInstance<Atlas>().GetPacket();
        packet.Write((byte)AtlasPacketType.PermissionSnapshot);
        packet.Write((byte)receiver.Role);
        packet.Write(receiver.IsHost);
        packet.Write(identities.Count);

        foreach (var identity in identities)
        {
            packet.Write(identity.IdentityId);
            packet.Write(identity.DisplayName);
            packet.Write(identity.PlayerSlot);
            packet.Write((byte)identity.Role);
            packet.Write(identity.IsHost);
        }

        packet.Send(toClient);
    }

    private static void WriteMarkerPayload(
        BinaryWriter writer,
        string name,
        Vector2 worldPosition,
        string iconKey,
        bool hidden,
        bool shared)
    {
        writer.Write(name);
        writer.Write(worldPosition.X);
        writer.Write(worldPosition.Y);
        writer.Write(iconKey);
        writer.Write(hidden);
        writer.Write(shared);
    }

    private static void WritePoint(BinaryWriter writer, AtlasCustomPointInfo point)
    {
        writer.Write(point.Id);
        writer.Write(point.Name);
        writer.Write(point.WorldPosition.X);
        writer.Write(point.WorldPosition.Y);
        writer.Write(point.IconKey);
        writer.Write(point.Hidden);
        writer.Write(point.Order);
        writer.Write(point.CreatorIdentityId);
        writer.Write(point.CreatorDisplayName);
        writer.Write(point.Shared);
    }

    private static AtlasCustomPointInfo ReadPoint(BinaryReader reader)
    {
        return new AtlasCustomPointInfo(
            reader.ReadInt32(),
            reader.ReadString(),
            new Vector2(reader.ReadSingle(), reader.ReadSingle()),
            reader.ReadString(),
            reader.ReadBoolean(),
            reader.ReadInt32(),
            reader.ReadString(),
            reader.ReadString(),
            reader.ReadBoolean());
    }

    private static bool TryGetServerIdentity(int playerSlot, out AtlasPlayerIdentity identity)
    {
        if (ServerIdentitiesBySlot.TryGetValue(playerSlot, out identity))
        {
            if (IsActivePlayerSlot(playerSlot))
            {
                return true;
            }

            ServerIdentitiesBySlot.Remove(playerSlot);
            Version++;
            identity = default;
            return false;
        }

        if (!IsActivePlayerSlot(playerSlot))
        {
            identity = default;
            return false;
        }

        var identityId = $"slot:{playerSlot}";
        identity = new AtlasPlayerIdentity(
            identityId,
            NormalizeDisplayName(Main.player[playerSlot].name, playerSlot),
            playerSlot,
            GetRoleForServerPlayer(playerSlot, identityId),
            IsHostSlot(playerSlot));
        ServerIdentitiesBySlot[playerSlot] = identity;
        return true;
    }

    private static void PruneDisconnectedServerIdentities()
    {
        var removed = false;
        foreach (var playerSlot in ServerIdentitiesBySlot.Keys.ToArray())
        {
            if (IsActivePlayerSlot(playerSlot))
            {
                continue;
            }

            ServerIdentitiesBySlot.Remove(playerSlot);
            removed = true;
        }

        if (removed)
        {
            Version++;
        }
    }

    private static bool IsActivePlayerSlot(int playerSlot)
    {
        return playerSlot is >= 0 and < Main.maxPlayers
               && Main.player[playerSlot] is { active: true };
    }

    private static bool CanServerEditPoint(AtlasPlayerIdentity identity, AtlasCustomPointInfo point)
    {
        return identity.Role == AtlasMultiplayerRole.ManageAllMarkers
            || (identity.Role == AtlasMultiplayerRole.OwnMarkers
                && !string.IsNullOrWhiteSpace(point.CreatorIdentityId)
                && string.Equals(point.CreatorIdentityId, identity.IdentityId, StringComparison.Ordinal));
    }

    private static bool ShouldSendPointToIdentity(AtlasCustomPointInfo point, AtlasPlayerIdentity identity)
    {
        return point.Shared
            || (!string.IsNullOrWhiteSpace(point.CreatorIdentityId)
                && string.Equals(point.CreatorIdentityId, identity.IdentityId, StringComparison.Ordinal));
    }

    private static AtlasMultiplayerRole GetKnownRole(string identityId)
    {
        if (Main.netMode == NetmodeID.Server)
        {
            return RolesByIdentityId.GetValueOrDefault(identityId, AtlasMultiplayerRole.OwnMarkers);
        }

        var identity = ClientPlayerIdentities.FirstOrDefault(identity =>
            string.Equals(identity.IdentityId, identityId, StringComparison.Ordinal));
        return string.IsNullOrEmpty(identity.IdentityId)
            ? RolesByIdentityId.GetValueOrDefault(identityId, AtlasMultiplayerRole.OwnMarkers)
            : identity.Role;
    }

    private static AtlasMultiplayerRole GetRoleForServerPlayer(int playerSlot, string identityId)
    {
        return IsHostSlot(playerSlot)
            ? AtlasMultiplayerRole.ManageAllMarkers
            : GetKnownRole(identityId);
    }

    private static void SetRole(string identityId, AtlasMultiplayerRole role)
    {
        RolesByIdentityId[identityId] = role;

        foreach (var (slot, identity) in ServerIdentitiesBySlot.ToArray())
        {
            if (!string.Equals(identity.IdentityId, identityId, StringComparison.Ordinal))
            {
                continue;
            }

            ServerIdentitiesBySlot[slot] = identity with
            {
                Role = GetRoleForServerPlayer(slot, identityId)
            };
        }

        Version++;
    }

    private static bool IsHostSlot(int playerSlot)
    {
        return playerSlot == 0;
    }

    private static string EnsureLocalIdentityId()
    {
        var localPlayer = Main.LocalPlayer;
        if (localPlayer is not null && localPlayer.active)
        {
            _localIdentityId = localPlayer.GetModPlayer<AtlasMultiplayerPlayer>().EnsureIdentityId();
            return _localIdentityId;
        }

        if (_localIdentityId.Length == 0)
        {
            _localIdentityId = Guid.NewGuid().ToString("N");
        }

        return _localIdentityId;
    }

    private static string NormalizeIdentityId(string identityId)
    {
        return identityId.Trim();
    }

    private static string NormalizeDisplayName(string displayName, int playerSlot)
    {
        displayName = displayName.Trim();
        return displayName.Length == 0 ? $"Player {playerSlot + 1}" : displayName;
    }
}
