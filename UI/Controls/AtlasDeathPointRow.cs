using System;
using Atlas.Data.Resolvers;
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

public sealed class AtlasDeathPointRow : UIElement
{
    private readonly Action _requestDelete;

    public AtlasDeathPointRow(Action requestDelete)
    {
        _requestDelete = requestDelete;
        Width.Set(0f, 1f);
        Height.Set(58f, 0f);
        OnLeftClick += FocusDeathPoint;
        OnRightClick += RequestDelete;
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
        var player = Main.LocalPlayer;
        if (!player.showLastDeath)
        {
            return;
        }

        var bounds = GetDimensions().ToRectangle();
        AtlasPanelRenderer.DrawBronzeInset(spriteBatch, bounds, IsMouseHovering);

        Main.instance.LoadItem(ItemID.Tombstone);
        var icon = TextureAssets.Item[ItemID.Tombstone].Value;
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

        Utils.DrawBorderString(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.DeathPoints.LastDeath"),
            new Vector2(bounds.X + 53f, bounds.Y + 9f),
            AtlasTheme.RowTitleText,
            0.75f);

        var position = player.lastDeathPostion.ToTileCoordinates();
        var elapsed = DateTime.Now - player.lastDeathTime;
        var details = Language.GetTextValue(
            "Mods.Atlas.UI.DeathPoints.Details",
            position.X,
            position.Y,
            FormatElapsed(elapsed));

        Utils.DrawBorderString(
            spriteBatch,
            details,
            new Vector2(bounds.X + 53f, bounds.Y + 32f),
            AtlasTheme.RowSecondaryText,
            0.56f);

        var favoriteTarget = AtlasFavoriteTargetFactory.CreateDeathPoint();
        AtlasFavoriteButtonRenderer.Draw(spriteBatch, bounds, favoriteTarget);

        if (!IsMouseHovering) return;
        if (!AtlasFavoriteButtonRenderer.TryRequestTooltip(bounds, favoriteTarget))
        {
            AtlasPaperTooltip.Request(
                Language.GetTextValue("Mods.Atlas.UI.DeathPoints.RowTooltip"));
        }
    }

    private static string FormatElapsed(TimeSpan elapsed)
    {
        if (elapsed.TotalMinutes < 1)
        {
            return Language.GetTextValue("Mods.Atlas.UI.DeathPoints.JustNow");
        }

        if (elapsed.TotalHours < 1)
        {
            return Language.GetTextValue(
                "Mods.Atlas.UI.DeathPoints.MinutesAgo",
                Math.Max(1, (int)elapsed.TotalMinutes));
        }

        if (elapsed.TotalDays < 1)
        {
            return Language.GetTextValue(
                "Mods.Atlas.UI.DeathPoints.HoursAgo",
                Math.Max(1, (int)elapsed.TotalHours));
        }

        return Language.GetTextValue(
            "Mods.Atlas.UI.DeathPoints.DaysAgo",
            Math.Max(1, (int)elapsed.TotalDays));
    }

    private static void FocusDeathPoint(UIMouseEvent evt, UIElement listeningElement)
    {
        var favoriteTarget = AtlasFavoriteTargetFactory.CreateDeathPoint();
        if (AtlasFavoriteButtonRenderer.TryHandleClick(
                listeningElement.GetDimensions().ToRectangle(),
                favoriteTarget))
        {
            return;
        }

        if (Main.LocalPlayer.showLastDeath)
        {
            AtlasMapFocusController.HandlePointClick(
                Main.LocalPlayer.lastDeathPostion,
                Language.GetTextValue("Mods.Atlas.UI.DeathPoints.LastDeath"));
        }
    }

    private void RequestDelete(UIMouseEvent evt, UIElement listeningElement)
    {
        if (AtlasFavoriteButtonRenderer.IsMouseOver(GetDimensions().ToRectangle()))
        {
            return;
        }

        if (!Main.LocalPlayer.showLastDeath)
        {
            return;
        }

        AtlasUISounds.PlayButtonClick();
        _requestDelete();
    }
}
