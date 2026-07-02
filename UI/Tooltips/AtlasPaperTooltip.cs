#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

using System;
using System.Collections.Generic;
using System.Linq;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI.Chat;

namespace Atlas.UI.Tooltips;

public static class AtlasPaperTooltip
{
    private const float MaxTextWidth = 280f;
    private const float TextScale = 0.78f;
    private const int Padding = 11;
    private const int Offset = 18;
    private static string? _pendingText;

    public static void Clear()
    {
        _pendingText = null;
    }

    public static void Request(string? text)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            _pendingText = text;
        }
    }

    public static void DrawPending(SpriteBatch spriteBatch)
    {
        if (string.IsNullOrWhiteSpace(_pendingText))
        {
            return;
        }

        var font = FontAssets.MouseText.Value;
        var lines = WrapText(_pendingText, MaxTextWidth, TextScale);
        var lineHeight = font.LineSpacing * TextScale;
        var textWidth = lines.Max(line => font.MeasureString(line).X * TextScale);
        var width = (int)MathF.Ceiling(textWidth) + Padding * 2;
        var height = (int)MathF.Ceiling(lineHeight * lines.Count) + Padding * 2;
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

        AtlasPanelRenderer.DrawParchmentTooltip(
            spriteBatch,
            new Rectangle(x, y, width, height));

        for (var index = 0; index < lines.Count; index++)
        {
            ChatManager.DrawColorCodedString(
                spriteBatch,
                font,
                lines[index],
                new Vector2(x + Padding, y + Padding + index * lineHeight),
                AtlasTheme.InkTooltipText,
                0f,
                Vector2.Zero,
                new Vector2(TextScale),
                -1f,
                true);
        }

        _pendingText = null;
    }

    private static List<string> WrapText(string text, float maxWidth, float scale)
    {
        var font = FontAssets.MouseText.Value;
        var lines = new List<string>();

        foreach (var paragraph in text.Replace("\r", string.Empty).Split('\n'))
        {
            if (string.IsNullOrWhiteSpace(paragraph))
            {
                lines.Add(string.Empty);
                continue;
            }

            var current = string.Empty;
            foreach (var word in paragraph.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                var candidate = string.IsNullOrEmpty(current)
                    ? word
                    : $"{current} {word}";

                if (font.MeasureString(candidate).X * scale <= maxWidth
                    || string.IsNullOrEmpty(current))
                {
                    current = candidate;
                    continue;
                }

                lines.Add(current);
                current = word;
            }

            if (!string.IsNullOrEmpty(current))
            {
                lines.Add(current);
            }
        }

        return lines.Count == 0 ? [string.Empty] : lines;
    }
}
#pragma warning restore CS8632
