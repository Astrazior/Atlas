using System;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Atlas.UI.Controls;

public sealed class AtlasToggleBox : UIElement
{
    private readonly Func<string> _label;

    public bool Value { get; set; }

    public AtlasToggleBox(bool value, Func<string> label)
    {
        Value = value;
        _label = label;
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

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        var box = new Rectangle(bounds.X, bounds.Y + 2, 22, 22);
        AtlasPanelRenderer.DrawBronzeInset(spriteBatch, box, IsMouseHovering);

        if (Value)
        {
            var pixel = TextureAssets.MagicPixel.Value;
            spriteBatch.Draw(pixel, new Rectangle(box.X + 5, box.Y + 10, 5, 5), AtlasTheme.HighlightPulseInner);
            spriteBatch.Draw(pixel, new Rectangle(box.X + 9, box.Y + 7, 5, 8), AtlasTheme.HighlightPulseInner);
            spriteBatch.Draw(pixel, new Rectangle(box.X + 13, box.Y + 5, 5, 11), AtlasTheme.HighlightPulseInner);
        }

        ChatManager.DrawColorCodedString(
            spriteBatch,
            FontAssets.MouseText.Value,
            _label(),
            new Vector2(bounds.X + 31f, bounds.Y + 1f),
            AtlasTheme.RowTitleText,
            0f,
            Vector2.Zero,
            new Vector2(0.68f),
            -1f,
            true);
    }

    private void Toggle(UIMouseEvent evt, UIElement listeningElement)
    {
        Value = !Value;
    }
}
