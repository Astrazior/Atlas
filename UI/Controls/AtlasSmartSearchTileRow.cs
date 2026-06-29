using System;
using Atlas.Data.Models;
using Atlas.UI.Controllers;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasSmartSearchTileRow : UIElement
{
    private readonly AtlasSmartSearchTileInfo _info;

    public AtlasSmartSearchTileRow(AtlasSmartSearchTileInfo info)
    {
        _info = info;
        Width.Set(0f, 1f);
        Height.Set(58f, 0f);
        OnLeftClick += FocusTile;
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

        if (IsMouseHovering)
        {
            AtlasPaperTooltip.Request(Language.GetTextValue("Mods.Atlas.UI.SmartSearch.RowTooltip"));
        }
    }

    private void DrawIcon(SpriteBatch spriteBatch, Rectangle bounds)
    {
        var center = new Vector2(bounds.X + 28f, bounds.Center.Y);
        if (_info.IconItemId > ItemID.None)
        {
            Main.instance.LoadItem(_info.IconItemId);
            var icon = TextureAssets.Item[_info.IconItemId].Value;
            var scale = MathF.Min(34f / icon.Width, 34f / icon.Height);
            spriteBatch.Draw(
                icon,
                center,
                null,
                Color.White,
                0f,
                icon.Size() * 0.5f,
                scale,
                SpriteEffects.None,
                0f);
            return;
        }

        var swatchBounds = new Rectangle((int)center.X - 12, (int)center.Y - 12, 24, 24);
        spriteBatch.Draw(TextureAssets.MagicPixel.Value, swatchBounds, _info.MapColor);
        spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(swatchBounds.X, swatchBounds.Y, swatchBounds.Width, 2), Color.Black * 0.55f);
        spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(swatchBounds.X, swatchBounds.Bottom - 2, swatchBounds.Width, 2), Color.Black * 0.55f);
        spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(swatchBounds.X, swatchBounds.Y, 2, swatchBounds.Height), Color.Black * 0.55f);
        spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle(swatchBounds.Right - 2, swatchBounds.Y, 2, swatchBounds.Height), Color.Black * 0.55f);
    }

    private void FocusTile(UIMouseEvent evt, UIElement listeningElement)
    {
        AtlasMapFocusController.Focus(_info.WorldPosition);
    }
}
