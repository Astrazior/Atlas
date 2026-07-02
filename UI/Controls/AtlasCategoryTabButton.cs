#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

using System;
using Atlas.UI.Styling;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasCategoryTabButton : UIElement
{
    private const string TabTexturePath = "Images/UI/Creative/Infinite_Tabs_B";
    private readonly Func<Texture2D>? _icon;
    private readonly Action<SpriteBatch, Rectangle, Color>? _drawIcon;
    private readonly Func<string> _tooltip;
    private bool _active;

    private bool Visible { get; set; }
    public bool IsMouseOverButton => Visible && ContainsPoint(Main.MouseScreen);

    public AtlasCategoryTabButton(Func<Texture2D> icon, Func<string> tooltip, Action onClick)
        : this(icon, null, tooltip, onClick)
    {
    }

    public AtlasCategoryTabButton(
        Action<SpriteBatch, Rectangle, Color> drawIcon,
        Func<string> tooltip,
        Action onClick)
        : this(null, drawIcon, tooltip, onClick)
    {
    }

    private AtlasCategoryTabButton(
        Func<Texture2D>? icon,
        Action<SpriteBatch, Rectangle, Color>? drawIcon,
        Func<string> tooltip,
        Action onClick)
    {
        _icon = icon;
        _drawIcon = drawIcon;
        _tooltip = tooltip;
        OnLeftClick += (_, _) =>
        {
            AtlasUISounds.PlayButtonClick();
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
        AtlasUISounds.PlayHover();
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

        var iconColor = _active ? Color.White : Color.White * 0.82f;
        if (_drawIcon is not null)
        {
            _drawIcon(spriteBatch, bounds, iconColor);
        }
        else if (_icon is not null)
        {
            DrawTextureIcon(spriteBatch, bounds, _icon(), iconColor);
        }

        if (IsMouseHovering)
        {
            AtlasPaperTooltip.Request(_tooltip());
        }
    }

    private static void DrawTextureIcon(SpriteBatch spriteBatch, Rectangle bounds, Texture2D icon, Color iconColor)
    {
        var iconScale = MathF.Min(25f / icon.Width, 25f / icon.Height);
        spriteBatch.Draw(
            icon,
            new Vector2(bounds.X + 20f, bounds.Y + 18f),
            null,
            iconColor,
            0f,
            icon.Size() * 0.5f,
            iconScale,
            SpriteEffects.None,
            0f);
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
#pragma warning restore CS8632
