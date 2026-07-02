#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

using System;
using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Atlas.UI.Controllers;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasPlayerPointRow : UIElement
{
    private AtlasPlayerPointInfo _info;

    public AtlasPlayerPointRow(AtlasPlayerPointInfo info)
    {
        _info = info;
        Width.Set(0f, 1f);
        Height.Set(58f, 0f);
        OnLeftClick += FocusPoint;
    }

    public void SetInfo(AtlasPlayerPointInfo info)
    {
        _info = info;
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
        var bounds = GetDimensions().ToRectangle();
        AtlasPanelRenderer.DrawBronzeInset(spriteBatch, bounds, IsMouseHovering);

        DrawIcon(spriteBatch, bounds);

        Utils.DrawBorderString(
            spriteBatch,
            _info.DisplayName,
            new Vector2(bounds.X + 53f, bounds.Y + 9f),
            AtlasTheme.RowTitleText,
            0.75f);

        Utils.DrawBorderString(
            spriteBatch,
            _info.Details,
            new Vector2(bounds.X + 53f, bounds.Y + 31f),
            AtlasTheme.RowSecondaryText,
            0.58f);

        if (!_info.FavoriteAllowed)
        {
            return;
        }

        var favoriteTarget = AtlasFavoriteTargetFactory.CreatePlayerPoint(_info.Kind);
        AtlasFavoriteButtonRenderer.Draw(spriteBatch, bounds, favoriteTarget);

        if (IsMouseHovering)
        {
            AtlasFavoriteButtonRenderer.TryRequestTooltip(bounds, favoriteTarget);
        }
    }
    
    private static Rectangle GetIconSlot(Rectangle bounds)
    {
        return new Rectangle(
            bounds.X + 12,
            bounds.Y + (bounds.Height - 32) / 2,
            32,
            32);
    }

    private static Vector2 GetIconCenter(Rectangle bounds)
    {
        var slot = GetIconSlot(bounds);
        return slot.Center.ToVector2();
    }

    private void DrawIcon(SpriteBatch spriteBatch, Rectangle bounds)
    {
        var center = GetIconCenter(bounds);

        switch (_info.IconKind)
        {
            case AtlasPlayerPointIconKind.PlayerHead:
                DrawPlayerHeadIcon(spriteBatch, center);
                break;

            case AtlasPlayerPointIconKind.SpawnPoint:
                DrawTextureAssetOrFallback(spriteBatch, TextureAssets.SpawnPoint, center, 30f, 30f);
                break;

            case AtlasPlayerPointIconKind.SpawnBed:
                DrawTextureAssetOrFallback(spriteBatch, TextureAssets.SpawnBed, center, 30f, 30f);
                break;

            case AtlasPlayerPointIconKind.ReturnPortalHome:
            case AtlasPlayerPointIconKind.ReturnPortalOriginal:
            default:
                DrawFallbackItemIcon(spriteBatch, center);
                break;
        }
    }

    private void DrawPlayerHeadIcon(SpriteBatch spriteBatch, Vector2 center)
    {
        if (_info.PlayerSlot >= 0 && _info.PlayerSlot != Main.myPlayer)
        {
            DrawFallbackItemIcon(spriteBatch, center);
            return;
        }

        if (AtlasPlayerHeadRenderer.TryDraw(spriteBatch, center, 1f))
        {
            return;
        }

        DrawFallbackItemIcon(spriteBatch, center);
    }

    private void DrawTextureAssetOrFallback(
        SpriteBatch spriteBatch,
        Asset<Texture2D>? asset,
        Vector2 center,
        float maxWidth,
        float maxHeight)
    {
        if (TryDrawTextureAsset(spriteBatch, asset, center, maxWidth, maxHeight))
        {
            return;
        }

        DrawFallbackItemIcon(spriteBatch, center);
    }

    private static bool TryDrawTextureAsset(
        SpriteBatch spriteBatch,
        Asset<Texture2D>? asset,
        Vector2 center,
        float maxWidth,
        float maxHeight)
    {
        if (asset is null)
        {
            return false;
        }

        try
        {
            var texture = asset.Value;
            if (texture is null || texture.IsDisposed)
            {
                return false;
            }

            DrawTextureCentered(spriteBatch, texture, center, maxWidth, maxHeight);
            return true;
        }
        catch (Exception exception)
        {
            ModContent.GetInstance<Atlas>().Logger.Debug(
                "Failed to draw Atlas player point texture asset.",
                exception);
            return false;
        }
    }


    private void DrawFallbackItemIcon(SpriteBatch spriteBatch, Vector2 center)
    {
        Main.instance.LoadItem(_info.FallbackItemId);
        DrawTextureCentered(spriteBatch, TextureAssets.Item[_info.FallbackItemId].Value, center, 32f, 32f);
    }

    private static void DrawTextureCentered(
        SpriteBatch spriteBatch,
        Texture2D texture,
        Vector2 center,
        float maxWidth,
        float maxHeight)
    {
        var scale = MathF.Min(maxWidth / texture.Width, maxHeight / texture.Height);
        spriteBatch.Draw(
            texture,
            center,
            null,
            Color.White,
            0f,
            texture.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private void FocusPoint(UIMouseEvent evt, UIElement listeningElement)
    {
        if (_info.FavoriteAllowed)
        {
            var favoriteTarget = AtlasFavoriteTargetFactory.CreatePlayerPoint(_info.Kind);
            if (AtlasFavoriteButtonRenderer.TryHandleClick(
                GetDimensions().ToRectangle(),
                favoriteTarget))
            {
                return;
            }
        }

        AtlasMapFocusController.HandlePointClick(_info.WorldPosition, _info.DisplayName);
    }
}
#pragma warning restore CS8632
