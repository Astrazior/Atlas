using System.Collections.Generic;
using Atlas.Data.Models;
using Atlas.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;

namespace Atlas.Data.Resolvers;

public static class AtlasPlayerPointResolver
{
    private const int TileSize = 16;

    public static List<AtlasPlayerPointInfo> Resolve()
    {
        var player = Main.LocalPlayer;
        var points = ResolveActivePlayerPositions(includeLocalPlayer: true);

        points.Add(CreateTilePoint(
                AtlasPlayerPointKind.WorldSpawn,
                "Mods.Atlas.UI.PlayerPoints.WorldSpawn",
                Main.spawnTileX,
                Main.spawnTileY,
                ItemID.RecallPotion,
                AtlasPlayerPointIconKind.SpawnPoint));

        if (player is { SpawnX: >= 0, SpawnY: >= 0 })
        {
            points.Add(CreateTilePoint(
                AtlasPlayerPointKind.BedSpawn,
                "Mods.Atlas.UI.PlayerPoints.BedSpawn",
                player.SpawnX,
                player.SpawnY,
                ItemID.Bed,
                AtlasPlayerPointIconKind.SpawnBed));
        }

        if (player.PotionOfReturnHomePosition is { } returnHomePosition)
        {
            points.Add(CreateWorldPoint(
                AtlasPlayerPointKind.ReturnPortalHome,
                "Mods.Atlas.UI.PlayerPoints.ReturnPortalHome",
                returnHomePosition,
                ItemID.PotionOfReturn,
                AtlasPlayerPointIconKind.ReturnPortalHome));
        }

        if (player.PotionOfReturnOriginalUsePosition is { } returnOriginalPosition)
        {
            points.Add(CreateWorldPoint(
                AtlasPlayerPointKind.ReturnPortalOriginal,
                "Mods.Atlas.UI.PlayerPoints.ReturnPortalOriginal",
                returnOriginalPosition,
                ItemID.PotionOfReturn,
                AtlasPlayerPointIconKind.ReturnPortalOriginal));
        }

        return points;
    }

    public static List<AtlasPlayerPointInfo> ResolveOtherPlayers()
    {
        return ResolveActivePlayerPositions(includeLocalPlayer: false);
    }

    private static List<AtlasPlayerPointInfo> ResolveActivePlayerPositions(bool includeLocalPlayer)
    {
        var points = new List<AtlasPlayerPointInfo>();
        foreach (var identity in AtlasMultiplayerSystem.GetActivePlayerIdentities())
        {
            var isLocalPlayer = identity.PlayerSlot == Main.myPlayer;
            if (identity.PlayerSlot < 0
                || identity.PlayerSlot >= Main.maxPlayers
                || Main.player[identity.PlayerSlot] is not { active: true } player
                || isLocalPlayer != includeLocalPlayer)
            {
                continue;
            }

            var displayName = isLocalPlayer
                ? Language.GetTextValue("Mods.Atlas.UI.PlayerPoints.CurrentPosition")
                : Language.GetTextValue("Mods.Atlas.UI.PlayerPoints.OtherPlayerPosition", identity.DisplayName);

            points.Add(CreateWorldPoint(
                AtlasPlayerPointKind.CurrentPosition,
                displayName,
                player.Center,
                ItemID.Compass,
                AtlasPlayerPointIconKind.PlayerHead,
                identity.PlayerSlot,
                isLocalPlayer));
        }

        if (!includeLocalPlayer || points.Count != 0 || Main.LocalPlayer is not { active: true } localPlayer)
        {
            return points;
        }

        points.Add(CreateWorldPoint(
            AtlasPlayerPointKind.CurrentPosition,
            "Mods.Atlas.UI.PlayerPoints.CurrentPosition",
            localPlayer.Center,
            ItemID.Compass,
            AtlasPlayerPointIconKind.PlayerHead));

        return points;
    }

    private static AtlasPlayerPointInfo CreateTilePoint(
        AtlasPlayerPointKind kind,
        string displayNameKey,
        int tileX,
        int tileY,
        int fallbackItemId,
        AtlasPlayerPointIconKind iconKind)
    {
        var worldPosition = new Vector2(
            tileX * TileSize + TileSize / 2f,
            tileY * TileSize + TileSize / 2f);

        return new AtlasPlayerPointInfo(
            kind,
            Language.GetTextValue(displayNameKey),
            Language.GetTextValue("Mods.Atlas.UI.PlayerPoints.Details", tileX, tileY),
            fallbackItemId,
            iconKind,
            worldPosition);
    }

    private static AtlasPlayerPointInfo CreateWorldPoint(
        AtlasPlayerPointKind kind,
        string displayNameKey,
        Vector2 worldPosition,
        int fallbackItemId,
        AtlasPlayerPointIconKind iconKind)
    {
        return CreateWorldPoint(
            kind,
            Language.GetTextValue(displayNameKey),
            worldPosition,
            fallbackItemId,
            iconKind,
            -1,
            true);
    }

    private static AtlasPlayerPointInfo CreateWorldPoint(
        AtlasPlayerPointKind kind,
        string displayName,
        Vector2 worldPosition,
        int fallbackItemId,
        AtlasPlayerPointIconKind iconKind,
        int playerSlot,
        bool favoriteAllowed)
    {
        var tilePosition = worldPosition.ToTileCoordinates();

        return new AtlasPlayerPointInfo(
            kind,
            displayName,
            Language.GetTextValue("Mods.Atlas.UI.PlayerPoints.Details", tilePosition.X, tilePosition.Y),
            fallbackItemId,
            iconKind,
            worldPosition,
            playerSlot,
            favoriteAllowed);
    }
}
