using Atlas.Data.Models;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Localization;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasUnavailableFavoriteRow : UIElement
{
    private readonly AtlasFavoriteTarget _target;

    public AtlasUnavailableFavoriteRow(AtlasFavoriteTarget target)
    {
        _target = target;
        Width.Set(0f, 1f);
        Height.Set(58f, 0f);
        OnLeftClick += RemoveFavorite;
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

        Utils.DrawBorderString(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.Favorites.Unavailable"),
            new Vector2(bounds.X + 20f, bounds.Y + 9f),
            AtlasTheme.RowTitleText,
            0.75f);

        Utils.DrawBorderString(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.Favorites.UnavailableDetails"),
            new Vector2(bounds.X + 20f, bounds.Y + 31f),
            AtlasTheme.RowSecondaryText,
            0.58f);

        AtlasFavoriteButtonRenderer.Draw(spriteBatch, bounds, _target);
        if (IsMouseHovering)
        {
            AtlasFavoriteButtonRenderer.TryRequestTooltip(bounds, _target);
        }
    }

    private void RemoveFavorite(UIMouseEvent evt, UIElement listeningElement)
    {
        AtlasFavoriteButtonRenderer.TryHandleClick(GetDimensions().ToRectangle(), _target);
    }
}
