using System;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;

namespace Atlas.UI.Rendering;

internal static class AtlasPanelRenderer
{
    private const int Frame = 4;

    private static void Draw(SpriteBatch spriteBatch, Rectangle bounds, Color background, Color border)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        var cut = Math.Clamp(Math.Min(bounds.Width, bounds.Height) / 8, 4, 8);

        var shadow = bounds;
        shadow.Offset(4, 5);
        DrawChamfered(spriteBatch, shadow, cut, Color.Black * 0.34f);

        DrawVerticalGradient(
            spriteBatch,
            bounds,
            cut,
            Color.Lerp(border, Color.White, 0.22f),
            border,
            Color.Lerp(border, Color.Black, 0.42f));

        DrawBevel(spriteBatch, bounds, cut, border);

        var inner = bounds;
        inner.Inflate(-Frame, -Frame);
        if (inner.Width <= 0 || inner.Height <= 0)
        {
            return;
        }

        DrawVerticalGradient(
            spriteBatch,
            inner,
            Math.Max(2, cut - Frame),
            Color.Lerp(background, Color.White, 0.06f),
            background,
            Color.Lerp(background, Color.Black, 0.17f));
    }

    public static void DrawBronzePanel(SpriteBatch spriteBatch, Rectangle bounds)
    {
        Draw(
            spriteBatch,
            bounds,
            AtlasTheme.PanelBackground,
            AtlasTheme.PanelBorder);
    }

    public static void DrawParchmentTooltip(SpriteBatch spriteBatch, Rectangle bounds)
    {
        Draw(
            spriteBatch,
            bounds,
            AtlasTheme.ParchmentBackground,
            AtlasTheme.ParchmentBorder);

        var inner = bounds;
        inner.Inflate(-7, -7);
        DrawVerticalGradient(
            spriteBatch,
            inner,
            5,
            AtlasTheme.ParchmentTop,
            AtlasTheme.ParchmentMiddle,
            AtlasTheme.ParchmentBottom);
    }

    public static void DrawBronzeInset(
        SpriteBatch spriteBatch,
        Rectangle bounds,
        bool highlighted)
    {
        var border = highlighted
            ? AtlasTheme.InsetBorderHighlighted
            : AtlasTheme.InsetBorder;
        var background = highlighted
            ? AtlasTheme.InsetBackgroundHighlighted
            : AtlasTheme.InsetBackground;

        Draw(
            spriteBatch,
            bounds,
            background,
            border);
    }

    private static void DrawBevel(SpriteBatch spriteBatch, Rectangle bounds, int cut, Color border)
    {
        var pixel = TextureAssets.MagicPixel.Value;
        var light = Color.Lerp(border, Color.White, 0.42f);
        var dark = Color.Lerp(border, Color.Black, 0.62f);

        for (var i = 0; i < Frame; i++)
        {
            var alpha = 0.52f * (1f - i / (float)Frame);
            spriteBatch.Draw(
                pixel,
                new Rectangle(bounds.X + cut, bounds.Y + i, Math.Max(1, bounds.Width - cut * 2), 1),
                light * alpha);
            spriteBatch.Draw(
                pixel,
                new Rectangle(bounds.X + cut, bounds.Bottom - i - 1, Math.Max(1, bounds.Width - cut * 2), 1),
                dark * alpha);
        }
    }

    private static void DrawVerticalGradient(
        SpriteBatch spriteBatch,
        Rectangle bounds,
        int cut,
        Color top,
        Color middle,
        Color bottom)
    {
        for (var row = 0; row < bounds.Height; row++)
        {
            var progress = bounds.Height <= 1 ? 0f : row / (float)(bounds.Height - 1);
            var color = progress < 0.5f
                ? Color.Lerp(top, middle, progress * 2f)
                : Color.Lerp(middle, bottom, (progress - 0.5f) * 2f);

            var inset = 0;
            if (row < cut)
            {
                inset = cut - row;
            }
            else if (row >= bounds.Height - cut)
            {
                inset = cut - (bounds.Height - row - 1);
            }

            var width = bounds.Width - inset * 2;
            if (width > 0)
            {
                spriteBatch.Draw(
                    TextureAssets.MagicPixel.Value,
                    new Rectangle(bounds.X + inset, bounds.Y + row, width, 1),
                    color);
            }
        }
    }

    private static void DrawChamfered(SpriteBatch spriteBatch, Rectangle bounds, int cut, Color color)
    {
        DrawVerticalGradient(spriteBatch, bounds, cut, color, color, color);
    }
}
