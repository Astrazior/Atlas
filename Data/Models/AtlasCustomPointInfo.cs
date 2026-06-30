using Microsoft.Xna.Framework;

namespace Atlas.Data.Models;

public sealed record AtlasCustomPointInfo(
    int Id,
    string Name,
    Vector2 WorldPosition,
    string IconKey,
    bool Hidden,
    int Order,
    string CreatorIdentityId,
    string CreatorDisplayName,
    bool Shared);
