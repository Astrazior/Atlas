using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ModLoader;

namespace Atlas.UI.Rendering;

internal static class AtlasPanelRenderer
{
    private const string MenuPanelTexturePath = "Atlas/Assets/UI/Frames/menu_panel";
    private const string ParchmentPanelTexturePath = "Atlas/Assets/UI/Frames/parchment_panel";
    private const string NameInputTexturePath = "Atlas/Assets/UI/Frames/name_input";
    private const string SignboardTexturePath = "Atlas/Assets/UI/Frames/signboard";

    private static readonly SliceInsets ParchmentSourceInsets = new(100, 82, 100, 78);
    private static readonly SliceInsets ParchmentTargetInsets = new(24, 28, 24, 24);

    public static void DrawBronzePanel(SpriteBatch spriteBatch, Rectangle bounds)
    {
        DrawStatic(spriteBatch, MenuPanelTexturePath, bounds);
    }

    public static void DrawParchmentTooltip(SpriteBatch spriteBatch, Rectangle bounds)
    {
        DrawFrame(spriteBatch, ParchmentPanelTexturePath, bounds, ParchmentSourceInsets, ParchmentTargetInsets);
    }

    public static void DrawNameInput(SpriteBatch spriteBatch, Rectangle bounds)
    {
        DrawStatic(spriteBatch, NameInputTexturePath, bounds);
    }

    public static void DrawBronzeInset(
        SpriteBatch spriteBatch,
        Rectangle bounds,
        bool highlighted)
    {
        DrawStatic(spriteBatch, SignboardTexturePath, bounds, highlighted ? Color.White : new Color(232, 222, 205));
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

    private static void DrawStatic(SpriteBatch spriteBatch, string texturePath, Rectangle bounds)
    {
        DrawStatic(spriteBatch, texturePath, bounds, Color.White);
    }

    private static void DrawStatic(SpriteBatch spriteBatch, string texturePath, Rectangle bounds, Color color)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        spriteBatch.Draw(ModContent.Request<Texture2D>(texturePath).Value, bounds, color);
    }

    private readonly record struct SliceInsets(int Left, int Top, int Right, int Bottom);

    private readonly record struct SliceAxis(
        int SourceStart,
        int SourceLength,
        int TargetStart,
        int TargetLength);
}
