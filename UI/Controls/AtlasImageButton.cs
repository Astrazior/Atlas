using System;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasImageButton : UIElement
{
    private readonly string _texturePath;
    private readonly Func<string> _tooltip;
    private readonly Action _onClick;
    private readonly bool _playClickSound;

    public AtlasImageButton(
        string texturePath,
        Func<string> tooltip,
        Action onClick,
        bool playClickSound = true)
    {
        _texturePath = texturePath;
        _tooltip = tooltip;
        _onClick = onClick;
        _playClickSound = playClickSound;
        OnLeftClick += HandleClick;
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
        var texture = ModContent.Request<Texture2D>(_texturePath).Value;
        var scale = IsMouseHovering ? 1.06f : 1f;

        spriteBatch.Draw(
            texture,
            bounds.Center.ToVector2(),
            null,
            Color.White,
            0f,
            texture.Size() * 0.5f,
            new Vector2(bounds.Width / (float)texture.Width, bounds.Height / (float)texture.Height) * scale,
            SpriteEffects.None,
            0f);

        if (IsMouseHovering)
        {
            AtlasPaperTooltip.Request(_tooltip());
        }
    }

    private void HandleClick(UIMouseEvent evt, UIElement listeningElement)
    {
        if (_playClickSound)
        {
            AtlasUISounds.PlayButtonClick();
        }

        _onClick();
    }
}
