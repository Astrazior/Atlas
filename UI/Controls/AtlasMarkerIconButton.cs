using System;
using Atlas.UI.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasMarkerIconButton : UIElement
{
    private readonly Func<string> _selectedIconKey;
    private readonly Action<string> _select;
    private readonly string _iconKey;

    public AtlasMarkerIconButton(string iconKey, Func<string> selectedIconKey, Action<string> select)
    {
        _iconKey = iconKey;
        _selectedIconKey = selectedIconKey;
        _select = select;
        OnLeftClick += Select;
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
        var selected = _selectedIconKey() == _iconKey;
        var texture = ModContent.Request<Texture2D>("Atlas/Assets/UI/Frames/slot").Value;
        var color = selected || IsMouseHovering
            ? Color.White
            : new Color(232, 222, 205);

        spriteBatch.Draw(texture, bounds, color);
        AtlasCustomMarkerIconRenderer.Draw(spriteBatch, _iconKey, bounds.Center.ToVector2(), bounds.Width - 6f);
    }

    private void Select(UIMouseEvent evt, UIElement listeningElement)
    {
        AtlasUISounds.PlayButtonClick();
        _select(_iconKey);
    }
}
