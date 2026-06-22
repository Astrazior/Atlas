using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;

namespace Atlas.UI.Controllers;

public static class AtlasMapFocusMarkerController
{
    private const int LifetimeFrames = 54;
    private const float MaxOffscreenPadding = 64f;

    private static Vector2 _worldPosition;
    private static int _timeLeft;

    public static void Start(Vector2 worldPosition)
    {
        _worldPosition = worldPosition;
        _timeLeft = LifetimeFrames;
    }

    public static void Update()
    {
        if (_timeLeft > 0)
        {
            _timeLeft--;
        }
    }

    public static void Clear()
    {
        _timeLeft = 0;
    }

    public static void Draw(SpriteBatch spriteBatch)
    {
        if (_timeLeft <= 0 || !Main.mapFullscreen)
        {
            return;
        }

        var center = WorldToFullscreenMapScreen(_worldPosition);
        if (IsFarOutsideScreen(center))
        {
            return;
        }

        var progress = 1f - _timeLeft / (float)LifetimeFrames;
        var fade = MathHelper.Clamp((1f - progress) * 1.35f, 0f, 1f);
        var pulse = 0.5f + 0.5f * MathF.Sin(progress * MathHelper.TwoPi * 2.25f);

        // Важно: здесь нет DrawLine, окружностей, радиальных сегментов, поворотов и масштабирования линий.
        // Маркер собран только из коротких горизонтальных MagicPixel-прямоугольников в форме ромба.
        var outerRadius = 19 + (int)MathF.Round(5f * pulse);
        var innerRadius = 10 + (int)MathF.Round(2f * pulse);

        DrawDiamond(spriteBatch, center, outerRadius + 5, Color.Black * (0.62f * fade));
        DrawDiamond(spriteBatch, center, outerRadius, new Color(255, 202, 55) * (0.86f * fade));
        DrawDiamond(spriteBatch, center, innerRadius, new Color(255, 246, 190) * (0.92f * fade));
        DrawCenteredBox(spriteBatch, center, 4f, Color.White * (0.95f * fade));
    }

    private static Vector2 WorldToFullscreenMapScreen(Vector2 worldPosition)
    {
        var tilePosition = worldPosition / 16f;
        var screenCenter = new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
        return screenCenter + (tilePosition - Main.mapFullscreenPos) * Main.mapFullscreenScale;
    }

    private static bool IsFarOutsideScreen(Vector2 position)
    {
        return position.X < -MaxOffscreenPadding
            || position.Y < -MaxOffscreenPadding
            || position.X > Main.screenWidth + MaxOffscreenPadding
            || position.Y > Main.screenHeight + MaxOffscreenPadding;
    }

    private static void DrawDiamond(SpriteBatch spriteBatch, Vector2 center, int radius, Color color)
    {
        if (radius <= 0 || color.A <= 0)
        {
            return;
        }

        var pixel = TextureAssets.MagicPixel.Value;
        var centerX = (int)MathF.Round(center.X);
        var centerY = (int)MathF.Round(center.Y);

        for (var y = -radius; y <= radius; y++)
        {
            var halfWidth = radius - Math.Abs(y);
            if (halfWidth <= 0)
            {
                continue;
            }

            var rectangle = new Rectangle(
                centerX - halfWidth,
                centerY + y,
                halfWidth * 2 + 1,
                1);

            spriteBatch.Draw(pixel, rectangle, color);
        }
    }

    private static void DrawCenteredBox(SpriteBatch spriteBatch, Vector2 center, float size, Color color)
    {
        if (color.A <= 0)
        {
            return;
        }

        var half = size * 0.5f;
        var rectangle = new Rectangle(
            (int)MathF.Round(center.X - half),
            (int)MathF.Round(center.Y - half),
            Math.Max(1, (int)MathF.Round(size)),
            Math.Max(1, (int)MathF.Round(size)));

        spriteBatch.Draw(TextureAssets.MagicPixel.Value, rectangle, color);
    }
}
