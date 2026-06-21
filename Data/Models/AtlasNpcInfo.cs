using Microsoft.Xna.Framework;

namespace Atlas.Data.Models;

public sealed record AtlasNpcInfo(
    string Name,
    Point Coordinates,
    string BiomeName,
    float DistanceTiles,
    string StatusName,
    int Life,
    int LifeMax,
    int Defense,
    int AttackBonusPercent);
