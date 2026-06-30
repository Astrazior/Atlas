using System.Collections.Generic;
using Atlas.Data.Models;
using Atlas.UI;
using Atlas.UI.Controllers;
using Atlas.UI.Controls;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Terraria;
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
    private readonly bool[] _npcActiveStates = new bool[Main.maxNPCs];
    private readonly bool[] _playerActiveStates = new bool[Main.maxPlayers];
    private readonly bool[] _playerDeathStates = new bool[Main.maxPlayers];
    private Vector2 _customPointWorldPosition;
    private AtlasCustomPointInfo? _customPointToTrack;
    private AtlasCustomPointInfo? _customPointToEdit;
    private Vector2? _potionOfReturnOriginalUsePosition;
    private Vector2? _potionOfReturnHomePosition;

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
    }

    public override void Unload()
    {
        On_Main.DrawMap -= DrawMap;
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
            DrawMapWithCleanMapState(orig, self, gameTime);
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
            DrawMapWithCleanMapState(orig, self, gameTime);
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

    private void DrawMapWithCleanMapState(On_Main.orig_DrawMap orig, Main self, GameTime gameTime)
    {
        if (!AtlasCleanMapSystem.IsActive)
        {
            orig(self, gameTime);
            return;
        }

        HideVanillaOverlayState();
        try
        {
            orig(self, gameTime);
        }
        finally
        {
            RestoreVanillaOverlayState();
        }
    }

    private void HideVanillaOverlayState()
    {
        for (var i = 0; i < Main.maxNPCs; i++)
        {
            _npcActiveStates[i] = Main.npc[i].active;
            Main.npc[i].active = false;
        }

        for (var i = 0; i < Main.maxPlayers; i++)
        {
            _playerActiveStates[i] = Main.player[i].active;
            _playerDeathStates[i] = Main.player[i].showLastDeath;
            Main.player[i].active = false;
            Main.player[i].showLastDeath = false;
        }

        var localPlayer = Main.LocalPlayer;
        _potionOfReturnOriginalUsePosition = localPlayer.PotionOfReturnOriginalUsePosition;
        _potionOfReturnHomePosition = localPlayer.PotionOfReturnHomePosition;
        localPlayer.PotionOfReturnOriginalUsePosition = null;
        localPlayer.PotionOfReturnHomePosition = null;
    }

    private void RestoreVanillaOverlayState()
    {
        for (var i = 0; i < Main.maxNPCs; i++)
        {
            Main.npc[i].active = _npcActiveStates[i];
        }

        for (var i = 0; i < Main.maxPlayers; i++)
        {
            Main.player[i].active = _playerActiveStates[i];
            Main.player[i].showLastDeath = _playerDeathStates[i];
        }

        var localPlayer = Main.LocalPlayer;
        localPlayer.PotionOfReturnOriginalUsePosition = _potionOfReturnOriginalUsePosition;
        localPlayer.PotionOfReturnHomePosition = _potionOfReturnHomePosition;
    }
}
