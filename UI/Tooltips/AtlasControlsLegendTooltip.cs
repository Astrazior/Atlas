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

public static class AtlasControlsLegendTooltip
{
    private const float TitleScale = 0.86f;
    private const float KeyScale = 0.78f;
    private const float DescriptionScale = 0.72f;
    private const int Padding = 12;
    private const int Offset = 18;
    private const int Width = 352;
    private const int KeyColumnWidth = 102;
    private const int RowGap = 5;
    private static bool _requested;

    private static readonly (string Key, string Description)[] Rows =
    [
        ("LeftClick", "LeftClickDescription"),
        ("ShiftLeftClick", "ShiftLeftClickDescription"),
        ("RightClick", "RightClickDescription")
    ];

    public static void Clear()
    {
        _requested = false;
    }

    public static void Request()
    {
        _requested = true;
    }

    public static void DrawPending(SpriteBatch spriteBatch)
    {
        if (!_requested)
        {
            return;
        }

        var font = FontAssets.MouseText.Value;
        var title = Language.GetTextValue("Mods.Atlas.UI.Legend.Title");
        var rowHeight = (int)MathF.Ceiling(font.LineSpacing * MathF.Max(KeyScale, DescriptionScale)) + RowGap;
        var titleHeight = (int)MathF.Ceiling(font.LineSpacing * TitleScale);
        var height = Padding * 2 + titleHeight + 8 + Rows.Length * rowHeight - RowGap;
        var x = Main.mouseX + Offset;
        var y = Main.mouseY + Offset;

        if (x + Width + Offset > Main.screenWidth)
        {
            x = Main.mouseX - Width - Offset;
        }

        if (y + height + Offset > Main.screenHeight)
        {
            y = Main.mouseY - height - Offset;
        }

        x = Math.Clamp(x, Offset, Math.Max(Offset, Main.screenWidth - Width - Offset));
        y = Math.Clamp(y, Offset, Math.Max(Offset, Main.screenHeight - height - Offset));

        AtlasPanelRenderer.DrawParchmentTooltip(
            spriteBatch,
            new Rectangle(x, y, Width, height));

        ChatManager.DrawColorCodedString(
            spriteBatch,
            font,
            title,
            new Vector2(x + Padding, y + Padding),
            AtlasTheme.InkTitle,
            0f,
            Vector2.Zero,
            new Vector2(TitleScale),
            -1f,
            true);

        var rowY = y + Padding + titleHeight + 8;
        foreach (var row in Rows)
        {
            DrawBoldText(
                spriteBatch,
                font,
                Language.GetTextValue($"Mods.Atlas.UI.Legend.{row.Key}"),
                new Vector2(x + Padding, rowY),
                AtlasTheme.InkTitle);

            ChatManager.DrawColorCodedString(
                spriteBatch,
                font,
                Language.GetTextValue($"Mods.Atlas.UI.Legend.{row.Description}"),
                new Vector2(x + Padding + KeyColumnWidth, rowY + 1f),
                AtlasTheme.InkText,
                0f,
                Vector2.Zero,
                new Vector2(DescriptionScale),
                -1f,
                true);

            rowY += rowHeight;
        }

        _requested = false;
    }

    private static void DrawBoldText(
        SpriteBatch spriteBatch,
        DynamicSpriteFont font,
        string text,
        Vector2 position,
        Color color)
    {
        ChatManager.DrawColorCodedString(
            spriteBatch,
            font,
            text,
            position,
            color,
            0f,
            Vector2.Zero,
            new Vector2(KeyScale),
            -1f,
            true);

        ChatManager.DrawColorCodedString(
            spriteBatch,
            font,
            text,
            position + new Vector2(1f, 0f),
            color,
            0f,
            Vector2.Zero,
            new Vector2(KeyScale),
            -1f,
            true);
    }
}
