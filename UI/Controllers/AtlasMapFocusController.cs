using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace Atlas.UI.Controllers;

public static class AtlasMapFocusController
{
    public static void Focus(Vector2 worldPosition)
    {
        if (!Main.mapFullscreen)
        {
            return;
        }

        Main.mapFullscreenPos = worldPosition / 16f;
        AtlasMapFocusMarkerController.Start(worldPosition);
        SoundEngine.PlaySound(SoundID.MenuOpen);
    }
}
