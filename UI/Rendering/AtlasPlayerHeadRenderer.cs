using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace Atlas.UI.Rendering;

internal static class AtlasPlayerHeadRenderer
{
    public static bool TryDraw(Vector2 center, float scale, float opacity = 1f)
    {
        return TryDraw(Main.LocalPlayer, center, scale, opacity);
    }

    public static bool TryDraw(int playerSlot, Vector2 center, float scale, float opacity = 1f)
    {
        return playerSlot is >= 0 and < Main.maxPlayers && TryDraw(Main.player[playerSlot], center, scale, opacity);
    }

    private static bool TryDraw(Player player, Vector2 center, float scale, float opacity)
    {
        if (!player.active)
        {
            return false;
        }

        try
        {
            opacity = MathHelper.Clamp(opacity, 0f, 1f);
            if (opacity <= 0f)
            {
                return false;
            }

            var borderColor = player.team > 0 ? Main.teamColor[player.team] : Color.Black;
            Main.MapPlayerRenderer.DrawPlayerHead(Main.Camera, player, center, opacity, scale, borderColor);

            return true;
        }
        catch (Exception exception)
        {
            ModContent.GetInstance<Atlas>().Logger.Debug(
                "Failed to draw Atlas player head.",
                exception);
            return false;
        }
    }
}
