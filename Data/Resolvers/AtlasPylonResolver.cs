using System.Collections.Generic;
using System.Linq;
using Atlas.Data.Models;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;

namespace Atlas.Data.Resolvers;

public static class AtlasPylonResolver
{
    private const int TileSize = 16;

    public static List<AtlasPylonInfo> Resolve()
    {
        if (Main.PylonSystem?.Pylons is null)
        {
            return [];
        }

        return Main.PylonSystem.Pylons
            .Where(static pylon => IsValidTilePosition(pylon.PositionInTiles))
            .OrderBy(static pylon => GetSortIndex(pylon.TypeOfPylon))
            .ThenBy(static pylon => pylon.PositionInTiles.X)
            .ThenBy(static pylon => pylon.PositionInTiles.Y)
            .Select(CreateInfo)
            .ToList();
    }

    private static AtlasPylonInfo CreateInfo(TeleportPylonInfo pylon)
    {
        var tilePosition = pylon.PositionInTiles;
        var worldPosition = new Vector2(
            tilePosition.X * TileSize + TileSize / 2f,
            tilePosition.Y * TileSize + TileSize / 2f);

        return new AtlasPylonInfo(
            pylon.TypeOfPylon,
            GetDisplayName(pylon.TypeOfPylon),
            Language.GetTextValue("Mods.Atlas.UI.Pylons.Details", tilePosition.X, tilePosition.Y),
            GetFallbackItemId(pylon.TypeOfPylon),
            tilePosition,
            worldPosition);
    }

    private static bool IsValidTilePosition(Point16 tilePosition)
    {
        return tilePosition is { X: >= 0, Y: >= 0 }
               && tilePosition.X < Main.maxTilesX
               && tilePosition.Y < Main.maxTilesY;
    }

    private static string GetDisplayName(TeleportPylonType pylonType)
    {
        return pylonType switch
        {
            TeleportPylonType.SurfacePurity => Language.GetTextValue("Mods.Atlas.UI.Pylons.Types.SurfacePurity"),
            TeleportPylonType.Jungle => Language.GetTextValue("Mods.Atlas.UI.Pylons.Types.Jungle"),
            TeleportPylonType.Hallow => Language.GetTextValue("Mods.Atlas.UI.Pylons.Types.Hallow"),
            TeleportPylonType.Underground => Language.GetTextValue("Mods.Atlas.UI.Pylons.Types.Underground"),
            TeleportPylonType.Beach => Language.GetTextValue("Mods.Atlas.UI.Pylons.Types.Beach"),
            TeleportPylonType.Desert => Language.GetTextValue("Mods.Atlas.UI.Pylons.Types.Desert"),
            TeleportPylonType.Snow => Language.GetTextValue("Mods.Atlas.UI.Pylons.Types.Snow"),
            TeleportPylonType.GlowingMushroom => Language.GetTextValue("Mods.Atlas.UI.Pylons.Types.GlowingMushroom"),
            TeleportPylonType.Victory => Language.GetTextValue("Mods.Atlas.UI.Pylons.Types.Victory"),
            _ => Language.GetTextValue("Mods.Atlas.UI.Pylons.Types.Modded", (int)pylonType)
        };
    }

    private static int GetFallbackItemId(TeleportPylonType pylonType)
    {
        return pylonType switch
        {
            TeleportPylonType.SurfacePurity => ItemID.TeleportationPylonPurity,
            TeleportPylonType.Jungle => ItemID.TeleportationPylonJungle,
            TeleportPylonType.Hallow => ItemID.TeleportationPylonHallow,
            TeleportPylonType.Underground => ItemID.TeleportationPylonUnderground,
            TeleportPylonType.Beach => ItemID.TeleportationPylonOcean,
            TeleportPylonType.Desert => ItemID.TeleportationPylonDesert,
            TeleportPylonType.Snow => ItemID.TeleportationPylonSnow,
            TeleportPylonType.GlowingMushroom => ItemID.TeleportationPylonMushroom,
            TeleportPylonType.Victory => ItemID.TeleportationPylonVictory,
            _ => ItemID.TeleportationPylonPurity
        };
    }

    private static int GetSortIndex(TeleportPylonType pylonType)
    {
        return (int)pylonType;
    }
}
