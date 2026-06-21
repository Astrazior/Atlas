using System;
using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace Atlas.UI.Tooltips;

public static class AtlasNpcTooltip
{
    private const string BestiaryHpTexturePath = "Atlas/Assets/UI/NpcInfo/Bestiary_HP";
    private const string BestiaryAttackTexturePath = "Atlas/Assets/UI/NpcInfo/Bestiary_Attack";
    private const string BestiaryDefenseTexturePath = "Atlas/Assets/UI/NpcInfo/Bestiary_Defense";
    private const string TableAndChairTexturePath = "Atlas/Assets/UI/NpcInfo/Table_and_Chair";
    private const int Width = 326;
    private const int Height = 184;
    private static int? _pendingNpcId;

    public static void Clear()
    {
        _pendingNpcId = null;
    }

    public static void Request(int npcId)
    {
        _pendingNpcId = npcId;
    }

    public static void DrawPending(SpriteBatch spriteBatch)
    {
        if (_pendingNpcId is not { } npcId
            || npcId < 0
            || npcId >= Main.maxNPCs
            || Main.npc[npcId] is not { active: true, isLikeATownNPC: true } npc)
        {
            return;
        }

        var info = AtlasNpcInfoResolver.Resolve(npc);
        var bounds = CalculateBounds();

        AtlasPanelRenderer.DrawParchmentTooltip(spriteBatch, bounds);
        DrawPortrait(spriteBatch, npc, new Rectangle(bounds.X + 15, bounds.Y + 16, 52, 52));

        DrawInkText(
            spriteBatch,
            info.Name,
            new Vector2(bounds.X + 79f, bounds.Y + 17f),
            AtlasTheme.InkTitle,
            0.85f);

        DrawHeaderStats(spriteBatch, new Vector2(bounds.X + 79f, bounds.Y + 45f), info);

        var left = bounds.X + 15;
        var top = bounds.Y + 70;
        var rowWidth = bounds.Width - 30;

        DrawInfoRow(
            spriteBatch,
            new Rectangle(left, top, rowWidth, 22),
            ItemID.Compass,
            Language.GetTextValue(
                "Mods.Atlas.UI.Tooltips.Coordinates",
                $"{info.Coordinates.X}, {info.Coordinates.Y}"));
        DrawInfoRow(
            spriteBatch,
            new Rectangle(left, top + 24, rowWidth, 22),
            ItemID.WorldGlobe,
            Language.GetTextValue("Mods.Atlas.UI.Tooltips.Biome", info.BiomeName));
        DrawInfoRow(
            spriteBatch,
            new Rectangle(left, top + 48, rowWidth, 22),
            ItemID.GPS,
            Language.GetTextValue(
                "Mods.Atlas.UI.Tooltips.Distance",
                $"{MathF.Round(info.DistanceTiles):0}"));
        DrawTextureInfoRow(
            spriteBatch,
            new Rectangle(left, top + 72, rowWidth, 22),
            ModContent.Request<Texture2D>(TableAndChairTexturePath).Value,
            info.StatusName);
    }

    private static Rectangle CalculateBounds()
    {
        var x = Main.mouseX + 22;
        var y = Main.mouseY + 18;

        if (x + Width > Main.screenWidth - 12)
        {
            x = Main.mouseX - Width - 22;
        }

        if (y + Height > Main.screenHeight - 12)
        {
            y = Main.screenHeight - Height - 12;
        }

        return new Rectangle(Math.Max(12, x), Math.Max(12, y), Width, Height);
    }

    private static void DrawInfoRow(
        SpriteBatch spriteBatch,
        Rectangle bounds,
        int iconItemId,
        string text)
    {
        Main.instance.LoadItem(iconItemId);
        var texture = TextureAssets.Item[iconItemId].Value;
        var scale = MathF.Min(18f / texture.Width, 18f / texture.Height);

        spriteBatch.Draw(
            texture,
            new Vector2(bounds.X + 11f, bounds.Center.Y),
            null,
            Color.White,
            0f,
            texture.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);

        DrawInkText(
            spriteBatch,
            text,
            new Vector2(bounds.X + 27f, bounds.Y + 3f),
            AtlasTheme.InkText,
            0.62f);
    }

    private static void DrawTextureInfoRow(
        SpriteBatch spriteBatch,
        Rectangle bounds,
        Texture2D texture,
        string text)
    {
        DrawIconAt(
            spriteBatch,
            texture,
            new Vector2(bounds.X + 11f, bounds.Center.Y - 3f));
        DrawInkText(
            spriteBatch,
            text,
            new Vector2(bounds.X + 27f, bounds.Y + 3f),
            AtlasTheme.InkText,
            0.62f);
    }

    private static void DrawHeaderStats(
        SpriteBatch spriteBatch,
        Vector2 position,
        AtlasNpcInfo info)
    {
        var hpTexture = ModContent.Request<Texture2D>(BestiaryHpTexturePath).Value;
        var attackTexture = ModContent.Request<Texture2D>(BestiaryAttackTexturePath).Value;
        var defenseTexture = ModContent.Request<Texture2D>(BestiaryDefenseTexturePath).Value;

        DrawIconAt(spriteBatch, hpTexture, position + new Vector2(9f, 8f));
        DrawInkText(
            spriteBatch,
            $"{info.Life}/{info.LifeMax}",
            position + new Vector2(22f, 0f),
            AtlasTheme.InkText,
            0.62f);

        var defenseX = position.X + 104f;
        DrawIconAt(
            spriteBatch,
            defenseTexture,
            new Vector2(defenseX, position.Y + 8f));
        DrawInkText(
            spriteBatch,
            info.Defense.ToString(),
            new Vector2(defenseX + 15f, position.Y),
            AtlasTheme.InkText,
            0.62f);

        var attackX = position.X + 164f;
        DrawIconAt(spriteBatch, attackTexture, new Vector2(attackX, position.Y + 8f));
        DrawInkText(
            spriteBatch,
            $"+{info.AttackBonusPercent}%",
            new Vector2(attackX + 15f, position.Y),
            AtlasTheme.InkText,
            0.62f);
    }

    private static void DrawRowIcon(
        SpriteBatch spriteBatch,
        Rectangle bounds,
        Texture2D texture)
    {
        DrawIconAt(spriteBatch, texture, new Vector2(bounds.X + 11f, bounds.Center.Y));
    }

    private static void DrawIconAt(
        SpriteBatch spriteBatch,
        Texture2D texture,
        Vector2 position)
    {
        var scale = MathF.Min(18f / texture.Width, 18f / texture.Height);
        spriteBatch.Draw(
            texture,
            position,
            null,
            Color.White,
            0f,
            texture.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawInkText(
        SpriteBatch spriteBatch,
        string text,
        Vector2 position,
        Color color,
        float scale)
    {
        ChatManager.DrawColorCodedString(
            spriteBatch,
            FontAssets.MouseText.Value,
            text,
            position,
            color,
            0f,
            Vector2.Zero,
            new Vector2(scale),
            -1f,
            true);
    }

    private static void DrawPortrait(SpriteBatch spriteBatch, NPC npc, Rectangle bounds)
    {
        var headIndex = TownNPCProfiles.GetHeadIndexSafe(npc);
        if (headIndex >= 0 && headIndex < TextureAssets.NpcHead.Length)
        {
            var texture = TextureAssets.NpcHead[headIndex].Value;
            DrawTexture(spriteBatch, texture, null, bounds, 38f);
            return;
        }

        Main.instance.LoadNPC(npc.type);
        var npcTexture = TextureAssets.Npc[npc.type].Value;
        var frame = npc.frame is { Width: > 0, Height: > 0 }
            ? npc.frame
            : npcTexture.Frame(1, Math.Max(1, Main.npcFrameCount[npc.type]));
        DrawTexture(spriteBatch, npcTexture, frame, bounds, 44f);
    }

    private static void DrawTexture(
        SpriteBatch spriteBatch,
        Texture2D texture,
        Rectangle? source,
        Rectangle bounds,
        float targetSize)
    {
        var frame = source ?? texture.Bounds;
        var scale = MathF.Min(targetSize / frame.Width, targetSize / frame.Height);
        spriteBatch.Draw(
            texture,
            bounds.Center.ToVector2(),
            source,
            Color.White,
            0f,
            frame.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }
}
