using Microsoft.Xna.Framework;
using Terraria;

namespace Atlas.UI.Controllers;

public static class AtlasFullscreenMapCoordinateConverter
{
    private const int TileSize = 16;

    public static Vector2 WorldToScreen(Vector2 worldPosition)
    {
        var tilePosition = worldPosition / TileSize;
        var screenCenter = new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
        return screenCenter + (tilePosition - Main.mapFullscreenPos) * Main.mapFullscreenScale;
    }

    public static bool TryScreenToWorld(Vector2 screenPosition, out Vector2 worldPosition)
    {
        worldPosition = Vector2.Zero;
        if (!Main.mapFullscreen || Main.mapFullscreenScale <= 0f)
        {
            return false;
        }

        var screenCenter = new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
        var tilePosition = Main.mapFullscreenPos + (screenPosition - screenCenter) / Main.mapFullscreenScale;
        if (tilePosition.X < 0f
            || tilePosition.Y < 0f
            || tilePosition.X >= Main.maxTilesX
            || tilePosition.Y >= Main.maxTilesY)
        {
            return false;
        }

        worldPosition = tilePosition * TileSize;
        return true;
    }
}
