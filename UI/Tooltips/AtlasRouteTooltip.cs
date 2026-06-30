using System;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.UI.Chat;

namespace Atlas.UI.Tooltips;

public static class AtlasRouteTooltip
{
    private const float TitleScale = 0.82f;
    private const float NameScale = 0.78f;
    private const float DetailScale = 0.68f;
    private const int Padding = 10;
    private const int Offset = 18;
    private const float MaxTextWidth = 260f;
    private static bool _requested;
    private static bool _active;
    private static string _targetName = string.Empty;
    private static string _distanceText = string.Empty;

    public static void Clear()
    {
        _requested = false;
        _active = false;
        _targetName = string.Empty;
        _distanceText = string.Empty;
    }

    public static void RequestInactive()
    {
        _requested = true;
        _active = false;
        _targetName = string.Empty;
        _distanceText = string.Empty;
    }

    public static void RequestActive(string targetName, string distanceText)
    {
        _requested = true;
        _active = true;
        _targetName = targetName;
        _distanceText = distanceText;
    }

    public static void DrawPending(SpriteBatch spriteBatch)
    {
        if (!_requested)
        {
            return;
        }

        var font = FontAssets.MouseText.Value;
        if (!_active)
        {
            DrawInactive(spriteBatch, font);
            _requested = false;
            return;
        }

        DrawActive(spriteBatch, font);
        _requested = false;
    }

    private static void DrawInactive(SpriteBatch spriteBatch, DynamicSpriteFont font)
    {
        var text = Language.GetTextValue("Mods.Atlas.UI.NavigationArrow.PanelInactiveTooltip");
        var width = (int)MathF.Ceiling(font.MeasureString(text).X * NameScale) + Padding * 2;
        var height = (int)MathF.Ceiling(font.LineSpacing * NameScale) + Padding * 2;
        var bounds = GetBounds(Math.Max(width, 150), height);

        AtlasPanelRenderer.DrawParchmentTooltip(spriteBatch, bounds);
        DrawText(
            spriteBatch,
            font,
            text,
            new Vector2(bounds.X + Padding, bounds.Y + Padding),
            AtlasTheme.InkTitle,
            NameScale,
            bold: true);
    }

    private static void DrawActive(SpriteBatch spriteBatch, DynamicSpriteFont font)
    {
        var title = Language.GetTextValue("Mods.Atlas.UI.NavigationArrow.PanelActiveTitle");
        var hint = Language.GetTextValue("Mods.Atlas.UI.NavigationArrow.PanelActiveClearHint");
        var targetName = TrimToWidth(font, _targetName, NameScale, MaxTextWidth);
        var width = GetActiveWidth(font, title, targetName, _distanceText, hint);
        var lineHeight = font.LineSpacing;
        var height = (int)MathF.Ceiling(
            Padding * 2
            + lineHeight * TitleScale
            + 3f
            + lineHeight * NameScale
            + 2f
            + lineHeight * DetailScale
            + 5f
            + lineHeight * DetailScale);
        var bounds = GetBounds(width, height);
        var position = new Vector2(bounds.X + Padding, bounds.Y + Padding);

        AtlasPanelRenderer.DrawParchmentTooltip(spriteBatch, bounds);
        DrawText(spriteBatch, font, title, position, AtlasTheme.InkTitle, TitleScale, bold: true);

        position.Y += lineHeight * TitleScale + 3f;
        DrawText(spriteBatch, font, targetName, position, AtlasTheme.InkText, NameScale, bold: true);

        position.Y += lineHeight * NameScale + 2f;
        DrawText(spriteBatch, font, _distanceText, position, AtlasTheme.InkDialogText, DetailScale);

        position.Y += lineHeight * DetailScale + 5f;
        DrawText(spriteBatch, font, hint, position, AtlasTheme.InkDialogText, DetailScale);
    }

    private static int GetActiveWidth(
        DynamicSpriteFont font,
        string title,
        string targetName,
        string distanceText,
        string hint)
    {
        var width = MathF.Max(
            font.MeasureString(title).X * TitleScale,
            font.MeasureString(targetName).X * NameScale);
        width = MathF.Max(width, font.MeasureString(distanceText).X * DetailScale);
        width = MathF.Max(width, font.MeasureString(hint).X * DetailScale);
        return (int)MathF.Ceiling(Math.Clamp(width + Padding * 2, 180f, MaxTextWidth + Padding * 2));
    }

    private static Rectangle GetBounds(int width, int height)
    {
        var x = Main.mouseX + Offset;
        var y = Main.mouseY + Offset;

        if (x + width + Offset > Main.screenWidth)
        {
            x = Main.mouseX - width - Offset;
        }

        if (y + height + Offset > Main.screenHeight)
        {
            y = Main.mouseY - height - Offset;
        }

        x = Math.Clamp(x, Offset, Math.Max(Offset, Main.screenWidth - width - Offset));
        y = Math.Clamp(y, Offset, Math.Max(Offset, Main.screenHeight - height - Offset));
        return new Rectangle(x, y, width, height);
    }

    private static void DrawText(
        SpriteBatch spriteBatch,
        DynamicSpriteFont font,
        string text,
        Vector2 position,
        Color color,
        float scale,
        bool bold = false)
    {
        ChatManager.DrawColorCodedString(
            spriteBatch,
            font,
            text,
            position,
            color,
            0f,
            Vector2.Zero,
            new Vector2(scale),
            -1f,
            true);

        if (!bold)
        {
            return;
        }

        ChatManager.DrawColorCodedString(
            spriteBatch,
            font,
            text,
            position + new Vector2(1f, 0f),
            color,
            0f,
            Vector2.Zero,
            new Vector2(scale),
            -1f,
            true);
    }

    private static string TrimToWidth(DynamicSpriteFont font, string text, float scale, float maxWidth)
    {
        if (font.MeasureString(text).X * scale <= maxWidth)
        {
            return text;
        }

        while (text.Length > 0 && font.MeasureString(text + "...").X * scale > maxWidth)
        {
            text = text[..^1];
        }

        return text + "...";
    }
}
