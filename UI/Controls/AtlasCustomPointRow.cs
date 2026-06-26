using System;
using Atlas.Data.Models;
using Atlas.UI.Controllers;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Atlas.UI.Controls;

public sealed class AtlasCustomPointRow : UIElement
{
    private readonly AtlasCustomPointInfo _info;
    private readonly Action<AtlasCustomPointInfo> _requestEdit;

    public AtlasCustomPointRow(AtlasCustomPointInfo info, Action<AtlasCustomPointInfo> requestEdit)
    {
        _info = info;
        _requestEdit = requestEdit;
        Width.Set(0f, 1f);
        Height.Set(54f, 0f);
        OnLeftClick += FocusPoint;
        OnRightClick += EditPoint;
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
        AtlasPanelRenderer.DrawBronzeInset(spriteBatch, bounds, IsMouseHovering);
        DrawMarker(spriteBatch, new Vector2(bounds.X + 28f, bounds.Center.Y), _info.Color);

        DrawText(
            spriteBatch,
            _info.Name,
            new Vector2(bounds.X + 53f, bounds.Y + 9f),
            AtlasTheme.RowTitleText,
            0.75f);

        var position = _info.WorldPosition.ToTileCoordinates();
        DrawText(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.CustomPoints.Details", position.X, position.Y),
            new Vector2(bounds.X + 53f, bounds.Y + 31f),
            AtlasTheme.RowSecondaryText,
            0.58f);

        if (IsMouseHovering)
        {
            AtlasPaperTooltip.Request(Language.GetTextValue("Mods.Atlas.UI.CustomPoints.RowTooltip"));
        }
    }

    private static void DrawMarker(SpriteBatch spriteBatch, Vector2 center, Color color)
    {
        var pixel = TextureAssets.MagicPixel.Value;
        var centerX = (int)center.X;
        var centerY = (int)center.Y;

        for (var y = -13; y <= 13; y++)
        {
            var halfWidth = 13 - Math.Abs(y);
            if (halfWidth <= 0)
            {
                continue;
            }

            spriteBatch.Draw(pixel, new Rectangle(centerX - halfWidth, centerY + y, halfWidth * 2 + 1, 1), Color.Black * 0.58f);
        }

        for (var y = -10; y <= 10; y++)
        {
            var halfWidth = 10 - Math.Abs(y);
            if (halfWidth <= 0)
            {
                continue;
            }

            spriteBatch.Draw(pixel, new Rectangle(centerX - halfWidth, centerY + y, halfWidth * 2 + 1, 1), color);
        }
    }

    private void FocusPoint(UIMouseEvent evt, UIElement listeningElement)
    {
        if (!_info.Hidden)
        {
            AtlasMapFocusController.Focus(_info.WorldPosition);
        }
    }

    private void EditPoint(UIMouseEvent evt, UIElement listeningElement)
    {
        SoundEngine.PlaySound(SoundID.MenuOpen);
        _requestEdit(_info);
    }

    private static void DrawText(
        SpriteBatch spriteBatch,
        string text,
        Vector2 position,
        Color color,
        float scale)
    {
        ChatManager.DrawColorCodedString(
            spriteBatch,
            FontAssets.MouseText.Value,
            text,
            position,
            color,
            0f,
            Vector2.Zero,
            new Vector2(scale),
            -1f,
            true);
    }
}
