using System;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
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

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        var selected = _selectedIconKey() == _iconKey;
        var border = selected || IsMouseHovering
            ? AtlasTheme.InsetBorderHighlighted
            : AtlasTheme.InsetBorder;
        var pixel = TextureAssets.MagicPixel.Value;

        spriteBatch.Draw(pixel, bounds, Color.Black * 0.45f);
        spriteBatch.Draw(pixel, new Rectangle(bounds.X + 2, bounds.Y + 2, bounds.Width - 4, bounds.Height - 4), border);
        spriteBatch.Draw(pixel, new Rectangle(bounds.X + 4, bounds.Y + 4, bounds.Width - 8, bounds.Height - 8), Color.White * 0.1f);
        AtlasCustomMarkerIconRenderer.Draw(spriteBatch, _iconKey, bounds.Center.ToVector2(), bounds.Width - 6f);
    }

    private void Select(UIMouseEvent evt, UIElement listeningElement)
    {
        _select(_iconKey);
    }
}
