using System;
using System.Collections.Generic;
using System.Linq;
using Atlas.Data.Models;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Atlas.Systems;

public sealed class AtlasMultiplayerPlayer : ModPlayer
{
    private const string IdentityIdKey = "atlasIdentityId";
    private const string FavoriteWorldsKey = "atlasFavoriteWorlds";
    private const string FavoriteWorldIdKey = "worldId";
    private const string FavoriteEntriesKey = "favorites";

    private readonly Dictionary<string, List<AtlasFavoriteEntry>> _favoritesByWorld = [];
    public string IdentityId { get; private set; } = string.Empty;

    public override void Initialize()
    {
        EnsureIdentityId();
    }

    public override void SaveData(TagCompound tag)
    {
        CaptureFavoritesForCurrentWorld();
        tag[IdentityIdKey] = EnsureIdentityId();

        var favoriteWorlds = _favoritesByWorld
            .Where(static pair => pair.Value.Count > 0)
            .OrderBy(static pair => pair.Key, StringComparer.Ordinal)
            .Select(static pair => new TagCompound
            {
                [FavoriteWorldIdKey] = pair.Key,
                [FavoriteEntriesKey] = pair.Value
                    .OrderBy(static favorite => favorite.Order)
                    .Select(ToFavoriteTag)
                    .ToList()
            })
            .ToList();

        if (favoriteWorlds.Count == 0)
        {
            return;
        }

        tag[FavoriteWorldsKey] = favoriteWorlds;
    }

    public override void LoadData(TagCompound tag)
    {
        IdentityId = tag.GetString(IdentityIdKey).Trim();
        _favoritesByWorld.Clear();
        if (tag.ContainsKey(FavoriteWorldsKey))
        {
            foreach (var worldTag in tag.GetList<TagCompound>(FavoriteWorldsKey))
            {
                var worldId = worldTag.GetString(FavoriteWorldIdKey).Trim();
                if (worldId.Length == 0 || !worldTag.ContainsKey(FavoriteEntriesKey))
                {
                    continue;
                }

                _favoritesByWorld[worldId] = AtlasFavoriteSystem.FromTags(
                    worldTag.GetList<TagCompound>(FavoriteEntriesKey));
            }
        }

        EnsureIdentityId();
    }

    public override void OnEnterWorld()
    {
        EnsureIdentityId();
        AtlasFavoriteSystem.ReplaceFavorites(GetFavoritesForCurrentWorld());
        AtlasMultiplayerSystem.RegisterLocalPlayer();
    }

    public override void PlayerDisconnect()
    {
        AtlasMultiplayerSystem.UnregisterPlayer(Player.whoAmI);
    }

    public string EnsureIdentityId()
    {
        if (IdentityId.Length == 0)
        {
            IdentityId = Guid.NewGuid().ToString("N");
        }

        return IdentityId;
    }

    public static void CaptureLocalFavorites()
    {
        if (Main.LocalPlayer is not { active: true } localPlayer)
        {
            return;
        }

        localPlayer.GetModPlayer<AtlasMultiplayerPlayer>().CaptureFavoritesForCurrentWorld();
    }

    private void CaptureFavoritesForCurrentWorld()
    {
        var worldId = GetCurrentWorldId();
        if (worldId.Length == 0)
        {
            return;
        }

        var favorites = AtlasFavoriteSystem.GetFavorites();
        if (favorites.Count == 0)
        {
            _favoritesByWorld.Remove(worldId);
            return;
        }

        _favoritesByWorld[worldId] = favorites;
    }

    private List<AtlasFavoriteEntry> GetFavoritesForCurrentWorld()
    {
        return _favoritesByWorld.TryGetValue(GetCurrentWorldId(), out var favorites)
            ? favorites
            : [];
    }

    private static string GetCurrentWorldId()
    {
        var uniqueId = Main.ActiveWorldFileData?.UniqueId ?? Guid.Empty;
        return uniqueId == Guid.Empty ? string.Empty : uniqueId.ToString("N");
    }

    private static TagCompound ToFavoriteTag(AtlasFavoriteEntry favorite)
    {
        return new TagCompound
        {
            ["kind"] = favorite.Target.Kind.ToString(),
            ["key"] = favorite.Target.Key,
            ["order"] = favorite.Order
        };
    }
}
