using Microsoft.Xna.Framework;
using Terraria.DataStructures;

namespace Atlas.Data.Models;

public readonly record struct AtlasSmartSearchTileInfo(
    int SearchKey,
    string DisplayName,
    string Details,
    int IconItemId,
    ushort TileType,
    Rectangle TileSourceRectangle,
    Color MapColor,
    Point16 TilePosition,
    Vector2 WorldPosition);
