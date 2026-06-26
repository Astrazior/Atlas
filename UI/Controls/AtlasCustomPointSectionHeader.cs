using System;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI;
using Terraria.UI.Chat;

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
        ChatManager.DrawColorCodedString(
            spriteBatch,
            FontAssets.MouseText.Value,
            _text(),
            new Vector2(bounds.X + 3f, bounds.Y + 3f),
            AtlasTheme.PanelTitleText,
            0f,
            Vector2.Zero,
            new Vector2(0.62f),
            -1f,
            true);
    }
}
