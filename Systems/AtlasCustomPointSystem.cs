#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

using System;
using System.Collections.Generic;
using System.Linq;
using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Atlas.Systems;

public sealed class AtlasCustomPointSystem : ModSystem
{
    private static readonly List<AtlasCustomPointInfo> Points = [];
    private static int _nextId = 1;
    private static int _nextOrder;

    public static int Version { get; private set; }

    public override void ClearWorld()
    {
        Points.Clear();
        _nextId = 1;
        _nextOrder = 0;
        Version++;
    }

    public override void SaveWorldData(TagCompound tag)
    {
        if (Points.Count == 0)
        {
            return;
        }

        tag["nextId"] = _nextId;
        tag["nextOrder"] = _nextOrder;
        tag["points"] = Points
            .OrderBy(static point => point.Order)
            .Select(ToTag)
            .ToList();
    }

    public override void LoadWorldData(TagCompound tag)
    {
        Points.Clear();
        _nextId = tag.ContainsKey("nextId")
            ? Math.Max(1, tag.GetInt("nextId"))
            : 1;
        _nextOrder = tag.ContainsKey("nextOrder")
            ? Math.Max(0, tag.GetInt("nextOrder"))
            : 0;

        if (!tag.ContainsKey("points"))
        {
            Version++;
            return;
        }

        foreach (var pointTag in tag.GetList<TagCompound>("points"))
        {
            var point = FromTag(pointTag);
            if (point is null)
            {
                continue;
            }

            Points.Add(point);
            _nextId = Math.Max(_nextId, point.Id + 1);
            _nextOrder = Math.Max(_nextOrder, point.Order + 1);
        }

        Version++;
    }

    public static List<AtlasCustomPointInfo> GetPoints()
    {
        return Points
            .OrderBy(static point => point.Order)
            .ToList();
    }

    public static List<AtlasCustomPointInfo> GetVisiblePoints()
    {
        return Points
            .Where(AtlasMultiplayerSystem.ShouldShowPoint)
            .OrderBy(static point => point.Order)
            .ToList();
    }

    public static int GetNextPointNumber()
    {
        var usedNumbers = Points
            .Select(static point => TryGetDefaultMarkerNumber(point.Name, out var number) ? number : 0)
            .Where(static number => number > 0)
            .ToHashSet();

        var number = 1;
        while (usedNumbers.Contains(number))
        {
            number++;
        }

        return number;
    }

    public static bool CanCreatePoint()
    {
        return AtlasMultiplayerSystem.CanCreatePoint();
    }

    public static bool CanEditPoint(AtlasCustomPointInfo point)
    {
        return AtlasMultiplayerSystem.CanEditPoint(point);
    }

    public static void RequestAddPoint(
        string name,
        Vector2 worldPosition,
        string iconKey,
        bool hidden,
        bool shared)
    {
        if (!CanCreatePoint())
        {
            return;
        }

        if (Main.netMode == Terraria.ID.NetmodeID.MultiplayerClient)
        {
            AtlasMultiplayerSystem.RequestCreateMarker(name, worldPosition, iconKey, hidden, shared);
            return;
        }

        CreatePointFromAuthority(
            name,
            worldPosition,
            iconKey,
            hidden,
            shared,
            AtlasMultiplayerSystem.LocalIdentityId,
            Main.LocalPlayer?.name ?? string.Empty);
    }

    public static bool RequestUpdatePoint(
        int id,
        string name,
        string iconKey,
        bool hidden,
        bool shared)
    {
        if (!TryGetPoint(id, out var point) || !CanEditPoint(point))
        {
            return false;
        }

        if (Main.netMode != Terraria.ID.NetmodeID.MultiplayerClient)
            return UpdatePointFromAuthority(id, name, iconKey, hidden, shared);
        AtlasMultiplayerSystem.RequestUpdateMarker(id, name, iconKey, hidden, shared);
        return true;

    }

    public static bool RequestRemovePoint(int id)
    {
        if (!TryGetPoint(id, out var point) || !CanEditPoint(point))
        {
            return false;
        }

        if (Main.netMode != Terraria.ID.NetmodeID.MultiplayerClient) return RemovePointFromAuthority(id);
        AtlasMultiplayerSystem.RequestDeleteMarker(id);
        return true;

    }

    public static AtlasCustomPointInfo CreatePointFromAuthority(
        string name,
        Vector2 worldPosition,
        string iconKey,
        bool hidden,
        bool shared,
        string creatorIdentityId,
        string creatorDisplayName)
    {
        var point = new AtlasCustomPointInfo(
            _nextId++,
            NormalizeName(name),
            worldPosition,
            AtlasCustomMarkerIconCatalog.NormalizeKey(iconKey),
            hidden,
            _nextOrder++,
            creatorIdentityId.Trim(),
            NormalizeCreatorDisplayName(creatorDisplayName),
            shared);

        Points.Add(point);
        Version++;
        return point;
    }

    public static bool UpdatePointFromAuthority(
        int id,
        string name,
        string iconKey,
        bool hidden,
        bool shared)
    {
        var index = Points.FindIndex(point => point.Id == id);
        if (index < 0)
        {
            return false;
        }

        var point = Points[index];
        Points[index] = point with
        {
            Name = NormalizeName(name),
            IconKey = AtlasCustomMarkerIconCatalog.NormalizeKey(iconKey),
            Hidden = hidden,
            Shared = shared
        };
        Version++;
        return true;
    }

    public static bool RemovePointFromAuthority(int id)
    {
        var removed = Points.RemoveAll(point => point.Id == id) > 0;
        if (removed)
        {
            Version++;
        }

        return removed;
    }

    public static bool TryGetPoint(int id, out AtlasCustomPointInfo point)
    {
        foreach (var candidate in Points.Where(candidate => candidate.Id == id))
        {
            point = candidate;
            return true;
        }

        point = null!;
        return false;
    }

    public static void ApplyNetworkSnapshot(List<AtlasCustomPointInfo> points)
    {
        Points.Clear();
        Points.AddRange(points.OrderBy(static point => point.Order));
        _nextId = Points.Count == 0 ? 1 : Points.Max(static point => point.Id) + 1;
        _nextOrder = Points.Count == 0 ? 0 : Points.Max(static point => point.Order) + 1;
        Version++;
    }

    public static void NotifyVisibilityChanged()
    {
        Version++;
    }

    private static string NormalizeName(string name)
    {
        name = name.Trim();
        return name.Length == 0
            ? "Marker"
            : name;
    }

    private static string NormalizeCreatorDisplayName(string creatorDisplayName)
    {
        creatorDisplayName = creatorDisplayName.Trim();
        return creatorDisplayName.Length == 0 ? "Unknown" : creatorDisplayName;
    }

    private static bool TryGetDefaultMarkerNumber(string name, out int number)
    {
        number = 0;
        name = name.Trim();
        foreach (var prefix in GetDefaultMarkerPrefixes())
        {
            if (!name.StartsWith(prefix, StringComparison.Ordinal)
                || !int.TryParse(name[prefix.Length..], out number)
                || number <= 0)
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private static IEnumerable<string> GetDefaultMarkerPrefixes()
    {
        yield return Language.GetTextValue("Mods.Atlas.UI.CustomPoints.DefaultName", string.Empty);
        yield return "Marker ";
        yield return "\u041c\u0435\u0442\u043a\u0430 ";
    }

    private static TagCompound ToTag(AtlasCustomPointInfo point)
    {
        return new TagCompound
        {
            ["id"] = point.Id,
            ["name"] = point.Name,
            ["x"] = point.WorldPosition.X,
            ["y"] = point.WorldPosition.Y,
            ["iconKey"] = point.IconKey,
            ["hidden"] = point.Hidden,
            ["order"] = point.Order,
            ["creatorIdentityId"] = point.CreatorIdentityId,
            ["creatorDisplayName"] = point.CreatorDisplayName,
            ["shared"] = point.Shared
        };
    }

    private static AtlasCustomPointInfo? FromTag(TagCompound tag)
    {
        var id = tag.GetInt("id");
        var x = tag.GetFloat("x");
        var y = tag.GetFloat("y");
        if (id <= 0 || !IsValidWorldPosition(x, y))
        {
            return null;
        }

        var name = tag.GetString("name").Trim();
        if (name.Length == 0)
        {
            name = "Marker";
        }

        return new AtlasCustomPointInfo(
            id,
            name,
            new Vector2(x, y),
            AtlasCustomMarkerIconCatalog.NormalizeKey(tag.GetString("iconKey")),
            tag.GetBool("hidden"),
            tag.GetInt("order"),
            tag.GetString("creatorIdentityId").Trim(),
            NormalizeCreatorDisplayName(tag.GetString("creatorDisplayName")),
            tag.GetBool("shared"));
    }

    private static bool IsValidWorldPosition(float x, float y)
    {
        return !float.IsNaN(x)
            && !float.IsNaN(y)
            && x >= 0f
            && y >= 0f
            && x < Main.maxTilesX * 16f
            && y < Main.maxTilesY * 16f;
    }

}
#pragma warning restore CS8632
