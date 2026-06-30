using System;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasMultiplayerSettingRow : UIElement
{
    private readonly Func<string> _title;
    private readonly Func<bool> _value;
    private readonly Func<string> _enabledText;
    private readonly Func<string> _disabledText;
    private readonly Action _toggle;

    public AtlasMultiplayerSettingRow(
        Func<string> title,
        Func<bool> value,
        Func<string> enabledText,
        Func<string> disabledText,
        Action toggle)
    {
        _title = title;
        _value = value;
        _enabledText = enabledText;
        _disabledText = disabledText;
        _toggle = toggle;
        Width.Set(0f, 1f);
        Height.Set(60f, 0f);
        OnLeftClick += Toggle;
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (IsMouseHovering)
        {
            Main.LocalPlayer.mouseInterface = true;
        }
    }

    public override void MouseOver(UIMouseEvent evt)
    {
        base.MouseOver(evt);
        AtlasUISounds.PlayHover();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        AtlasPanelRenderer.DrawBronzeInset(spriteBatch, bounds, IsMouseHovering);

        Utils.DrawBorderString(
            spriteBatch,
            _title(),
            new Vector2(bounds.X + 16f, bounds.Y + 9f),
            AtlasTheme.RowTitleText,
            0.62f);

        Utils.DrawBorderString(
            spriteBatch,
            _value() ? _enabledText() : _disabledText(),
            new Vector2(bounds.X + 16f, bounds.Y + 32f),
            _value() ? AtlasTheme.HighlightPulseInner : AtlasTheme.RowSecondaryText,
            0.58f);
    }

    private void Toggle(UIMouseEvent evt, UIElement listeningElement)
    {
        _toggle();
        AtlasUISounds.PlayButtonClick();
    }
}
