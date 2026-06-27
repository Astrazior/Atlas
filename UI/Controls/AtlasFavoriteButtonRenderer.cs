using Atlas.Data.Models;
using Atlas.Systems;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Atlas.UI.Controls;

public static class AtlasFavoriteButtonRenderer
{
    private const string TexturePath = "Atlas/Assets/UI/Buttons/favourites";
    private const int ButtonSize = 34;
    private const int RightInset = 9;

    public static void Draw(SpriteBatch spriteBatch, Rectangle rowBounds, AtlasFavoriteTarget target)
    {
        var buttonBounds = GetBounds(rowBounds);
        var texture = ModContent.Request<Texture2D>(TexturePath).Value;
        var active = AtlasFavoriteSystem.Contains(target);
        var hovering = buttonBounds.Contains(Main.MouseScreen.ToPoint());
        var maxSize = hovering ? 31f : 28f;
        var scale = MathHelper.Min(maxSize / texture.Width, maxSize / texture.Height);
        var color = active
            ? Color.White
            : new Color(170, 150, 120) * 0.74f;

        spriteBatch.Draw(
            texture,
            buttonBounds.Center.ToVector2(),
            null,
            color,
            0f,
            texture.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    public static bool TryHandleClick(Rectangle rowBounds, AtlasFavoriteTarget target)
    {
        if (!IsMouseOver(rowBounds))
        {
            return false;
        }

        AtlasFavoriteSystem.Toggle(target);
        AtlasUISounds.PlayButtonClick();
        return true;
    }

    public static bool TryRequestTooltip(Rectangle rowBounds, AtlasFavoriteTarget target)
    {
        if (!IsMouseOver(rowBounds))
        {
            return false;
        }

        var key = AtlasFavoriteSystem.Contains(target)
            ? "Mods.Atlas.UI.Favorites.Remove"
            : "Mods.Atlas.UI.Favorites.Add";
        AtlasPaperTooltip.Request(Language.GetTextValue(key));
        return true;
    }

    public static bool IsMouseOver(Rectangle rowBounds)
    {
        return GetBounds(rowBounds).Contains(Main.MouseScreen.ToPoint());
    }

    private static Rectangle GetBounds(Rectangle rowBounds)
    {
        return new Rectangle(
            rowBounds.Right - ButtonSize - RightInset,
            rowBounds.Y + (rowBounds.Height - ButtonSize) / 2,
            ButtonSize,
            ButtonSize);
    }
}
