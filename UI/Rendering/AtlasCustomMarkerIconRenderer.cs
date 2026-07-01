using System;
using Atlas.Data.Resolvers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace Atlas.UI.Rendering;

public static class AtlasCustomMarkerIconRenderer
{
    private const int BestiaryFilterIconColumns = 16;
    private const int BestiaryFilterIconRows = 5;

    public static void Draw(SpriteBatch spriteBatch, string iconKey, Vector2 center, float maxSize, float opacity = 1f)
    {
        var icon = AtlasCustomMarkerIconCatalog.GetIcon(iconKey);
        if (icon.ItemId > ItemID.None)
        {
            DrawItem(spriteBatch, icon.ItemId, center, maxSize, opacity);
            return;
        }

        var texture = icon.TexturePath.StartsWith("Images/", StringComparison.Ordinal)
            ? Main.Assets.Request<Texture2D>(icon.TexturePath).Value
            : ModContent.Request<Texture2D>(icon.TexturePath).Value;
        var sourceRectangle = icon.BestiaryFrame >= 0
            ? GetBestiaryFilterSourceRectangle(texture, icon.BestiaryFrame)
            : texture.Bounds;
        var scale = MathHelper.Min(maxSize / sourceRectangle.Width, maxSize / sourceRectangle.Height);

        spriteBatch.Draw(
            texture,
            center,
            sourceRectangle,
            Color.White * opacity,
            0f,
            sourceRectangle.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawItem(SpriteBatch spriteBatch, int itemId, Vector2 center, float maxSize, float opacity)
    {
        if (itemId <= ItemID.None || itemId >= TextureAssets.Item.Length)
        {
            return;
        }

        Main.instance.LoadItem(itemId);
        var texture = TextureAssets.Item[itemId].Value;
        var sourceRectangle = Main.itemAnimations[itemId]?.GetFrame(texture) ?? texture.Bounds;
        var scale = MathHelper.Min(maxSize / sourceRectangle.Width, maxSize / sourceRectangle.Height);

        spriteBatch.Draw(
            texture,
            center,
            sourceRectangle,
            Color.White * opacity,
            0f,
            sourceRectangle.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private static Rectangle GetBestiaryFilterSourceRectangle(Texture2D texture, int frame)
    {
        var frameWidth = texture.Width / BestiaryFilterIconColumns;
        var frameHeight = texture.Height / BestiaryFilterIconRows;
        var frameX = frame % BestiaryFilterIconColumns;
        var frameY = frame / BestiaryFilterIconColumns;

        return new Rectangle(frameX * frameWidth, frameY * frameHeight, frameWidth, frameHeight);
    }
}
