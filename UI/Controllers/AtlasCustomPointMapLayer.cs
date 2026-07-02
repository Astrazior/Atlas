#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

using System;
using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Atlas.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI.Controllers;

public sealed class AtlasCustomPointMapLayer : ModMapLayer
{
    private const float MaxIconSize = 28f;
    private const float HoverIconScale = 1.22f;
    private const int BestiaryFilterIconColumns = 16;
    private const int BestiaryFilterIconRows = 5;
    private static readonly SpriteFrame FullTextureFrame = new(1, 1, 0, 0);

    private static bool _inputBlocked;

    public static AtlasCustomPointInfo? HoveredPoint { get; private set; }

    public static void SetInputBlocked(bool inputBlocked)
    {
        _inputBlocked = inputBlocked;
        if (_inputBlocked)
        {
            HoveredPoint = null;
        }
    }

    public static void ClearHoveredPoint()
    {
        HoveredPoint = null;
    }

    public override void Draw(ref MapOverlayDrawContext context, ref string text)
    {
        HoveredPoint = null;
        if (AtlasCleanMapSystem.IsActive || !Main.mapFullscreen)
        {
            return;
        }

        foreach (var point in AtlasCustomPointResolver.ResolveActive())
        {
            var icon = AtlasCustomMarkerIconCatalog.GetIcon(point.IconKey);
            var texture = GetTexture(icon);
            var frame = GetFrame(icon);
            var frameSize = GetFrameSize(texture, icon);
            var scale = MathHelper.Min(MaxIconSize / frameSize.X, MaxIconSize / frameSize.Y);
            var result = context.Draw(
                texture,
                point.WorldPosition / 16f,
                Color.White,
                frame,
                scale,
                scale,
                Alignment.Center);

            if (_inputBlocked || !result.IsMouseOver)
            {
                continue;
            }

            HoveredPoint = point;
            text = point.Name;
            context.Draw(
                texture,
                point.WorldPosition / 16f,
                Color.White,
                frame,
                scale * HoverIconScale,
                scale * HoverIconScale,
                Alignment.Center);
        }
    }

    private static Texture2D GetTexture(AtlasCustomMarkerIconInfo icon)
    {
        if (icon.ItemId <= ItemID.None)
            return icon.TexturePath.StartsWith("Images/", StringComparison.Ordinal)
                ? Main.Assets.Request<Texture2D>(icon.TexturePath).Value
                : ModContent.Request<Texture2D>(icon.TexturePath).Value;
        Main.instance.LoadItem(icon.ItemId);
        return TextureAssets.Item[icon.ItemId].Value;

    }

    private static SpriteFrame GetFrame(AtlasCustomMarkerIconInfo icon)
    {
        if (icon.BestiaryFrame < 0)
        {
            return FullTextureFrame;
        }

        return new SpriteFrame(
            BestiaryFilterIconColumns,
            BestiaryFilterIconRows,
            (byte)(icon.BestiaryFrame % BestiaryFilterIconColumns),
            (byte)(icon.BestiaryFrame / BestiaryFilterIconColumns));
    }

    private static Vector2 GetFrameSize(Texture2D texture, AtlasCustomMarkerIconInfo icon)
    {
        if (icon.BestiaryFrame < 0)
        {
            return texture.Size();
        }

        return new Vector2(
            texture.Width / (float)BestiaryFilterIconColumns,
            texture.Height / (float)BestiaryFilterIconRows);
    }
}
#pragma warning restore CS8632
