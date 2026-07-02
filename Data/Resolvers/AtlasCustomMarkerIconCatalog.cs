#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

using System;
using System.Collections.Generic;
using System.Linq;
using Atlas.Data.Models;
using Terraria.ID;

namespace Atlas.Data.Resolvers;

public static class AtlasCustomMarkerIconCatalog
{
    public const string DefaultIconKey = "icon_00";
    public const string CategoryIconKey = "icon_11";
    private const string BestiaryFilterIconTexturePath = "Images/UI/Bestiary/Icon_Tags_Shadow";

    public static readonly AtlasCustomMarkerIconPageInfo[] Pages =
    [
        new(
            "Mods.Atlas.UI.CustomPoints.IconPages.Useful",
            [
                ItemIcon("terraria_life_crystal", ItemID.LifeCrystal),
                ItemIcon("terraria_life_fruit", ItemID.LifeFruit),
                ItemIcon("terraria_gold_coin", ItemID.GoldCoin),
                ItemIcon("terraria_gold_chest", ItemID.GoldChest),
                ItemIcon("terraria_copper_ore", ItemID.CopperOre),
                ItemIcon("terraria_tin_ore", ItemID.TinOre),
                ItemIcon("terraria_iron_ore", ItemID.IronOre),
                ItemIcon("terraria_lead_ore", ItemID.LeadOre),
                ItemIcon("terraria_silver_ore", ItemID.SilverOre),
                ItemIcon("terraria_tungsten_ore", ItemID.TungstenOre),
                ItemIcon("terraria_gold_ore", ItemID.GoldOre),
                ItemIcon("terraria_platinum_ore", ItemID.PlatinumOre),
                ItemIcon("terraria_demonite_ore", ItemID.DemoniteOre),
                ItemIcon("terraria_crimtane_ore", ItemID.CrimtaneOre),
                ItemIcon("terraria_meteorite", ItemID.Meteorite),
                ItemIcon("terraria_obsidian", ItemID.Obsidian),
                ItemIcon("terraria_hellstone", ItemID.Hellstone),
                ItemIcon("terraria_cobalt_ore", ItemID.CobaltOre),
                ItemIcon("terraria_palladium_ore", ItemID.PalladiumOre),
                ItemIcon("terraria_mythril_ore", ItemID.MythrilOre),
                ItemIcon("terraria_orichalcum_ore", ItemID.OrichalcumOre),
                ItemIcon("terraria_adamantite_ore", ItemID.AdamantiteOre),
                ItemIcon("terraria_titanium_ore", ItemID.TitaniumOre),
                ItemIcon("terraria_chlorophyte_ore", ItemID.ChlorophyteOre),
                ItemIcon("terraria_fossil_ore", ItemID.FossilOre),
                ItemIcon("terraria_luminite_ore", ItemID.LunarOre),
                ItemIcon("terraria_jungle_chest", ItemID.JungleChest),
                ItemIcon("terraria_corruption_chest", ItemID.CorruptionChest),
                ItemIcon("terraria_crimson_chest", ItemID.CrimsonChest),
                ItemIcon("terraria_hallowed_chest", ItemID.HallowedChest),
                ItemIcon("terraria_frozen_chest", ItemID.FrozenChest),
                ItemIcon("terraria_desert_chest", ItemID.DungeonDesertChest)
            ]),
        new(
            "Mods.Atlas.UI.CustomPoints.IconPages.Biomes",
            [
                BestiaryIcon("bestiary_surface", 0),
                BestiaryIcon("bestiary_underground", 1),
                BestiaryIcon("bestiary_caverns", 2),
                BestiaryIcon("bestiary_desert", 3),
                BestiaryIcon("bestiary_underground_desert", 4),
                BestiaryIcon("bestiary_snow", 5),
                BestiaryIcon("bestiary_underground_snow", 6),
                BestiaryIcon("bestiary_corruption", 7),
                BestiaryIcon("bestiary_underground_corruption", 8),
                BestiaryIcon("bestiary_corrupt_desert", 9),
                BestiaryIcon("bestiary_corrupt_underground_desert", 10),
                BestiaryIcon("bestiary_corrupt_ice", 11),
                BestiaryIcon("bestiary_crimson", 12),
                BestiaryIcon("bestiary_underground_crimson", 13),
                BestiaryIcon("bestiary_crimson_desert", 14),
                BestiaryIcon("bestiary_crimson_underground_desert", 15),
                BestiaryIcon("bestiary_crimson_ice", 16),
                BestiaryIcon("bestiary_hallow", 17),
                BestiaryIcon("bestiary_underground_hallow", 18),
                BestiaryIcon("bestiary_hallow_desert", 19),
                BestiaryIcon("bestiary_hallow_underground_desert", 20),
                BestiaryIcon("bestiary_hallow_ice", 21),
                BestiaryIcon("bestiary_jungle", 22),
                BestiaryIcon("bestiary_underground_jungle", 23),
                BestiaryIcon("bestiary_surface_mushroom", 24),
                BestiaryIcon("bestiary_underground_mushroom", 25),
                BestiaryIcon("bestiary_sky", 26),
                BestiaryIcon("bestiary_oasis", 27),
                BestiaryIcon("bestiary_ocean", 28)
            ]),
        new(
            "Mods.Atlas.UI.CustomPoints.IconPages.PlacesAndEvents",
            [
                BestiaryIcon("bestiary_marble", 29),
                BestiaryIcon("bestiary_granite", 30),
                BestiaryIcon("bestiary_temple", 31),
                BestiaryIcon("bestiary_dungeon", 32),
                BestiaryIcon("bestiary_underworld", 33),
                BestiaryIcon("bestiary_spider_nest", 34),
                BestiaryIcon("bestiary_graveyard", 35),
                BestiaryIcon("bestiary_day", 36),
                BestiaryIcon("bestiary_night", 37),
                BestiaryIcon("bestiary_blood_moon", 38),
                BestiaryIcon("bestiary_solar_eclipse", 39),
                BestiaryIcon("bestiary_rain", 40),
                BestiaryIcon("bestiary_windy_day", 41),
                BestiaryIcon("bestiary_blizzard", 42),
                BestiaryIcon("bestiary_sandstorm", 43),
                BestiaryIcon("bestiary_meteor", 44),
                BestiaryIcon("bestiary_halloween", 45),
                BestiaryIcon("bestiary_christmas", 46),
                BestiaryIcon("bestiary_slime_rain", 47),
                BestiaryIcon("bestiary_party", 48),
                BestiaryIcon("bestiary_goblins", 49),
                BestiaryIcon("bestiary_pirates", 50),
                BestiaryIcon("bestiary_pumpkin_moon", 51),
                BestiaryIcon("bestiary_frost_moon", 52),
                BestiaryIcon("bestiary_martian", 53),
                BestiaryIcon("bestiary_frost_legion", 54),
                BestiaryIcon("bestiary_old_ones_army", 55),
                BestiaryIcon("bestiary_solar_pillar", 56),
                BestiaryIcon("bestiary_vortex_pillar", 57),
                BestiaryIcon("bestiary_nebula_pillar", 58),
                BestiaryIcon("bestiary_stardust_pillar", 59),
                BestiaryIcon("bestiary_extra_60", 60),
                BestiaryIcon("bestiary_extra_61", 61),
                BestiaryIcon("bestiary_extra_62", 62),
                BestiaryIcon("bestiary_extra_63", 63),
                BestiaryIcon("bestiary_extra_64", 64),
                BestiaryIcon("bestiary_extra_65", 65)
            ]),
        new(
            "Mods.Atlas.UI.CustomPoints.IconPages.Atlas",
            [
                new AtlasCustomMarkerIconInfo("icon_00", "Atlas/Assets/UI/CustomMarkers/icon_00"),
                new AtlasCustomMarkerIconInfo("icon_01", "Atlas/Assets/UI/CustomMarkers/icon_01"),
                new AtlasCustomMarkerIconInfo("icon_02", "Atlas/Assets/UI/CustomMarkers/icon_02"),
                new AtlasCustomMarkerIconInfo("icon_03", "Atlas/Assets/UI/CustomMarkers/icon_03"),
                new AtlasCustomMarkerIconInfo("icon_04", "Atlas/Assets/UI/CustomMarkers/icon_04"),
                new AtlasCustomMarkerIconInfo("icon_05", "Atlas/Assets/UI/CustomMarkers/icon_05"),
                new AtlasCustomMarkerIconInfo("icon_06", "Atlas/Assets/UI/CustomMarkers/icon_06"),
                new AtlasCustomMarkerIconInfo("icon_07", "Atlas/Assets/UI/CustomMarkers/icon_07"),
                new AtlasCustomMarkerIconInfo("icon_8", "Atlas/Assets/UI/CustomMarkers/icon_8"),
                new AtlasCustomMarkerIconInfo("icon_9", "Atlas/Assets/UI/CustomMarkers/icon_9"),
                new AtlasCustomMarkerIconInfo("icon_10", "Atlas/Assets/UI/CustomMarkers/icon_10"),
                new AtlasCustomMarkerIconInfo("icon_11", "Atlas/Assets/UI/CustomMarkers/icon_11"),
                new AtlasCustomMarkerIconInfo("icon_12", "Atlas/Assets/UI/CustomMarkers/icon_12"),
                new AtlasCustomMarkerIconInfo("icon_13", "Atlas/Assets/UI/CustomMarkers/icon_13"),
                new AtlasCustomMarkerIconInfo("icon_14", "Atlas/Assets/UI/CustomMarkers/icon_14"),
                new AtlasCustomMarkerIconInfo("icon_15", "Atlas/Assets/UI/CustomMarkers/icon_15"),
                new AtlasCustomMarkerIconInfo("icon_16", "Atlas/Assets/UI/CustomMarkers/icon_16"),
                new AtlasCustomMarkerIconInfo("icon_17", "Atlas/Assets/UI/CustomMarkers/icon_17"),
                new AtlasCustomMarkerIconInfo("icon_18", "Atlas/Assets/UI/CustomMarkers/icon_18"),
                new AtlasCustomMarkerIconInfo("icon_19", "Atlas/Assets/UI/CustomMarkers/icon_19"),
                new AtlasCustomMarkerIconInfo("icon_20", "Atlas/Assets/UI/CustomMarkers/icon_20"),
                new AtlasCustomMarkerIconInfo("icon_21", "Atlas/Assets/UI/CustomMarkers/icon_21"),
                new AtlasCustomMarkerIconInfo("icon_22", "Atlas/Assets/UI/CustomMarkers/icon_22"),
                new AtlasCustomMarkerIconInfo("icon_23", "Atlas/Assets/UI/CustomMarkers/icon_23"),
                new AtlasCustomMarkerIconInfo("icon_24", "Atlas/Assets/UI/CustomMarkers/icon_24"),
                new AtlasCustomMarkerIconInfo("icon_25", "Atlas/Assets/UI/CustomMarkers/icon_25"),
                new AtlasCustomMarkerIconInfo("icon_26", "Atlas/Assets/UI/CustomMarkers/icon_26"),
                new AtlasCustomMarkerIconInfo("icon_27", "Atlas/Assets/UI/CustomMarkers/icon_27"),
                new AtlasCustomMarkerIconInfo("icon_28", "Atlas/Assets/UI/CustomMarkers/icon_28"),
                new AtlasCustomMarkerIconInfo("icon_29", "Atlas/Assets/UI/CustomMarkers/icon_29"),
                new AtlasCustomMarkerIconInfo("icon_30", "Atlas/Assets/UI/CustomMarkers/icon_30")
            ])
    ];

    private static readonly AtlasCustomMarkerIconInfo[] Icons = CreateIcons();

    public static string NormalizeKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return DefaultIconKey;
        }

        foreach (var icon in Icons)
        {
            if (icon.Key.Equals(key, StringComparison.Ordinal))
            {
                return icon.Key;
            }
        }

        return DefaultIconKey;
    }

    public static AtlasCustomMarkerIconPageInfo GetPage(int pageIndex)
    {
        if (pageIndex < 0 || pageIndex >= Pages.Length)
        {
            return Pages[0];
        }

        return Pages[pageIndex];
    }

    public static int GetPageIndex(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return 0;
        }

        for (var pageIndex = 0; pageIndex < Pages.Length; pageIndex++)
        {
            if (Pages[pageIndex].Icons.Any(icon => icon.Key.Equals(key, StringComparison.Ordinal)))
            {
                return pageIndex;
            }
        }

        return 0;
    }

    public static AtlasCustomMarkerIconInfo GetIcon(string? key)
    {
        var normalizedKey = NormalizeKey(key);
        foreach (var icon in Icons)
        {
            if (icon.Key.Equals(normalizedKey, StringComparison.Ordinal))
            {
                return icon;
            }
        }

        return Icons[0];
    }

    public static string GetTexturePath(string? key)
    {
        return GetIcon(key).TexturePath;
    }

    private static AtlasCustomMarkerIconInfo ItemIcon(string key, int itemId) =>
        new(key, string.Empty, ItemId: itemId);

    private static AtlasCustomMarkerIconInfo BestiaryIcon(string key, int frame) =>
        new(key, BestiaryFilterIconTexturePath, frame);

    private static AtlasCustomMarkerIconInfo[] CreateIcons()
    {
        var icons = new List<AtlasCustomMarkerIconInfo>();
        foreach (var page in Pages)
        {
            icons.AddRange(page.Icons);
        }

        return icons.ToArray();
    }
}
#pragma warning restore CS8632
