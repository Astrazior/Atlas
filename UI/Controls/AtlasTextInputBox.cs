using System;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Atlas.UI.Controls;

public sealed class AtlasTextInputBox : UIElement
{
    private const int MaxLength = 40;
    private const float TextLeftPadding = 18f;
    private const float TextTopPadding = 10f;
    private const float TextRightPadding = 18f;

    private readonly Func<string> _placeholder;
    private bool _focused;
    private int _textBlinkerCount;
    private int _textBlinkerState;

    public string Text { get; set; }

    public AtlasTextInputBox(string text, Func<string> placeholder)
    {
        Text = text;
        _placeholder = placeholder;
    }

    public override void LeftClick(UIMouseEvent evt)
    {
        base.LeftClick(evt);
        Focused = true;
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (IsMouseHovering)
        {
            Main.LocalPlayer.mouseInterface = true;
        }

        if (!ContainsPoint(Main.MouseScreen) && Main.mouseLeft)
        {
            Focused = false;
        }
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        AtlasPanelRenderer.DrawNameInput(spriteBatch, bounds);

        if (_focused)
        {
            Main.LocalPlayer.mouseInterface = true;
            PlayerInput.WritingText = true;
            Main.instance.HandleIME();

            var newText = Main.GetInputText(Text);
            if (newText.Length > MaxLength)
            {
                newText = newText[..MaxLength];
            }

            if (!newText.Equals(Text, StringComparison.Ordinal))
            {
                Text = newText;
            }

            if (JustPressed(Keys.Tab) || JustPressed(Keys.Enter) || JustPressed(Keys.Escape))
            {
                Focused = false;
            }

            if (++_textBlinkerCount >= 20)
            {
                _textBlinkerState = (_textBlinkerState + 1) % 2;
                _textBlinkerCount = 0;
            }
        }

        var text = Text.Length == 0 && !_focused ? _placeholder() : Text;
        if (_focused && _textBlinkerState == 1)
        {
            text += "|";
        }

        var color = Text.Length == 0 && !_focused ? AtlasTheme.RowSecondaryText : AtlasTheme.RowTitleText;
        var font = FontAssets.MouseText.Value;
        var scale = 0.72f;
        text = TrimToWidth(font, text, scale, bounds.Width - TextLeftPadding - TextRightPadding);

        ChatManager.DrawColorCodedString(
            spriteBatch,
            font,
            text,
            new Vector2(bounds.X + TextLeftPadding, bounds.Y + TextTopPadding),
            color,
            0f,
            Vector2.Zero,
            new Vector2(scale),
            -1f,
            true);
    }

    private bool Focused
    {
        get => _focused;
        set
        {
            if (_focused == value)
            {
                return;
            }

            _focused = value;
            if (_focused)
            {
                Main.clrInput();
            }

            _textBlinkerCount = 0;
            _textBlinkerState = 0;
        }
    }

    private static bool JustPressed(Keys key)
    {
        return Main.inputText.IsKeyDown(key) && !Main.oldInputText.IsKeyDown(key);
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
