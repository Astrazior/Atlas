using System;
using System.Collections.Generic;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.Systems;

public sealed class AtlasNavigationTargetSystem : ModSystem
{
    private const string ArrowTexturePath = "Atlas/Assets/UI/Frames/arrow";
    private const float TileSize = 16f;
    private const float AutoClearDistanceTiles = 8f;
    private const float SameTargetDistancePixels = 8f;
    private const float EdgePadding = 74f;
    private const float VisibleTargetPadding = 42f;
    private const float MaxArrowSize = 48f;
    private const float IntroPlayerOffsetY = 78f;
    private const float PulseScaleAmount = 1f;
    private const double PulseDurationTicks = 56d;
    private const double TravelDurationTicks = 42d;
    private const double TravelEndTicks = PulseDurationTicks + TravelDurationTicks;
    private const double NameRevealDelayTicks = TravelEndTicks;
    private const double DistanceRevealDelayTicks = NameRevealDelayTicks + 18d;
    private const double TextFadeDurationTicks = 12d;

    private static ulong _startedUpdateCount;

    public static bool Active { get; private set; }
    public static Vector2 WorldPosition { get; private set; }

    public static string DisplayName { get; private set; } = string.Empty;

    public static bool Toggle(Vector2 worldPosition, string displayName)
    {
        if (Active
            && string.Equals(DisplayName, displayName, StringComparison.Ordinal)
            && Vector2.DistanceSquared(WorldPosition, worldPosition)
            <= SameTargetDistancePixels * SameTargetDistancePixels)
        {
            Clear();
            return false;
        }

        WorldPosition = worldPosition;
        DisplayName = displayName;
        _startedUpdateCount = Main.GameUpdateCount;
        Active = true;
        return true;
    }

    public static void Clear()
    {
        Active = false;
        DisplayName = string.Empty;
        WorldPosition = Vector2.Zero;
        _startedUpdateCount = 0;
    }

    public static int GetDistanceTiles(Vector2 worldPosition)
    {
        return Math.Max(0, (int)MathF.Round(Vector2.Distance(worldPosition, WorldPosition) / TileSize));
    }

    public override void PostUpdateEverything()
    {
        if (!Active || Main.gameMenu)
        {
            return;
        }

        var player = Main.LocalPlayer;
        if (!player.active
            || Vector2.DistanceSquared(player.Center, WorldPosition)
            <= MathF.Pow(AutoClearDistanceTiles * TileSize, 2f))
        {
            Clear();
        }
    }

    public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
    {
        var mouseTextIndex = layers.FindIndex(static layer => layer.Name.Equals(
            "Vanilla: Mouse Text",
            StringComparison.Ordinal));
        if (mouseTextIndex < 0)
        {
            return;
        }

        layers.Insert(mouseTextIndex, new LegacyGameInterfaceLayer(
            "Atlas: Navigation Arrow",
            DrawNavigationArrow,
            InterfaceScaleType.UI));
    }

    public override void OnWorldUnload()
    {
        Clear();
    }

    public override void Unload()
    {
        Clear();
    }

    private static bool DrawNavigationArrow()
    {
        if (!Active || Main.gameMenu || Main.mapFullscreen)
        {
            return true;
        }

        var player = Main.LocalPlayer;
        if (!player.active)
        {
            return true;
        }

        var direction = WorldPosition - player.Center;
        if (direction.LengthSquared() <= 0.01f)
        {
            return true;
        }

        direction.Normalize();

        var targetScreenPosition = WorldPosition - Main.screenPosition;
        var visibleTarget = IsOnScreen(targetScreenPosition);
        var arrowPosition = visibleTarget
            ? targetScreenPosition - direction * VisibleTargetPadding
            : GetScreenEdgePosition(direction);

        var routeAgeTicks = GetRouteAgeTicks();
        arrowPosition = GetAnimatedArrowPosition(player, arrowPosition, routeAgeTicks);
        DrawArrow(Main.spriteBatch, arrowPosition, direction, routeAgeTicks);
        DrawTargetLabel(Main.spriteBatch, arrowPosition, player.Center, routeAgeTicks);
        return true;
    }

    private static bool IsOnScreen(Vector2 screenPosition)
    {
        return screenPosition is { X: >= EdgePadding, Y: >= EdgePadding }
               && screenPosition.X <= Main.screenWidth - EdgePadding
               && screenPosition.Y <= Main.screenHeight - EdgePadding;
    }

    private static Vector2 GetScreenEdgePosition(Vector2 direction)
    {
        var center = new Vector2(Main.screenWidth * 0.5f, Main.screenHeight * 0.5f);
        var halfWidth = Math.Max(1f, Main.screenWidth * 0.5f - EdgePadding);
        var halfHeight = Math.Max(1f, Main.screenHeight * 0.5f - EdgePadding);
        var scaleX = direction.X == 0f ? float.MaxValue : halfWidth / MathF.Abs(direction.X);
        var scaleY = direction.Y == 0f ? float.MaxValue : halfHeight / MathF.Abs(direction.Y);
        return center + direction * Math.Min(scaleX, scaleY);
    }

    private static Vector2 GetAnimatedArrowPosition(Player player, Vector2 finalPosition, double routeAgeTicks)
    {
        if (routeAgeTicks >= TravelEndTicks)
        {
            return finalPosition;
        }

        var startPosition = GetPlayerIntroArrowPosition(player);
        if (routeAgeTicks <= PulseDurationTicks)
        {
            return startPosition;
        }

        var progress = (float)((routeAgeTicks - PulseDurationTicks) / TravelDurationTicks);
        progress = MathHelper.SmoothStep(0f, 1f, MathHelper.Clamp(progress, 0f, 1f));
        return Vector2.Lerp(startPosition, finalPosition, progress);
    }

    private static Vector2 GetPlayerIntroArrowPosition(Player player)
    {
        var position = player.Center - Main.screenPosition - new Vector2(0f, IntroPlayerOffsetY);
        return new Vector2(
            MathHelper.Clamp(position.X, EdgePadding, Main.screenWidth - EdgePadding),
            MathHelper.Clamp(position.Y, EdgePadding, Main.screenHeight - EdgePadding));
    }

    private static void DrawArrow(SpriteBatch spriteBatch, Vector2 position, Vector2 direction, double routeAgeTicks)
    {
        var texture = ModContent.Request<Texture2D>(ArrowTexturePath).Value;
        var scale = MathF.Min(MaxArrowSize / texture.Width, MaxArrowSize / texture.Height)
            * GetArrowPulseScale(routeAgeTicks);
        var glowAlpha = GetIntroGlowAlpha(routeAgeTicks);
        if (glowAlpha > 0f)
        {
            spriteBatch.Draw(
                texture,
                position,
                null,
                Color.Gold * glowAlpha,
                direction.ToRotation(),
                texture.Size() * 0.5f,
                scale * 1.28f,
                SpriteEffects.None,
                0f);
        }

        spriteBatch.Draw(
            texture,
            position,
            null,
            Color.White,
            direction.ToRotation(),
            texture.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawTargetLabel(
        SpriteBatch spriteBatch,
        Vector2 arrowPosition,
        Vector2 playerCenter,
        double routeAgeTicks)
    {
        var targetAlpha = GetRevealAlpha(routeAgeTicks, NameRevealDelayTicks);
        var distanceAlpha = GetRevealAlpha(routeAgeTicks, DistanceRevealDelayTicks);
        if (targetAlpha <= 0f && distanceAlpha <= 0f)
        {
            return;
        }

        var distanceTiles = GetDistanceTiles(playerCenter);
        var distanceText = Language.GetTextValue("Mods.Atlas.UI.NavigationArrow.Distance", distanceTiles);
        var font = FontAssets.MouseText.Value;
        const float scale = 0.7f;
        const float maxWidth = 240f;

        var targetText = TrimToWidth(font, DisplayName, scale, maxWidth);
        var targetSize = font.MeasureString(targetText) * scale;
        var distanceSize = font.MeasureString(distanceText) * scale;
        var textWidth = MathF.Max(targetSize.X, distanceSize.X);
        var textHeight = targetSize.Y + distanceSize.Y + 2f;
        var position = new Vector2(
            arrowPosition.X - textWidth * 0.5f,
            arrowPosition.Y + MaxArrowSize * 0.45f);

        if (position.Y + textHeight > Main.screenHeight - 12f)
        {
            position.Y = arrowPosition.Y - MaxArrowSize * 0.85f - textHeight;
        }

        position.X = MathHelper.Clamp(position.X, 12f, Main.screenWidth - textWidth - 12f);

        if (targetAlpha > 0f)
        {
            Utils.DrawBorderString(
                spriteBatch,
                targetText,
                position,
                AtlasTheme.RowTitleText * targetAlpha,
                scale);
        }

        if (distanceAlpha <= 0f)
        {
            return;
        }

        Utils.DrawBorderString(
            spriteBatch,
            distanceText,
            new Vector2(position.X + (textWidth - distanceSize.X) * 0.5f, position.Y + targetSize.Y + 2f),
            AtlasTheme.RowSecondaryText * distanceAlpha,
            scale);
    }

    private static double GetRouteAgeTicks()
    {
        if (Main.GameUpdateCount < _startedUpdateCount)
        {
            return 0d;
        }

        return Main.GameUpdateCount - _startedUpdateCount;
    }

    private static float GetArrowPulseScale(double routeAgeTicks)
    {
        if (routeAgeTicks >= PulseDurationTicks)
        {
            return 1f;
        }

        var progress = (float)(routeAgeTicks / PulseDurationTicks);
        return 1f + MathF.Sin(progress * MathHelper.Pi) * PulseScaleAmount;
    }

    private static float GetIntroGlowAlpha(double routeAgeTicks)
    {
        if (routeAgeTicks >= TravelEndTicks)
        {
            return 0f;
        }

        var progress = (float)(routeAgeTicks / TravelEndTicks);
        return (1f - MathHelper.Clamp(progress, 0f, 1f)) * 0.45f;
    }

    private static float GetRevealAlpha(double routeAgeTicks, double delayTicks)
    {
        return routeAgeTicks <= delayTicks
            ? 0f
            : MathHelper.Clamp((float)((routeAgeTicks - delayTicks) / TextFadeDurationTicks), 0f, 1f);
    }

    private static string TrimToWidth(DynamicSpriteFont font, string text, float scale, float maxWidth)
    {
        if (font.MeasureString(text).X * scale <= maxWidth)
        {
            return text;
        }

        while (text.Length > 0 && font.MeasureString(text + "...").X * scale > maxWidth)
        {
            text = text[..^1];
        }

        return text + "...";
    }
}
