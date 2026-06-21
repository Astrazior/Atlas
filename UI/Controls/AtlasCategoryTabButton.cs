using System;
using Atlas.UI.Styling;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasCategoryTabButton : UIElement
{
    private const string TabTexturePath = "Images/UI/Creative/Infinite_Tabs_B";
    private readonly Func<Texture2D> _icon;
    private readonly Func<string> _tooltip;
    private bool _active;

    private bool Visible { get; set; }
    public bool IsMouseOverButton => Visible && ContainsPoint(Main.MouseScreen);

    public AtlasCategoryTabButton(Func<Texture2D> icon, Func<string> tooltip, Action onClick)
    {
        _icon = icon;
        _tooltip = tooltip;
        OnLeftClick += (_, _) =>
        {
            SoundEngine.PlaySound(SoundID.MenuOpen);
            onClick();
        };
    }

    public void SetActive(bool active)
    {
        _active = active;
    }

    public void Show()
    {
        Visible = true;
    }

    public void Hide()
    {
        Visible = false;
    }

    public override void Update(GameTime gameTime)
    {
        if (!Visible)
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
        SoundEngine.PlaySound(SoundID.MenuTick);
    }

    public override bool ContainsPoint(Vector2 point)
    {
        return Visible && base.ContainsPoint(point);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (Visible)
        {
            base.Draw(spriteBatch);
        }
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        var tabTexture = Main.Assets.Request<Texture2D>(TabTexturePath).Value;
        var column = _active ? 1 : 0;
        var row = (_active ? 2 : 0) + (IsMouseHovering ? 1 : 0);
        var tabFrame = tabTexture.Frame(2, 4, column, row);
        tabFrame.Width -= 2;
        tabFrame.Height -= 2;

        spriteBatch.Draw(
            tabTexture,
            new Vector2(bounds.X, bounds.Y),
            tabFrame,
            ResolveTabColor());

        var icon = _icon();
        var iconScale = MathF.Min(25f / icon.Width, 25f / icon.Height);
        spriteBatch.Draw(
            icon,
            new Vector2(bounds.X + 20f, bounds.Y + 18f),
            null,
            _active ? Color.White : Color.White * 0.82f,
            0f,
            icon.Size() * 0.5f,
            iconScale,
            SpriteEffects.None,
            0f);

        if (IsMouseHovering)
        {
            AtlasPaperTooltip.Request(_tooltip());
        }
    }

    private Color ResolveTabColor()
    {
        if (_active)
        {
            return IsMouseHovering
                ? AtlasTheme.TabActiveHovered
                : AtlasTheme.TabActive;
        }

        return IsMouseHovering
            ? AtlasTheme.TabInactiveHovered
            : AtlasTheme.TabInactive;
    }
}
