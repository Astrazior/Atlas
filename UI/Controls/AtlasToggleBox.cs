using System;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasToggleBox : UIElement
{
    private readonly Func<string> _label;
    private readonly Func<string> _activeLabel;
    private readonly string _texturePath;
    private readonly string _activeTexturePath;

    public bool Value { get; private set; }

    public AtlasToggleBox(
        bool value,
        Func<string> label,
        Func<string> activeLabel,
        string texturePath = "Atlas/Assets/UI/Buttons/view",
        string activeTexturePath = "Atlas/Assets/UI/Buttons/hidden")
    {
        Value = value;
        _label = label;
        _activeLabel = activeLabel;
        _texturePath = texturePath;
        _activeTexturePath = activeTexturePath;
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

    public override void MouseOver(UIMouseEvent evt)
    {
        base.MouseOver(evt);
        AtlasUISounds.PlayHover();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        var texturePath = Value
            ? _activeTexturePath
            : _texturePath;
        var texture = ModContent.Request<Texture2D>(texturePath).Value;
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
            AtlasPaperTooltip.Request(Value ? _activeLabel() : _label());
        }
    }

    private void Toggle(UIMouseEvent evt, UIElement listeningElement)
    {
        Value = !Value;
        AtlasUISounds.PlayButtonClick();
    }
}
