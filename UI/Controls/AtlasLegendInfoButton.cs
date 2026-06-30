using System;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasLegendInfoButton : UIElement
{
    private const string TexturePath = "Atlas/Assets/UI/Buttons/info";
    private bool _visible = true;

    public void Show()
    {
        _visible = true;
    }

    public void Hide()
    {
        _visible = false;
    }

    public override void Update(GameTime gameTime)
    {
        if (!_visible)
        {
            return;
        }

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

    public override bool ContainsPoint(Vector2 point)
    {
        return _visible && base.ContainsPoint(point);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (_visible)
        {
            base.Draw(spriteBatch);
        }
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        var texture = ModContent.Request<Texture2D>(TexturePath).Value;
        var maxSize = MathF.Min(bounds.Width, bounds.Height) - 2f;
        var scale = MathF.Min(maxSize / texture.Width, maxSize / texture.Height);

        if (IsMouseHovering)
        {
            scale *= 1.08f;
        }

        spriteBatch.Draw(
            texture,
            bounds.Center.ToVector2(),
            null,
            Color.White,
            0f,
            texture.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);

        if (IsMouseHovering)
        {
            AtlasControlsLegendTooltip.Request();
        }
    }
}
