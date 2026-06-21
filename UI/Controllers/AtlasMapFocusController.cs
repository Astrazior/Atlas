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
        SoundEngine.PlaySound(SoundID.MenuOpen);
    }
}
