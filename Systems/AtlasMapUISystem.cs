using Atlas.UI;
using Atlas.UI.Controllers;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameInput;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.Systems;

public sealed class AtlasMapUISystem : ModSystem
{
    private UserInterface? _mapInterface;
    private AtlasMapUIState? _mapState;
    private bool _deleteDeathPointRequested;
    private bool _createCustomPointRequested;
    private bool _wasRightMouseDown;
    private bool _isInterfaceInteractionActive;
    private Vector2 _customPointWorldPosition;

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
            _wasRightMouseDown = false;
            _isInterfaceInteractionActive = false;
        }
    }

    public override void PostDrawFullscreenMap(ref string mouseText)
    {
        AtlasNpcTooltip.Clear();
        AtlasPaperTooltip.Clear();

        var blockMapInput = _mapState?.IsMouseOverInterface() == true || _isInterfaceInteractionActive;

        if (!blockMapInput
            && AtlasNativeMapNpcHoverResolver.Resolve(mouseText) is { } hoveredNpc)
        {
            AtlasNpcTooltip.Request(hoveredNpc.whoAmI);
            mouseText = string.Empty;
        }
        else if (_deleteDeathPointRequested)
        {
            _deleteDeathPointRequested = false;
            _mapState?.OpenDeathDeleteConfirmationFromMap();
        }
        else if (_createCustomPointRequested)
        {
            _createCustomPointRequested = false;
            _mapState?.OpenCustomPointEditorFromMap(_customPointWorldPosition);
        }

        AtlasCustomPointMapRenderer.Draw(Main.spriteBatch);
        AtlasMapFocusMarkerController.Draw(Main.spriteBatch);
        _mapInterface?.Draw(Main.spriteBatch, new GameTime());
        AtlasNpcTooltip.DrawPending(Main.spriteBatch);
        AtlasPaperTooltip.DrawPending(Main.spriteBatch);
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
        var rightMouseDown = Main.mouseRight;
        var rightMousePressed = rightMouseDown && !_wasRightMouseDown;
        _deleteDeathPointRequested = !blockMapInput
            && AtlasNativeDeathMarkerHoverResolver.IsHovered()
            && rightMousePressed;
        _createCustomPointRequested = !blockMapInput
            && !_deleteDeathPointRequested
            && rightMousePressed
            && AtlasFullscreenMapCoordinateConverter.TryScreenToWorld(Main.MouseScreen, out _customPointWorldPosition);
        _wasRightMouseDown = rightMouseDown;

        if (!blockMapInput)
        {
            orig(self, gameTime);
            return;
        }

        PlayerInput.LockVanillaMouseScroll("Atlas");

        var mouseLeft = Main.mouseLeft;
        var mouseRight = Main.mouseRight;
        var scrollWheelDelta = PlayerInput.ScrollWheelDelta;
        var scrollWheelDeltaForUI = PlayerInput.ScrollWheelDeltaForUI;
        var scrollWheelValue = PlayerInput.ScrollWheelValue;
        var scrollWheelValueOld = PlayerInput.ScrollWheelValueOld;

        Main.mouseLeft = false;
        Main.mouseRight = false;
        PlayerInput.ScrollWheelDelta = 0;
        PlayerInput.ScrollWheelDeltaForUI = 0;
        PlayerInput.ScrollWheelValueOld = PlayerInput.ScrollWheelValue;

        try
        {
            orig(self, gameTime);
        }
        finally
        {
            Main.mouseLeft = mouseLeft;
            Main.mouseRight = mouseRight;
            PlayerInput.ScrollWheelDelta = scrollWheelDelta;
            PlayerInput.ScrollWheelDeltaForUI = scrollWheelDeltaForUI;
            PlayerInput.ScrollWheelValue = scrollWheelValue;
            PlayerInput.ScrollWheelValueOld = scrollWheelValueOld;
        }
    }
}
