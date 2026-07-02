using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;

namespace Atlas.UI.Rendering;

internal static class AtlasPlayerHeadRenderer
{
    private readonly struct DrawRequest(Player player, Vector2 center, float scale, float opacity)
    {
        public readonly Player Player = player;
        public readonly Vector2 Center = center;
        public readonly float Scale = scale;
        public readonly float Opacity = opacity;
    }

    private static readonly List<DrawRequest> Requests = [];

    public static void Queue(Vector2 center, float scale, float opacity = 1f)
    {
        Queue(Main.LocalPlayer, center, scale, opacity);
    }

    public static void Queue(int playerSlot, Vector2 center, float scale, float opacity = 1f)
    {
        if (playerSlot is < 0 or >= Main.maxPlayers)
            return;

        Queue(Main.player[playerSlot], center, scale, opacity);
    }

    public static void Queue(Player player, Vector2 center, float scale, float opacity = 1f)
    {
        if (!player.active)
            return;

        opacity = MathHelper.Clamp(opacity, 0f, 1f);

        if (opacity <= 0f)
            return;

        Requests.Add(new DrawRequest(player, center, scale, opacity));
    }

    public static void Flush()
    {
        if (Requests.Count == 0)
            return;

        try
        {
            Main.spriteBatch.End();

            Main.spriteBatch.Begin(
                SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                null,
                Main.UIScaleMatrix
            );

            foreach (var request in Requests)
            {
                DrawCleanHead(
                    request.Player,
                    request.Center,
                    request.Scale,
                    request.Opacity
                );
            }
        }
        finally
        {
            Requests.Clear();

            Main.spriteBatch.End();

            Main.spriteBatch.Begin(
                SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                SamplerState.PointClamp,
                DepthStencilState.None,
                RasterizerState.CullNone,
                null,
                Main.UIScaleMatrix
            );
        }
    }

    private static void DrawCleanHead(Player player, Vector2 center, float scale, float opacity)
    {
        var oldDisplayDollOrInanimate = player.isDisplayDollOrInanimate;

        try
        {
            player.isDisplayDollOrInanimate = true;

            using (new Main.CurrentPlayerOverride(player))
            {
                Main.PlayerRenderer.DrawPlayerHead(
                    Main.Camera,
                    player,
                    center,
                    opacity,
                    scale,
                    Color.Transparent
                );
            }
        }
        finally
        {
            player.isDisplayDollOrInanimate = oldDisplayDollOrInanimate;
        }
    }
}