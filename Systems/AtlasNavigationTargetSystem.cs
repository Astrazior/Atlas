#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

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
    private enum NavigationTargetKind
    {
        WorldPosition,
        TownNpc,
        Player
    }

    private const string ArrowTexturePath = "Atlas/Assets/UI/Frames/arrow";
    private const float TileSize = 16f;
    private const float AutoClearDistanceTiles = 8f;
    private const float SameTargetDistancePixels = 8f;
    private const float EdgePadding = 74f;
    private const float VisibleTargetPadding = 18f;
    private const float MaxArrowSize = 48f;
    private const float IntroPlayerOffsetY = 78f;
    private const float PulseScaleAmount = 1f;
    private const double PulseDurationTicks = 56d;
    private const double TravelDurationTicks = 42d;
    private const double TravelEndTicks = PulseDurationTicks + TravelDurationTicks;
    private const double NameRevealDelayTicks = TravelEndTicks;
    private const double DistanceRevealDelayTicks = NameRevealDelayTicks + 18d;
    private const double TextFadeDurationTicks = 12d;
    private const double ClearAnimationDurationTicks = 22d;

    private static ulong _startedUpdateCount;
    private static bool _clearAnimationActive;
    private static ulong _clearAnimationStartedUpdateCount;
    private static Vector2 _clearAnimationWorldPosition;
    private static string _clearAnimationDisplayName = string.Empty;
    private static NavigationTargetKind _targetKind;
    private static int _targetNpcId = -1;
    private static int _targetNpcType = -1;
    private static int _targetPlayerSlot = -1;
    private static string _targetPlayerName = string.Empty;
    private static Vector2 _worldPosition;
    private static string _displayName = string.Empty;

    public static bool Active { get; private set; }
    public static Vector2 WorldPosition => TryResolveActiveTarget(out var worldPosition, out _)
        ? worldPosition
        : _worldPosition;

    public static string DisplayName => TryResolveActiveTarget(out _, out var displayName)
        ? displayName
        : _displayName;

    public static bool Toggle(Vector2 worldPosition, string displayName)
    {
        if (Active
            && _targetKind == NavigationTargetKind.WorldPosition
            && string.Equals(_displayName, displayName, StringComparison.Ordinal)
            && Vector2.DistanceSquared(_worldPosition, worldPosition)
            <= SameTargetDistancePixels * SameTargetDistancePixels)
        {
            Clear();
            return false;
        }

        SetActiveTarget(NavigationTargetKind.WorldPosition, worldPosition, displayName);
        return true;
    }

    public static bool ToggleNpc(int npcId)
    {
        if (!TryResolveNpc(npcId, out var npc))
        {
            return false;
        }

        if (Active
            && _targetKind == NavigationTargetKind.TownNpc
            && _targetNpcId == npcId
            && _targetNpcType == npc.type)
        {
            Clear();
            return false;
        }

        SetActiveTarget(NavigationTargetKind.TownNpc, npc.Center, npc.FullName, npcId, npc.type);
        return true;
    }

    public static bool TogglePlayer(int playerSlot, string displayName)
    {
        if (!TryResolvePlayer(playerSlot, out var player))
        {
            return false;
        }

        if (Active
            && _targetKind == NavigationTargetKind.Player
            && _targetPlayerSlot == playerSlot
            && string.Equals(_targetPlayerName, player.name, StringComparison.Ordinal))
        {
            Clear();
            return false;
        }

        SetActiveTarget(
            NavigationTargetKind.Player,
            player.Center,
            displayName,
            targetPlayerSlot: playerSlot,
            targetPlayerName: player.name);
        return true;
    }

    public static void Clear()
    {
        if (Active)
        {
            StartClearAnimation();
        }

        Active = false;
        _displayName = string.Empty;
        _worldPosition = Vector2.Zero;
        _targetKind = NavigationTargetKind.WorldPosition;
        _targetNpcId = -1;
        _targetNpcType = -1;
        _targetPlayerSlot = -1;
        _targetPlayerName = string.Empty;
        _startedUpdateCount = 0;
    }

    public static int GetDistanceTiles(Vector2 worldPosition)
    {
        return GetDistanceTiles(worldPosition, WorldPosition);
    }

    public override void PostUpdateEverything()
    {
        if (Main.gameMenu)
        {
            return;
        }

        if (_clearAnimationActive && GetClearAnimationAgeTicks() >= ClearAnimationDurationTicks)
        {
            StopClearAnimation();
        }

        if (!Active)
        {
            return;
        }

        var player = Main.LocalPlayer;
        if (!TryResolveActiveTarget(out var worldPosition, out _))
        {
            Clear();
            return;
        }

        if (!player.active
            || Vector2.DistanceSquared(player.Center, worldPosition)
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
            DrawNavigationArrow));
    }

    public override void OnWorldUnload()
    {
        Clear();
        StopClearAnimation();
    }

    public override void Unload()
    {
        Clear();
        StopClearAnimation();
    }

    private static bool DrawNavigationArrow()
    {
        if (Main.gameMenu || Main.mapFullscreen)
        {
            return true;
        }

        var player = Main.LocalPlayer;
        if (!player.active)
        {
            return true;
        }

        if (!Active)
        {
            DrawClearAnimation(player);
            return true;
        }

        if (!TryResolveActiveTarget(out var worldPosition, out var displayName))
        {
            Clear();
            return true;
        }

        var direction = worldPosition - player.Center;
        if (direction.LengthSquared() <= 0.01f)
        {
            return true;
        }

        direction.Normalize();

        var targetScreenPosition = worldPosition - Main.screenPosition;
        var visibleTarget = IsOnScreen(targetScreenPosition);
        var arrowPosition = visibleTarget
            ? targetScreenPosition - direction * VisibleTargetPadding
            : GetScreenEdgePosition(direction);

        var routeAgeTicks = GetRouteAgeTicks();
        arrowPosition = GetAnimatedArrowPosition(player, arrowPosition, routeAgeTicks);
        DrawArrow(Main.spriteBatch, arrowPosition, direction, routeAgeTicks);
        DrawTargetLabel(Main.spriteBatch, arrowPosition, player.Center, routeAgeTicks, displayName, worldPosition);
        return true;
    }

    private static void DrawClearAnimation(Player player)
    {
        if (!_clearAnimationActive)
        {
            return;
        }

        var direction = _clearAnimationWorldPosition - player.Center;
        if (direction.LengthSquared() <= 0.01f)
        {
            direction = -Vector2.UnitY;
        }
        else
        {
            direction.Normalize();
        }

        var targetScreenPosition = _clearAnimationWorldPosition - Main.screenPosition;
        var visibleTarget = IsOnScreen(targetScreenPosition);
        var arrowPosition = visibleTarget
            ? targetScreenPosition - direction * VisibleTargetPadding
            : GetScreenEdgePosition(direction);
        var progress = GetClearAnimationProgress();
        var scaleMultiplier = GetClearAnimationScale(progress);
        var alpha = GetClearAnimationAlpha(progress);
        var rotationOffset = MathHelper.TwoPi * progress;

        DrawArrow(
            Main.spriteBatch,
            arrowPosition,
            direction,
            routeAgeTicks: PulseDurationTicks,
            scaleMultiplier,
            alpha,
            rotationOffset);
        DrawTargetLabel(
            Main.spriteBatch,
            arrowPosition,
            player.Center,
            routeAgeTicks: double.PositiveInfinity,
            _clearAnimationDisplayName,
            _clearAnimationWorldPosition,
            alpha);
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

    private static void DrawArrow(
        SpriteBatch spriteBatch,
        Vector2 position,
        Vector2 direction,
        double routeAgeTicks,
        float scaleMultiplier = 1f,
        float alpha = 1f,
        float rotationOffset = 0f)
    {
        var texture = ModContent.Request<Texture2D>(ArrowTexturePath).Value;
        var scale = MathF.Min(MaxArrowSize / texture.Width, MaxArrowSize / texture.Height)
            * GetArrowPulseScale(routeAgeTicks)
            * scaleMultiplier;
        var glowAlpha = GetIntroGlowAlpha(routeAgeTicks);
        if (glowAlpha > 0f)
        {
            spriteBatch.Draw(
                texture,
                position,
                null,
                Color.Gold * glowAlpha * alpha,
                direction.ToRotation() + rotationOffset,
                texture.Size() * 0.5f,
                scale * 1.28f,
                SpriteEffects.None,
                0f);
        }

        spriteBatch.Draw(
            texture,
            position,
            null,
            Color.White * alpha,
            direction.ToRotation() + rotationOffset,
            texture.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawTargetLabel(
        SpriteBatch spriteBatch,
        Vector2 arrowPosition,
        Vector2 playerCenter,
        double routeAgeTicks,
        string? displayName = null,
        Vector2? worldPosition = null,
        float alphaMultiplier = 1f)
    {
        var targetAlpha = GetRevealAlpha(routeAgeTicks, NameRevealDelayTicks) * alphaMultiplier;
        var distanceAlpha = GetRevealAlpha(routeAgeTicks, DistanceRevealDelayTicks) * alphaMultiplier;
        if (targetAlpha <= 0f && distanceAlpha <= 0f)
        {
            return;
        }

        var targetWorldPosition = worldPosition ?? WorldPosition;
        var targetName = displayName ?? DisplayName;
        var distanceTiles = GetDistanceTiles(playerCenter, targetWorldPosition);
        var distanceText = Language.GetTextValue("Mods.Atlas.UI.NavigationArrow.Distance", distanceTiles);
        var font = FontAssets.MouseText.Value;
        const float scale = 0.7f;
        const float maxWidth = 240f;

        var targetText = TrimToWidth(font, targetName, scale, maxWidth);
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

    private static void StartClearAnimation()
    {
        _clearAnimationActive = true;
        _clearAnimationStartedUpdateCount = Main.GameUpdateCount;
        _clearAnimationWorldPosition = WorldPosition;
        _clearAnimationDisplayName = DisplayName;
    }

    private static void StopClearAnimation()
    {
        _clearAnimationActive = false;
        _clearAnimationStartedUpdateCount = 0;
        _clearAnimationWorldPosition = Vector2.Zero;
        _clearAnimationDisplayName = string.Empty;
    }

    private static void SetActiveTarget(
        NavigationTargetKind targetKind,
        Vector2 worldPosition,
        string displayName,
        int targetNpcId = -1,
        int targetNpcType = -1,
        int targetPlayerSlot = -1,
        string targetPlayerName = "")
    {
        _targetKind = targetKind;
        _targetNpcId = targetNpcId;
        _targetNpcType = targetNpcType;
        _targetPlayerSlot = targetPlayerSlot;
        _targetPlayerName = targetPlayerName;
        _worldPosition = worldPosition;
        _displayName = displayName;
        _startedUpdateCount = Main.GameUpdateCount;
        StopClearAnimation();
        Active = true;
    }

    private static bool TryResolveActiveTarget(out Vector2 worldPosition, out string displayName)
    {
        if (_targetKind == NavigationTargetKind.TownNpc)
        {
            if (!TryResolveNpc(_targetNpcId, out var npc) || npc.type != _targetNpcType)
            {
                worldPosition = _worldPosition;
                displayName = _displayName;
                return false;
            }

            _worldPosition = npc.Center;
            _displayName = npc.FullName;
        }
        else if (_targetKind == NavigationTargetKind.Player)
        {
            if (!TryResolvePlayer(_targetPlayerSlot, out var player)
                || !string.Equals(_targetPlayerName, player.name, StringComparison.Ordinal))
            {
                worldPosition = _worldPosition;
                displayName = _displayName;
                return false;
            }

            _worldPosition = player.Center;
        }

        worldPosition = _worldPosition;
        displayName = _displayName;
        return true;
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

    private static double GetClearAnimationAgeTicks()
    {
        if (Main.GameUpdateCount < _clearAnimationStartedUpdateCount)
        {
            return 0d;
        }

        return Main.GameUpdateCount - _clearAnimationStartedUpdateCount;
    }

    private static float GetClearAnimationProgress()
    {
        return MathHelper.Clamp((float)(GetClearAnimationAgeTicks() / ClearAnimationDurationTicks), 0f, 1f);
    }

    private static float GetClearAnimationScale(float progress)
    {
        var collapseProgress = MathHelper.SmoothStep(0f, 1f, progress);
        return MathHelper.Lerp(1f, 0.08f, collapseProgress);
    }

    private static float GetClearAnimationAlpha(float progress)
    {
        return 1f - MathHelper.SmoothStep(0f, 1f, progress);
    }

    private static int GetDistanceTiles(Vector2 fromWorldPosition, Vector2 toWorldPosition)
    {
        return Math.Max(0, (int)MathF.Round(Vector2.Distance(fromWorldPosition, toWorldPosition) / TileSize));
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
#pragma warning restore CS8632
