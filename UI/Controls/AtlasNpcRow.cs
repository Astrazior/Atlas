using System;
using Atlas.Data.Resolvers;
using Atlas.UI.Controllers;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasNpcRow : UIElement
{
    private readonly int _npcId;
    public AtlasNpcRow(int npcId)
    {
        _npcId = npcId;
        Width.Set(0f, 1f);
        Height.Set(58f, 0f);
        OnLeftClick += FocusNpc;
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (IsMouseHovering)
        {
            Main.LocalPlayer.mouseInterface = true;
        }
    }

    public override void MouseOver(UIMouseEvent evt)
    {
        base.MouseOver(evt);
        AtlasUISounds.PlayHover();
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        if (!TryGetNpc(out var npc))
        {
            return;
        }

        var bounds = GetDimensions().ToRectangle();
        AtlasPanelRenderer.DrawBronzeInset(spriteBatch, bounds, IsMouseHovering);

        var headIndex = TownNPCProfiles.GetHeadIndexSafe(npc);
        if (headIndex >= 0 && headIndex < TextureAssets.NpcHead.Length)
        {
            DrawHeadIcon(spriteBatch, bounds, headIndex);
        }
        else
        {
            DrawNpcFallbackIcon(spriteBatch, bounds, npc);
        }

        Utils.DrawBorderString(
            spriteBatch,
            npc.FullName,
            new Vector2(bounds.X + 51f, bounds.Y + 14f),
            AtlasTheme.RowTitleText,
            0.78f);

        var favoriteTarget = AtlasFavoriteTargetFactory.CreateTownNpc(npc.type);
        AtlasFavoriteButtonRenderer.Draw(spriteBatch, bounds, favoriteTarget);

        if (IsMouseHovering)
        {
            if (!AtlasFavoriteButtonRenderer.TryRequestTooltip(bounds, favoriteTarget))
            {
                AtlasNpcTooltip.Request(_npcId);
            }
        }
    }

    private void FocusNpc(UIMouseEvent evt, UIElement listeningElement)
    {
        if (!TryGetNpc(out var npc))
        {
            return;
        }

        var favoriteTarget = AtlasFavoriteTargetFactory.CreateTownNpc(npc.type);
        if (AtlasFavoriteButtonRenderer.TryHandleClick(
                GetDimensions().ToRectangle(),
                favoriteTarget))
        {
            return;
        }

        AtlasMapFocusController.Focus(npc.Center);
    }

    private static void DrawHeadIcon(SpriteBatch spriteBatch, Rectangle bounds, int headIndex)
    {
        var head = TextureAssets.NpcHead[headIndex].Value;
        var scale = MathF.Min(32f / head.Width, 32f / head.Height);
        spriteBatch.Draw(
            head,
            new Vector2(bounds.X + 27f, bounds.Center.Y),
            null,
            Color.White,
            0f,
            head.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawNpcFallbackIcon(SpriteBatch spriteBatch, Rectangle bounds, NPC npc)
    {
        Main.instance.LoadNPC(npc.type);

        var texture = TextureAssets.Npc[npc.type].Value;
        var frame = npc.frame;
        if (frame.Width <= 0 || frame.Height <= 0)
        {
            frame = texture.Frame(1, Math.Max(1, Main.npcFrameCount[npc.type]));
        }

        var scale = MathF.Min(32f / frame.Width, 36f / frame.Height);
        spriteBatch.Draw(
            texture,
            new Vector2(bounds.X + 27f, bounds.Center.Y),
            frame,
            Color.White,
            0f,
            frame.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private bool TryGetNpc(out NPC npc)
    {
        if (_npcId >= 0 && _npcId < Main.maxNPCs)
        {
            npc = Main.npc[_npcId];
            return npc is { active: true, isLikeATownNPC: true };
        }

        npc = null!;
        return false;
    }
}
