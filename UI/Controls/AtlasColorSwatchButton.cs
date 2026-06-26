using System;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasColorSwatchButton : UIElement
{
    private readonly Func<Color> _selectedColor;
    private readonly Action<Color> _select;
    private readonly Color _color;

    public AtlasColorSwatchButton(Color color, Func<Color> selectedColor, Action<Color> select)
    {
        _color = color;
        _selectedColor = selectedColor;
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
        var selected = _selectedColor() == _color;
        var border = selected || IsMouseHovering
            ? AtlasTheme.InsetBorderHighlighted
            : AtlasTheme.InsetBorder;
        var pixel = TextureAssets.MagicPixel.Value;

        spriteBatch.Draw(pixel, bounds, Color.Black * 0.45f);
        spriteBatch.Draw(pixel, new Rectangle(bounds.X + 2, bounds.Y + 2, bounds.Width - 4, bounds.Height - 4), border);
        spriteBatch.Draw(pixel, new Rectangle(bounds.X + 5, bounds.Y + 5, bounds.Width - 10, bounds.Height - 10), _color);
    }

    private void Select(UIMouseEvent evt, UIElement listeningElement)
    {
        _select(_color);
    }
}
