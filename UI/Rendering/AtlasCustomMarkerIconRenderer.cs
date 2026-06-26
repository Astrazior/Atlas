using Atlas.Data.Resolvers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace Atlas.UI.Rendering;

public static class AtlasCustomMarkerIconRenderer
{
    public static void Draw(SpriteBatch spriteBatch, string iconKey, Vector2 center, float maxSize, float opacity = 1f)
    {
        var texture = ModContent.Request<Texture2D>(
            AtlasCustomMarkerIconCatalog.GetTexturePath(iconKey)).Value;
        var scale = MathHelper.Min(maxSize / texture.Width, maxSize / texture.Height);

        spriteBatch.Draw(
            texture,
            center,
            null,
            Color.White * opacity,
            0f,
            texture.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }
}
