using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.GameContent;

namespace Atlas.Data.Models;

public readonly record struct AtlasPylonInfo(
    TeleportPylonType PylonType,
    string DisplayName,
    string Details,
    int FallbackItemId,
    Point16 TilePosition,
    Vector2 WorldPosition);
