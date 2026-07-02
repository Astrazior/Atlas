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
            if (AtlasNavigationTargetSystem.Toggle(worldPosition, displayName))
            {
                CloseFullscreenMap();
            }

            AtlasUISounds.PlayToMarker();
            return;
        }

        Focus(worldPosition);
    }

    public static void HandleNpcClick(int npcId)
    {
        if (!TryResolveNpc(npcId, out var npc))
        {
            return;
        }

        if (IsShiftHeld())
        {
            if (AtlasNavigationTargetSystem.ToggleNpc(npcId))
            {
                CloseFullscreenMap();
            }

            AtlasUISounds.PlayToMarker();
            return;
        }

        Focus(npc.Center);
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

    private static bool TryResolveNpc(int npcId, out NPC npc)
    {
        if (npcId >= 0 && npcId < Main.maxNPCs)
        {
            npc = Main.npc[npcId];
            return npc is { active: true, isLikeATownNPC: true };
        }

        npc = null!;
        return false;
    }

    public static void CloseFullscreenMap()
    {
        if (!Main.mapFullscreen)
        {
            return;
        }

        Main.mapFullscreen = false;
    }
}
