using System;
using System.Collections.Generic;
using System.Linq;
using Atlas.Data.Models;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Atlas.Systems;

public sealed class AtlasFavoriteSystem : ModSystem
{
    private static readonly List<AtlasFavoriteEntry> Favorites = [];
    private static int _nextOrder;

    public static int Version { get; private set; }

    public override void ClearWorld()
    {
        Favorites.Clear();
        _nextOrder = 0;
        Version++;
    }

    public static List<AtlasFavoriteEntry> GetFavorites()
    {
        return Favorites
            .OrderBy(static favorite => favorite.Order)
            .ToList();
    }

    public static bool Contains(AtlasFavoriteTarget target)
    {
        return IsValid(target)
            && Favorites.Any(favorite => favorite.Target.Equals(target));
    }

    public static void Toggle(AtlasFavoriteTarget target)
    {
        if (!IsValid(target))
        {
            return;
        }

        var removed = Favorites.RemoveAll(favorite => favorite.Target.Equals(target)) > 0;
        if (!removed)
        {
            Favorites.Add(new AtlasFavoriteEntry(target, _nextOrder++));
        }

        Version++;
        AtlasMultiplayerPlayer.CaptureLocalFavorites();
    }

    public static void ReplaceFavorites(List<AtlasFavoriteEntry> favorites)
    {
        Favorites.Clear();
        _nextOrder = 0;

        foreach (var favorite in favorites.OrderBy(static favorite => favorite.Order))
        {
            if (!IsValid(favorite.Target) || Contains(favorite.Target))
            {
                continue;
            }

            Favorites.Add(favorite);
            _nextOrder = Math.Max(_nextOrder, favorite.Order + 1);
        }

        Version++;
    }

    public static List<AtlasFavoriteEntry> FromTags(IList<TagCompound> favoriteTags)
    {
        var targets = new HashSet<AtlasFavoriteTarget>();
        return favoriteTags
            .Select(FromTag)
            .Where(favorite => favorite.HasValue && targets.Add(favorite.Value.Target))
            .Select(static favorite => favorite.GetValueOrDefault())
            .ToList();
    }

    private static bool IsValid(AtlasFavoriteTarget target)
    {
        return !string.IsNullOrWhiteSpace(target.Key);
    }

    private static TagCompound ToTag(AtlasFavoriteEntry favorite)
    {
        return new TagCompound
        {
            ["kind"] = favorite.Target.Kind.ToString(),
            ["key"] = favorite.Target.Key,
            ["order"] = favorite.Order
        };
    }

    private static AtlasFavoriteEntry? FromTag(TagCompound tag)
    {
        if (!Enum.TryParse(tag.GetString("kind"), out AtlasFavoriteTargetKind kind))
        {
            return null;
        }

        var key = tag.GetString("key").Trim();
        if (key.Length == 0)
        {
            return null;
        }

        return new AtlasFavoriteEntry(
            new AtlasFavoriteTarget(kind, key),
            Math.Max(0, tag.GetInt("order")));
    }
}
