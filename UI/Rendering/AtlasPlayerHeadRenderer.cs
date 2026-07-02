using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;

namespace Atlas.UI.Rendering;

internal static class AtlasPlayerHeadRenderer
{
    private static readonly Rectangle HeadSource = new(0, 0, 40, 56);
    private static readonly Vector2 HeadOrigin = new(20f, 18f);

    public static bool TryDraw(SpriteBatch spriteBatch, Vector2 center, float scale, float opacity = 1f)
    {
        var player = Main.LocalPlayer;
        if (player is null || !player.active)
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

            DrawLayer(spriteBatch, TextureAssets.Players[0, 0], center, player.skinColor * opacity, scale);
            DrawLayer(spriteBatch, TextureAssets.Players[0, 2], center, player.eyeColor * opacity, scale);
            DrawLayer(spriteBatch, TextureAssets.Players[0, 1], center, Color.White * opacity, scale);

            if (player.hair >= 0 && player.hair < TextureAssets.PlayerHair.Length)
            {
                DrawLayer(spriteBatch, TextureAssets.PlayerHair[player.hair], center, player.hairColor * opacity, scale);
            }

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

    private static void DrawLayer(
        SpriteBatch spriteBatch,
        Asset<Texture2D> asset,
        Vector2 center,
        Color color,
        float scale)
    {
        var texture = asset.Value;
        if (texture is null || texture.IsDisposed)
        {
            return;
        }

        spriteBatch.Draw(
            texture,
            center,
            HeadSource,
            color,
            0f,
            HeadOrigin,
            scale,
            SpriteEffects.None,
            0f);
    }
}
