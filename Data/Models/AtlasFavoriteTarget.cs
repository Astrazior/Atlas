namespace Atlas.Data.Models;

public enum AtlasFavoriteTargetKind
{
    TownNpc,
    PlayerPoint,
    Pylon,
    CustomPoint,
    DeathPoint
}

public readonly record struct AtlasFavoriteTarget(
    AtlasFavoriteTargetKind Kind,
    string Key);

public readonly record struct AtlasFavoriteEntry(
    AtlasFavoriteTarget Target,
    int Order);
