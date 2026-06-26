using Atlas.Data.Resolvers;
using Atlas.UI.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Atlas.UI.Controllers;

public static class AtlasCustomPointMapRenderer
{
    private const float MaxOffscreenPadding = 48f;

    public static void Draw(SpriteBatch spriteBatch)
    {
        if (!Main.mapFullscreen)
        {
            return;
        }

        foreach (var point in AtlasCustomPointResolver.ResolveActive())
        {
            var center = AtlasFullscreenMapCoordinateConverter.WorldToScreen(point.WorldPosition);
            if (IsFarOutsideScreen(center))
            {
                continue;
            }

            AtlasCustomMarkerIconRenderer.Draw(spriteBatch, point.IconKey, center, 28f);
        }
    }

    private static bool IsFarOutsideScreen(Vector2 position)
    {
        return position.X < -MaxOffscreenPadding
            || position.Y < -MaxOffscreenPadding
            || position.X > Main.screenWidth + MaxOffscreenPadding
            || position.Y > Main.screenHeight + MaxOffscreenPadding;
    }

}
