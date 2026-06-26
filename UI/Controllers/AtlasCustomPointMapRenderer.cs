using Atlas.Data.Resolvers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Atlas.UI.Controllers;

public static class AtlasCustomPointMapRenderer
{
    private const float MaxOffscreenPadding = 48f;

    public static void Draw(SpriteBatch spriteBatch)
    {
        if (!Main.mapFullscreen)
        {
            return;
        }

        foreach (var point in AtlasCustomPointResolver.ResolveActive())
        {
            var center = AtlasFullscreenMapCoordinateConverter.WorldToScreen(point.WorldPosition);
            if (IsFarOutsideScreen(center))
            {
                continue;
            }

            DrawMarker(spriteBatch, center, point.Color);
        }
    }

    private static bool IsFarOutsideScreen(Vector2 position)
    {
        return position.X < -MaxOffscreenPadding
            || position.Y < -MaxOffscreenPadding
            || position.X > Main.screenWidth + MaxOffscreenPadding
            || position.Y > Main.screenHeight + MaxOffscreenPadding;
    }

    private static void DrawMarker(SpriteBatch spriteBatch, Vector2 center, Color color)
    {
        DrawDiamond(spriteBatch, center, 9, Color.Black * 0.68f);
        DrawDiamond(spriteBatch, center, 7, color * 0.95f);
        DrawDiamond(spriteBatch, center, 3, Color.White * 0.75f);
    }

    private static void DrawDiamond(SpriteBatch spriteBatch, Vector2 center, int radius, Color color)
    {
        var pixel = TextureAssets.MagicPixel.Value;
        var centerX = (int)center.X;
        var centerY = (int)center.Y;

        for (var y = -radius; y <= radius; y++)
        {
            var halfWidth = radius - System.Math.Abs(y);
            if (halfWidth <= 0)
            {
                continue;
            }

            spriteBatch.Draw(
                pixel,
                new Rectangle(centerX - halfWidth, centerY + y, halfWidth * 2 + 1, 1),
                color);
        }
    }
}
