using Microsoft.Xna.Framework;
using Terraria;

namespace Atlas.UI.Controllers;

public static class AtlasNativeDeathMarkerHoverResolver
{
    public static bool IsHovered()
    {
        var player = Main.LocalPlayer;
        if (!Main.mapFullscreen || !player.showLastDeath)
        {
            return false;
        }

        var scale = Main.mapFullscreenScale;
        var deathTile = player.lastDeathPostion / 16f;
        var markerCenter = new Vector2(
            Main.screenWidth * 0.5f + (deathTile.X - Main.mapFullscreenPos.X) * scale,
            Main.screenHeight * 0.5f + (deathTile.Y - Main.mapFullscreenPos.Y) * scale
            - 2f
            - scale * 0.4f);

        var halfHitbox = 14f * Main.UIScale;
        var left = markerCenter.X + 4f - halfHitbox;
        var top = markerCenter.Y + 2f - halfHitbox;
        var size = 28f * Main.UIScale;

        return Main.mouseX >= left
            && Main.mouseX <= left + size
            && Main.mouseY >= top
            && Main.mouseY <= top + size;
    }
}
