using System;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasBareIconButton : UIElement
{
    private readonly Func<Texture2D> _texture;
    private readonly Func<string> _tooltip;
    private readonly Action _onClick;
    private readonly Color _color;
    private readonly Vector2? _maxDrawSize;
    private readonly bool _playClickSound;
    private bool _visible = true;
    private bool _active;

    public AtlasBareIconButton(
        Func<Texture2D> texture,
        Func<string> tooltip,
        Action onClick,
        Color? color = null,
        Vector2? maxDrawSize = null,
        bool playClickSound = true)
    {
        _texture = texture;
        _tooltip = tooltip;
        _onClick = onClick;
        _color = color ?? Color.White;
        _maxDrawSize = maxDrawSize;
        _playClickSound = playClickSound;
        OnLeftClick += HandleClick;
    }

    public void SetActive(bool active)
    {
        _active = active;
    }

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
        var texture = _texture();
        var maxDrawSize = _maxDrawSize ?? new Vector2(
            MathF.Min(bounds.Width, bounds.Height) - 4f);
        var scale = MathF.Min(maxDrawSize.X / texture.Width, maxDrawSize.Y / texture.Height);

        if (IsMouseHovering || _active)
        {
            scale *= 1.08f;
        }

        spriteBatch.Draw(
            texture,
            bounds.Center.ToVector2(),
            null,
            _color,
            0f,
            texture.Size() * 0.5f,
            scale,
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
