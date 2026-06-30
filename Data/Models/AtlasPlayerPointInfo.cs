using Microsoft.Xna.Framework;

namespace Atlas.Data.Models;

public enum AtlasPlayerPointKind
{
    CurrentPosition,
    WorldSpawn,
    BedSpawn,
    ReturnPortalHome,
    ReturnPortalOriginal
}

public enum AtlasPlayerPointIconKind
{
    PlayerHead,
    SpawnPoint,
    SpawnBed,
    ReturnPortalHome,
    ReturnPortalOriginal
}

public readonly record struct AtlasPlayerPointInfo(
    AtlasPlayerPointKind Kind,
    string DisplayName,
    string Details,
    int FallbackItemId,
    AtlasPlayerPointIconKind IconKind,
    Vector2 WorldPosition,
    int PlayerSlot = -1,
    bool FavoriteAllowed = true);
