using System;
using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Atlas.UI.Controllers;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Localization;
using Terraria.UI;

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
        Height.Set(58f, 0f);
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
        AtlasUISounds.PlayHover();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        AtlasPanelRenderer.DrawBronzeInset(spriteBatch, bounds, IsMouseHovering);
        AtlasCustomMarkerIconRenderer.Draw(
            spriteBatch,
            _info.IconKey,
            new Vector2(bounds.X + 28f, bounds.Center.Y),
            38f);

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

        var favoriteTarget = AtlasFavoriteTargetFactory.CreateCustomPoint(_info.Id);
        AtlasFavoriteButtonRenderer.Draw(spriteBatch, bounds, favoriteTarget);

        if (IsMouseHovering)
        {
            if (!AtlasFavoriteButtonRenderer.TryRequestTooltip(bounds, favoriteTarget))
            {
                AtlasPaperTooltip.Request(Language.GetTextValue("Mods.Atlas.UI.CustomPoints.RowTooltip"));
            }
        }
    }

    private void FocusPoint(UIMouseEvent evt, UIElement listeningElement)
    {
        var favoriteTarget = AtlasFavoriteTargetFactory.CreateCustomPoint(_info.Id);
        if (AtlasFavoriteButtonRenderer.TryHandleClick(
                GetDimensions().ToRectangle(),
                favoriteTarget))
        {
            return;
        }

        if (!_info.Hidden)
        {
            AtlasMapFocusController.Focus(_info.WorldPosition);
        }
    }

    private void EditPoint(UIMouseEvent evt, UIElement listeningElement)
    {
        if (AtlasFavoriteButtonRenderer.IsMouseOver(GetDimensions().ToRectangle()))
        {
            return;
        }

        AtlasUISounds.PlayButtonClick();
        _requestEdit(_info);
    }

    private static void DrawText(
        SpriteBatch spriteBatch,
        string text,
        Vector2 position,
        Color color,
        float scale)
    {
        Utils.DrawBorderString(
            spriteBatch,
            text,
            position,
            color,
            scale);
    }
}
