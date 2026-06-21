using System;
using Atlas.UI.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasMapIconButton : UIElement
{
    private readonly Func<Texture2D> _texture;
    private readonly string _hoverText;
    private readonly Action _onClick;
    private bool _active;

    public AtlasMapIconButton(Func<Texture2D> texture, string hoverText, Action onClick)
    {
        _texture = texture;
        _hoverText = hoverText;
        _onClick = onClick;
        OnLeftClick += HandleClick;
    }

    public void SetActive(bool active)
    {
        _active = active;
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
        SoundEngine.PlaySound(SoundID.MenuTick);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        if (IsMouseHovering)
        {
            Main.hoverItemName = _hoverText;
        }

        AtlasPanelRenderer.DrawBronzeInset(spriteBatch, bounds, IsMouseHovering || _active);

        var texture = _texture();
        var scale = MathF.Min(30f / texture.Width, 30f / texture.Height);
        if (IsMouseHovering)
        {
            scale *= 1.06f;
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
    }

    private void HandleClick(UIMouseEvent evt, UIElement listeningElement)
    {
        SoundEngine.PlaySound(SoundID.MenuOpen);
        _onClick();
    }
}
