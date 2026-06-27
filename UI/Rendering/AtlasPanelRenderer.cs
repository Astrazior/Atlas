using System;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Atlas.UI.Rendering;

internal static class AtlasPanelRenderer
{
    private const int Frame = 4;
    private const string MenuPanelTexturePath = "Atlas/Assets/UI/Frames/menu_panel";
    private const string TooltipPanelTexturePath = "Atlas/Assets/UI/Frames/tooltip_panel";
    private const string NameInputTexturePath = "Atlas/Assets/UI/Frames/name_input";

    private static readonly SliceInsets MenuSourceInsets = new(95, 116, 95, 88);
    private static readonly SliceInsets MenuTargetInsets = new(28, 36, 28, 28);
    private static readonly SliceInsets TooltipSourceInsets = new(88, 104, 88, 82);
    private static readonly SliceInsets TooltipTargetInsets = new(20, 24, 20, 18);
    private static readonly SliceInsets InputSourceInsets = new(126, 82, 126, 76);
    private static readonly SliceInsets InputTargetInsets = new(24, 13, 24, 12);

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
        DrawFrame(spriteBatch, MenuPanelTexturePath, bounds, MenuSourceInsets, MenuTargetInsets);
    }

    public static void DrawParchmentTooltip(SpriteBatch spriteBatch, Rectangle bounds)
    {
        if (bounds.Height > 220 || bounds.Height > bounds.Width * 0.85f)
        {
            DrawFrame(spriteBatch, MenuPanelTexturePath, bounds, MenuSourceInsets, MenuTargetInsets);
            return;
        }

        DrawFrame(spriteBatch, TooltipPanelTexturePath, bounds, TooltipSourceInsets, TooltipTargetInsets);
    }

    public static void DrawNameInput(SpriteBatch spriteBatch, Rectangle bounds)
    {
        DrawFrame(spriteBatch, NameInputTexturePath, bounds, InputSourceInsets, InputTargetInsets);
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

    private static void DrawFrame(
        SpriteBatch spriteBatch,
        string texturePath,
        Rectangle bounds,
        SliceInsets sourceInsets,
        SliceInsets targetInsets)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        var texture = ModContent.Request<Texture2D>(texturePath).Value;
        var left = Math.Min(targetInsets.Left, Math.Max(1, bounds.Width / 2));
        var right = Math.Min(targetInsets.Right, Math.Max(1, bounds.Width - left));
        var top = Math.Min(targetInsets.Top, Math.Max(1, bounds.Height / 2));
        var bottom = Math.Min(targetInsets.Bottom, Math.Max(1, bounds.Height - top));

        var sourceColumns = new[]
        {
            new SliceAxis(0, sourceInsets.Left, bounds.X, left),
            new SliceAxis(sourceInsets.Left, texture.Width - sourceInsets.Left - sourceInsets.Right, bounds.X + left, bounds.Width - left - right),
            new SliceAxis(texture.Width - sourceInsets.Right, sourceInsets.Right, bounds.Right - right, right)
        };
        var sourceRows = new[]
        {
            new SliceAxis(0, sourceInsets.Top, bounds.Y, top),
            new SliceAxis(sourceInsets.Top, texture.Height - sourceInsets.Top - sourceInsets.Bottom, bounds.Y + top, bounds.Height - top - bottom),
            new SliceAxis(texture.Height - sourceInsets.Bottom, sourceInsets.Bottom, bounds.Bottom - bottom, bottom)
        };

        foreach (var column in sourceColumns)
        {
            if (column.TargetLength <= 0 || column.SourceLength <= 0)
            {
                continue;
            }

            foreach (var row in sourceRows)
            {
                if (row.TargetLength <= 0 || row.SourceLength <= 0)
                {
                    continue;
                }

                spriteBatch.Draw(
                    texture,
                    new Rectangle(column.TargetStart, row.TargetStart, column.TargetLength, row.TargetLength),
                    new Rectangle(column.SourceStart, row.SourceStart, column.SourceLength, row.SourceLength),
                    Color.White);
            }
        }
    }

    private readonly record struct SliceInsets(int Left, int Top, int Right, int Bottom);

    private readonly record struct SliceAxis(
        int SourceStart,
        int SourceLength,
        int TargetStart,
        int TargetLength);
}
