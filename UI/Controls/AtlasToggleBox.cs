using System;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasToggleBox : UIElement
{
    private readonly Func<string> _label;
    private readonly Func<string> _activeLabel;

    public bool Value { get; set; }

    public AtlasToggleBox(bool value, Func<string> label, Func<string> activeLabel)
    {
        Value = value;
        _label = label;
        _activeLabel = activeLabel;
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
        SoundEngine.PlaySound(SoundID.MenuTick);
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        var texturePath = Value
            ? "Atlas/Assets/UI/Buttons/hidden"
            : "Atlas/Assets/UI/Buttons/view";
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
        SoundEngine.PlaySound(SoundID.MenuOpen);
    }
}
