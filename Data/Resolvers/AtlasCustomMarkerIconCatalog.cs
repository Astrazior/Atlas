using System;
using Atlas.Data.Models;

namespace Atlas.Data.Resolvers;

public static class AtlasCustomMarkerIconCatalog
{
    public const string DefaultIconKey = "red_pin";

    public static readonly AtlasCustomMarkerIconInfo[] Icons =
    [
        new("red_pin", "Atlas/Assets/UI/CustomMarkers/red_pin"),
        new("blue_pin", "Atlas/Assets/UI/CustomMarkers/blue_pin"),
        new("green_pin", "Atlas/Assets/UI/CustomMarkers/green_pin"),
        new("purple_pin", "Atlas/Assets/UI/CustomMarkers/purple_pin"),
        new("red_flag", "Atlas/Assets/UI/CustomMarkers/red_flag"),
        new("blue_flag", "Atlas/Assets/UI/CustomMarkers/blue_flag"),
        new("white_flag", "Atlas/Assets/UI/CustomMarkers/white_flag"),
        new("campfire", "Atlas/Assets/UI/CustomMarkers/campfire"),
        new("fish", "Atlas/Assets/UI/CustomMarkers/fish"),
        new("cave", "Atlas/Assets/UI/CustomMarkers/cave"),
        new("water_drop", "Atlas/Assets/UI/CustomMarkers/water_drop"),
        new("snowflake", "Atlas/Assets/UI/CustomMarkers/snowflake"),
        new("eye", "Atlas/Assets/UI/CustomMarkers/eye"),
        new("skull", "Atlas/Assets/UI/CustomMarkers/skull"),
        new("house", "Atlas/Assets/UI/CustomMarkers/house"),
        new("question", "Atlas/Assets/UI/CustomMarkers/question"),
        new("exclamation", "Atlas/Assets/UI/CustomMarkers/exclamation"),
        new("anchor", "Atlas/Assets/UI/CustomMarkers/anchor"),
        new("signpost", "Atlas/Assets/UI/CustomMarkers/signpost")
    ];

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

    public static string GetTexturePath(string? key)
    {
        var normalizedKey = NormalizeKey(key);
        foreach (var icon in Icons)
        {
            if (icon.Key.Equals(normalizedKey, StringComparison.Ordinal))
            {
                return icon.TexturePath;
            }
        }

        return Icons[0].TexturePath;
    }
}
