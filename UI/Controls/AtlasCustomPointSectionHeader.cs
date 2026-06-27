using System;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasCustomPointSectionHeader : UIElement
{
    private readonly Func<string> _text;

    public AtlasCustomPointSectionHeader(Func<string> text)
    {
        _text = text;
        Width.Set(0f, 1f);
        Height.Set(24f, 0f);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        Utils.DrawBorderString(
            spriteBatch,
            _text(),
            new Vector2(bounds.X + 3f, bounds.Y + 3f),
            AtlasTheme.PanelTitleText,
            0.62f);
    }
}
