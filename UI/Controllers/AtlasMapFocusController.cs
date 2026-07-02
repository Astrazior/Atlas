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

    public static void HandlePlayerClick(int playerSlot, Vector2 fallbackWorldPosition, string displayName)
    {
        if (playerSlot < 0)
        {
            HandlePointClick(fallbackWorldPosition, displayName);
            return;
        }

        if (!TryResolvePlayer(playerSlot, out var player))
        {
            return;
        }

        if (IsShiftHeld())
        {
            if (AtlasNavigationTargetSystem.TogglePlayer(playerSlot, displayName))
            {
                CloseFullscreenMap();
            }

            AtlasUISounds.PlayToMarker();
            return;
        }

        Focus(player.Center);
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

    private static bool TryResolvePlayer(int playerSlot, out Player player)
    {
        if (playerSlot is >= 0 and < Main.maxPlayers)
        {
            player = Main.player[playerSlot];
            return player.active;
        }

        player = null!;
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
