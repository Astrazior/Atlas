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
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasPylonRow : UIElement
{
    private readonly AtlasPylonInfo _info;

    public AtlasPylonRow(AtlasPylonInfo info)
    {
        _info = info;
        Width.Set(0f, 1f);
        Height.Set(58f, 0f);
        OnLeftClick += FocusPylon;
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

        DrawIcon(spriteBatch, bounds);

        Utils.DrawBorderString(
            spriteBatch,
            _info.DisplayName,
            new Vector2(bounds.X + 53f, bounds.Y + 9f),
            AtlasTheme.RowTitleText,
            0.75f);

        Utils.DrawBorderString(
            spriteBatch,
            _info.Details,
            new Vector2(bounds.X + 53f, bounds.Y + 31f),
            AtlasTheme.RowSecondaryText,
            0.58f);

        var favoriteTarget = AtlasFavoriteTargetFactory.CreatePylon(_info);
        AtlasFavoriteButtonRenderer.Draw(spriteBatch, bounds, favoriteTarget);

        if (IsMouseHovering)
        {
            if (!AtlasFavoriteButtonRenderer.TryRequestTooltip(bounds, favoriteTarget))
            {
                AtlasPaperTooltip.Request(
                    Language.GetTextValue("Mods.Atlas.UI.Pylons.RowTooltip"));
            }
        }
    }

    private void DrawIcon(SpriteBatch spriteBatch, Rectangle bounds)
    {
        Main.instance.LoadItem(_info.FallbackItemId);
        var icon = TextureAssets.Item[_info.FallbackItemId].Value;
        var iconScale = MathF.Min(34f / icon.Width, 34f / icon.Height);

        spriteBatch.Draw(
            icon,
            new Vector2(bounds.X + 28f, bounds.Center.Y),
            null,
            Color.White,
            0f,
            icon.Size() * 0.5f,
            iconScale,
            SpriteEffects.None,
            0f);
    }

    private void FocusPylon(UIMouseEvent evt, UIElement listeningElement)
    {
        var favoriteTarget = AtlasFavoriteTargetFactory.CreatePylon(_info);
        if (AtlasFavoriteButtonRenderer.TryHandleClick(
                GetDimensions().ToRectangle(),
                favoriteTarget))
        {
            return;
        }

        AtlasMapFocusController.HandlePointClick(_info.WorldPosition, _info.DisplayName);
    }
}
