using Microsoft.Xna.Framework;

namespace Atlas.Data.Models;

public sealed record AtlasCustomPointInfo(
    int Id,
    string Name,
    Vector2 WorldPosition,
    Color Color,
    bool Hidden,
    int Order,
    string OwnerName);
