using Atlas.UI.Controls;
using Atlas.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;

namespace Atlas.UI.Controllers;

public static class AtlasMapFocusController
{
    public static void HandlePointClick(Vector2 worldPosition, string displayName)
    {
        if (IsShiftHeld())
        {
            AtlasNavigationTargetSystem.Toggle(worldPosition, displayName);
            AtlasUISounds.PlayToMarker();
            return;
        }

        Focus(worldPosition);
    }

    private static void Focus(Vector2 worldPosition)
    {
        if (!Main.mapFullscreen)
        {
            return;
        }

        Main.mapFullscreenPos = worldPosition / 16f;
        AtlasMapFocusMarkerController.Start(worldPosition);
        AtlasUISounds.PlayToMarker();
    }

    private static bool IsShiftHeld()
    {
        return Main.keyState.IsKeyDown(Keys.LeftShift)
            || Main.keyState.IsKeyDown(Keys.RightShift);
    }
}
