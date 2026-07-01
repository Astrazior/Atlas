using System;
using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Atlas.Systems;
using Atlas.UI.Controllers;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasCustomPointRow : UIElement
{
    private const float TextLeft = 53f;
    private const float TitleTop = 9f;
    private const float DetailsTop = 31f;
    private const float DetailsScale = 0.58f;
    private const float FavoriteButtonReservedWidth = 58f;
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
            new Vector2(bounds.X + TextLeft, bounds.Y + TitleTop),
            AtlasTheme.RowTitleText,
            0.75f);

        var position = _info.WorldPosition.ToTileCoordinates();
        var detailsMaxWidth = bounds.Width - TextLeft - FavoriteButtonReservedWidth;
        DrawText(
            spriteBatch,
            ResolveDetails(position.X, position.Y),
            new Vector2(bounds.X + TextLeft, bounds.Y + DetailsTop),
            AtlasTheme.RowSecondaryText,
            DetailsScale,
            detailsMaxWidth);

        var favoriteTarget = AtlasFavoriteTargetFactory.CreateCustomPoint(_info.Id);
        AtlasFavoriteButtonRenderer.Draw(spriteBatch, bounds, favoriteTarget);

        if (IsMouseHovering)
        {
            AtlasFavoriteButtonRenderer.TryRequestTooltip(bounds, favoriteTarget);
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

        AtlasMapFocusController.HandlePointClick(_info.WorldPosition, _info.Name);
    }

    private void EditPoint(UIMouseEvent evt, UIElement listeningElement)
    {
        if (AtlasFavoriteButtonRenderer.IsMouseOver(GetDimensions().ToRectangle()))
        {
            return;
        }

        if (!AtlasCustomPointSystem.CanEditPoint(_info))
        {
            return;
        }

        AtlasUISounds.PlayButtonClick();
        _requestEdit(_info);
    }

    private string ResolveDetails(int tileX, int tileY)
    {
        var details = Language.GetTextValue("Mods.Atlas.UI.CustomPoints.Details", tileX, tileY);
        if (!AtlasMultiplayerSystem.ShowMarkerOwners || string.IsNullOrWhiteSpace(_info.CreatorDisplayName))
        {
            return details;
        }

        return Language.GetTextValue(
            "Mods.Atlas.UI.CustomPoints.DetailsWithOwner",
            tileX,
            tileY,
            _info.CreatorDisplayName);
    }

    private static void DrawText(
        SpriteBatch spriteBatch,
        string text,
        Vector2 position,
        Color color,
        float scale,
        float? maxWidth = null)
    {
        if (maxWidth is not null)
        {
            scale = FitScale(FontAssets.MouseText.Value, text, scale, maxWidth.Value);
        }

        Utils.DrawBorderString(
            spriteBatch,
            text,
            position,
            color,
            scale);
    }

    private static float FitScale(DynamicSpriteFont font, string text, float scale, float maxWidth)
    {
        var textWidth = font.MeasureString(text).X;
        if (textWidth <= 0f || textWidth * scale <= maxWidth)
        {
            return scale;
        }

        return maxWidth / textWidth;
    }
}
