using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Atlas.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI.Controllers;

public sealed class AtlasCustomPointMapLayer : ModMapLayer
{
    private const float MaxIconSize = 28f;
    private const float HoverIconScale = 1.22f;
    private static readonly SpriteFrame Frame = new(1, 1, 0, 0);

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
            var texture = ModContent.Request<Texture2D>(
                AtlasCustomMarkerIconCatalog.GetTexturePath(point.IconKey)).Value;
            var scale = MathHelper.Min(MaxIconSize / texture.Width, MaxIconSize / texture.Height);
            var result = context.Draw(
                texture,
                point.WorldPosition / 16f,
                Color.White,
                Frame,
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
                Frame,
                scale * HoverIconScale,
                scale * HoverIconScale,
                Alignment.Center);
        }
    }
}
