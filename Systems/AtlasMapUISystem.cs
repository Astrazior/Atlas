#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

using System;
using System.Collections.Generic;
using System.Reflection;
using Atlas.Data.Models;
using Atlas.UI;
using Atlas.UI.Controllers;
using Atlas.UI.Controls;
using Atlas.UI.Rendering;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.Graphics;
using Terraria.Graphics.Renderers;
using Terraria.GameInput;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.Systems;

public sealed class AtlasMapUISystem : ModSystem
{
    private UserInterface? _mapInterface;
    private AtlasMapUIState? _mapState;
    private bool _deleteDeathPointRequested;
    private bool _createCustomPointRequested;
    private bool _trackCustomPointRequested;
    private bool _editCustomPointRequested;
    private bool _wasLeftMouseDown;
    private bool _wasRightMouseDown;
    private bool _isInterfaceInteractionActive;
    private Hook? _drawNpcHeadFriendlyHook;
    private Hook? _drawNpcHeadBossHook;
    private Hook? _drawPlayerDeathMarkerHook;
    private Hook? _drawPlayerHeadHook;
    private Hook? _drawPotionOfReturnOriginalUsePositionHook;
    private Hook? _drawPotionOfReturnHomePositionHook;
    private static bool _suppressVanillaMapMarkers;
    private Vector2 _customPointWorldPosition;
    private AtlasCustomPointInfo? _customPointToTrack;
    private AtlasCustomPointInfo? _customPointToEdit;

    private delegate void OrigDrawNpcHeadFriendly(
        Entity theNpc,
        byte alpha,
        float headScale,
        SpriteEffects direction,
        int townHeadId,
        float x,
        float y);

    private delegate void OrigDrawNpcHeadBoss(
        Entity theNpc,
        byte alpha,
        float headScale,
        float rotation,
        SpriteEffects effects,
        int bossHeadId,
        float x,
        float y);

    private delegate bool OrigDrawPlayerDeathMarker(
        float x,
        float y,
        float scale,
        float left,
        float top,
        float headScale,
        int playerIndex);

    private delegate void OrigDrawPlayerHead(
        MapHeadRenderer self,
        Camera camera,
        Player drawPlayer,
        Vector2 position,
        float alpha,
        float scale,
        Color borderColor);

    private delegate void OrigDrawPotionOfReturnMapIcon(
        Main self,
        SpriteBatch spriteBatch,
        Vector2 mapTopLeft,
        Vector2 mapX2Y2AndOff,
        Rectangle? mapRectangle,
        float mapScale,
        float drawScale,
        ref string mouseTextString);

    public override void Load()
    {
        if (Main.dedServ)
        {
            return;
        }

        _mapState = new AtlasMapUIState();
        _mapState.Activate();

        _mapInterface = new UserInterface();
        _mapInterface.SetState(_mapState);
        On_Main.DrawMap += DrawMap;
        HookVanillaMapMarkers();
    }

    public override void Unload()
    {
        On_Main.DrawMap -= DrawMap;
        _drawNpcHeadFriendlyHook?.Dispose();
        _drawNpcHeadBossHook?.Dispose();
        _drawPlayerDeathMarkerHook?.Dispose();
        _drawPlayerHeadHook?.Dispose();
        _drawPotionOfReturnOriginalUsePositionHook?.Dispose();
        _drawPotionOfReturnHomePositionHook?.Dispose();
        _suppressVanillaMapMarkers = false;
        AtlasMapFocusMarkerController.Clear();
        _mapInterface = null;
        _mapState = null;
    }

    public override void UpdateUI(GameTime gameTime)
    {
        if (Main.mapFullscreen)
        {
            AtlasMapFocusMarkerController.Update();
            _mapInterface?.Update(gameTime);
        }
        else
        {
            _mapState?.ClosePanel();
            AtlasMapFocusMarkerController.Clear();
            AtlasCustomPointMapLayer.SetInputBlocked(false);
            AtlasCustomPointMapLayer.ClearHoveredPoint();
            _wasLeftMouseDown = false;
            _wasRightMouseDown = false;
            _isInterfaceInteractionActive = false;
        }
    }

    public override void PostDrawFullscreenMap(ref string mouseText)
    {
        AtlasNpcTooltip.Clear();
        AtlasPaperTooltip.Clear();
        AtlasControlsLegendTooltip.Clear();
        AtlasRouteTooltip.Clear();

        var blockMapInput = _mapState?.IsMouseOverInterface() == true || _isInterfaceInteractionActive;

        if (AtlasCleanMapSystem.IsActive)
        {
            _deleteDeathPointRequested = false;
            _trackCustomPointRequested = false;
            _editCustomPointRequested = false;
            _customPointToTrack = null;
            _customPointToEdit = null;
            AtlasCustomPointMapLayer.ClearHoveredPoint();
        }

        switch (AtlasCleanMapSystem.IsActive)
        {
            case false when _trackCustomPointRequested:
                _trackCustomPointRequested = false;
                _createCustomPointRequested = false;
                if (_customPointToTrack is not null)
                {
                    if (AtlasNavigationTargetSystem.Toggle(_customPointToTrack.WorldPosition, _customPointToTrack.Name))
                    {
                        AtlasMapFocusController.CloseFullscreenMap();
                    }

                    AtlasUISounds.PlayToMarker();
                }

                _customPointToTrack = null;
                mouseText = string.Empty;
                break;
            case false when _editCustomPointRequested:
                _editCustomPointRequested = false;
                _createCustomPointRequested = false;
                if (_customPointToEdit is not null)
                {
                    _mapState?.OpenCustomPointEditorFromMap(_customPointToEdit);
                }

                _customPointToEdit = null;
                mouseText = string.Empty;
                break;
            case false
                when !blockMapInput
                     && AtlasCustomPointMapLayer.HoveredPoint is null
                     && AtlasNativeMapNpcHoverResolver.Resolve(mouseText) is { } hoveredNpc:
                AtlasNpcTooltip.Request(hoveredNpc.whoAmI);
                mouseText = string.Empty;
                break;
            case false when _deleteDeathPointRequested:
                _deleteDeathPointRequested = false;
                _mapState?.OpenDeathDeleteConfirmationFromMap();
                break;
            default:
            {
                if (_createCustomPointRequested)
                {
                    _createCustomPointRequested = false;
                    _mapState?.OpenCustomPointEditorFromMap(_customPointWorldPosition);
                }

                break;
            }
        }

        if (!AtlasCleanMapSystem.IsActive)
        {
            AtlasMapFocusMarkerController.Draw(Main.spriteBatch);
        }

        _mapInterface?.Draw(Main.spriteBatch, new GameTime());

        AtlasPlayerHeadRenderer.Flush();

        AtlasNpcTooltip.DrawPending(Main.spriteBatch);
        AtlasPaperTooltip.DrawPending(Main.spriteBatch);
        AtlasControlsLegendTooltip.DrawPending(Main.spriteBatch);
        AtlasRouteTooltip.DrawPending(Main.spriteBatch);
    }

    public override void PreDrawMapIconOverlay(IReadOnlyList<IMapLayer> layers, MapOverlayDrawContext mapOverlayDrawContext)
    {
        if (!AtlasCleanMapSystem.IsActive)
        {
            return;
        }

        foreach (var layer in layers)
        {
            layer.Hide();
        }
    }

    private void DrawMap(On_Main.orig_DrawMap orig, Main self, GameTime gameTime)
    {
        var mouseOverInterface = _mapState?.IsMouseOverInterface() == true;
        var mouseButtonDown = Main.mouseLeft || Main.mouseRight;

        if (mouseOverInterface && mouseButtonDown)
        {
            _isInterfaceInteractionActive = true;
        }
        else if (!mouseButtonDown)
        {
            _isInterfaceInteractionActive = false;
        }

        var blockMapInput = mouseOverInterface || _isInterfaceInteractionActive;
        AtlasCustomPointMapLayer.SetInputBlocked(blockMapInput);
        var leftMouseDown = Main.mouseLeft;
        var leftMousePressed = leftMouseDown && !_wasLeftMouseDown;
        var rightMouseDown = Main.mouseRight;
        var rightMousePressed = rightMouseDown && !_wasRightMouseDown;
        var hoveredCustomPoint = !AtlasCleanMapSystem.IsActive && !blockMapInput
            ? AtlasCustomPointMapLayer.HoveredPoint
            : null;
        _trackCustomPointRequested = hoveredCustomPoint is not null && leftMousePressed;
        _customPointToTrack = _trackCustomPointRequested ? hoveredCustomPoint : null;
        _editCustomPointRequested = hoveredCustomPoint is not null
            && AtlasCustomPointSystem.CanEditPoint(hoveredCustomPoint)
            && rightMousePressed;
        _customPointToEdit = _editCustomPointRequested ? hoveredCustomPoint : null;
        _deleteDeathPointRequested = !AtlasCleanMapSystem.IsActive
            && !blockMapInput
            && !_editCustomPointRequested
            && AtlasNativeDeathMarkerHoverResolver.IsHovered()
            && rightMousePressed;
        _createCustomPointRequested = !blockMapInput
            && AtlasCustomPointSystem.CanCreatePoint()
            && !_deleteDeathPointRequested
            && !_editCustomPointRequested
            && rightMousePressed
            && AtlasFullscreenMapCoordinateConverter.TryScreenToWorld(Main.MouseScreen, out _customPointWorldPosition);
        _wasLeftMouseDown = leftMouseDown;
        _wasRightMouseDown = rightMouseDown;

        if (!blockMapInput)
        {
            DrawMapWithCleanMapMarkerSuppression(orig, self, gameTime);
            return;
        }

        PlayerInput.LockVanillaMouseScroll("Atlas");

        var mouseLeft = Main.mouseLeft;
        var mouseRight = Main.mouseRight;
        var scrollWheelDelta = PlayerInput.ScrollWheelDelta;
        var scrollWheelDeltaForUi = PlayerInput.ScrollWheelDeltaForUI;
        var scrollWheelValue = PlayerInput.ScrollWheelValue;
        var scrollWheelValueOld = PlayerInput.ScrollWheelValueOld;

        Main.mouseLeft = false;
        Main.mouseRight = false;
        PlayerInput.ScrollWheelDelta = 0;
        PlayerInput.ScrollWheelDeltaForUI = 0;
        PlayerInput.ScrollWheelValueOld = PlayerInput.ScrollWheelValue;

        try
        {
            DrawMapWithCleanMapMarkerSuppression(orig, self, gameTime);
        }
        finally
        {
            Main.mouseLeft = mouseLeft;
            Main.mouseRight = mouseRight;
            PlayerInput.ScrollWheelDelta = scrollWheelDelta;
            PlayerInput.ScrollWheelDeltaForUI = scrollWheelDeltaForUi;
            PlayerInput.ScrollWheelValue = scrollWheelValue;
            PlayerInput.ScrollWheelValueOld = scrollWheelValueOld;
        }
    }

    private static void DrawMapWithCleanMapMarkerSuppression(On_Main.orig_DrawMap orig, Main self, GameTime gameTime)
    {
        if (!AtlasCleanMapSystem.IsActive)
        {
            orig(self, gameTime);
            return;
        }

        var previousValue = _suppressVanillaMapMarkers;
        _suppressVanillaMapMarkers = true;
        try
        {
            orig(self, gameTime);
        }
        finally
        {
            _suppressVanillaMapMarkers = previousValue;
        }
    }

    private void HookVanillaMapMarkers()
    {
        const BindingFlags staticFlags = BindingFlags.Static | BindingFlags.NonPublic;
        const BindingFlags instanceFlags = BindingFlags.Instance | BindingFlags.NonPublic;

        _drawNpcHeadFriendlyHook = new Hook(
            RequireMethod(typeof(Main), "DrawNPCHeadFriendly", staticFlags),
            DrawNpcHeadFriendly);
        _drawNpcHeadBossHook = new Hook(
            RequireMethod(typeof(Main), "DrawNPCHeadBoss", staticFlags),
            DrawNpcHeadBoss);
        _drawPlayerDeathMarkerHook = new Hook(
            RequireMethod(typeof(Main), nameof(DrawPlayerDeathMarker), staticFlags),
            DrawPlayerDeathMarker);
        _drawPlayerHeadHook = new Hook(
            RequireMethod(typeof(MapHeadRenderer), nameof(MapHeadRenderer.DrawPlayerHead), BindingFlags.Instance | BindingFlags.Public),
            DrawPlayerHead);
        _drawPotionOfReturnOriginalUsePositionHook = new Hook(
            RequireMethod(typeof(Main), "DrawMapIcons_PotionOfReturnAppearAfterUsePosition", instanceFlags),
            DrawPotionOfReturnOriginalUsePosition);
        _drawPotionOfReturnHomePositionHook = new Hook(
            RequireMethod(typeof(Main), "DrawMapIcons_PotionOfReturnHomePosition", instanceFlags),
            DrawPotionOfReturnHomePosition);
    }

    private static MethodInfo RequireMethod(Type type, string name, BindingFlags bindingFlags)
    {
        return type.GetMethod(name, bindingFlags)
            ?? throw new MissingMethodException(type.FullName, name);
    }

    private static bool ShouldSuppressVanillaMapMarker()
    {
        return _suppressVanillaMapMarkers;
    }

    private static void DrawNpcHeadFriendly(
        OrigDrawNpcHeadFriendly orig,
        Entity theNpc,
        byte alpha,
        float headScale,
        SpriteEffects direction,
        int townHeadId,
        float x,
        float y)
    {
        if (ShouldSuppressVanillaMapMarker())
        {
            return;
        }

        orig(theNpc, alpha, headScale, direction, townHeadId, x, y);
    }

    private static void DrawNpcHeadBoss(
        OrigDrawNpcHeadBoss orig,
        Entity theNpc,
        byte alpha,
        float headScale,
        float rotation,
        SpriteEffects effects,
        int bossHeadId,
        float x,
        float y)
    {
        if (ShouldSuppressVanillaMapMarker())
        {
            return;
        }

        orig(theNpc, alpha, headScale, rotation, effects, bossHeadId, x, y);
    }

    private static bool DrawPlayerDeathMarker(
        OrigDrawPlayerDeathMarker orig,
        float x,
        float y,
        float scale,
        float left,
        float top,
        float headScale,
        int playerIndex)
    {
        return !ShouldSuppressVanillaMapMarker()
            && orig(x, y, scale, left, top, headScale, playerIndex);
    }

    private static void DrawPlayerHead(
        OrigDrawPlayerHead orig,
        MapHeadRenderer self,
        Camera camera,
        Player drawPlayer,
        Vector2 position,
        float alpha,
        float scale,
        Color borderColor)
    {
        if (ShouldSuppressVanillaMapMarker())
        {
            return;
        }

        orig(self, camera, drawPlayer, position, alpha, scale, borderColor);
    }

    private static void DrawPotionOfReturnOriginalUsePosition(
        OrigDrawPotionOfReturnMapIcon orig,
        Main self,
        SpriteBatch spriteBatch,
        Vector2 mapTopLeft,
        Vector2 mapX2Y2AndOff,
        Rectangle? mapRectangle,
        float mapScale,
        float drawScale,
        ref string mouseTextString)
    {
        if (ShouldSuppressVanillaMapMarker())
        {
            return;
        }

        orig(self, spriteBatch, mapTopLeft, mapX2Y2AndOff, mapRectangle, mapScale, drawScale, ref mouseTextString);
    }

    private static void DrawPotionOfReturnHomePosition(
        OrigDrawPotionOfReturnMapIcon orig,
        Main self,
        SpriteBatch spriteBatch,
        Vector2 mapTopLeft,
        Vector2 mapX2Y2AndOff,
        Rectangle? mapRectangle,
        float mapScale,
        float drawScale,
        ref string mouseTextString)
    {
        if (ShouldSuppressVanillaMapMarker())
        {
            return;
        }

        orig(self, spriteBatch, mapTopLeft, mapX2Y2AndOff, mapRectangle, mapScale, drawScale, ref mouseTextString);
    }
}
#pragma warning restore CS8632
