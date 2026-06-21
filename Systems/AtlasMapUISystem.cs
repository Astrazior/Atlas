using Atlas.UI;
using Atlas.UI.Controllers;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.Systems;

public sealed class AtlasMapUISystem : ModSystem
{
    private UserInterface? _mapInterface;
    private AtlasMapUIState? _mapState;
    private bool _deleteDeathPointRequested;
    private bool _wasRightMouseDown;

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
        _mapInterface = null;
        _mapState = null;
    }

    public override void UpdateUI(GameTime gameTime)
    {
        if (Main.mapFullscreen)
        {
            _mapInterface?.Update(gameTime);
        }
        else
        {
            _mapState?.ClosePanel();
            _wasRightMouseDown = false;
        }
    }

    public override void PostDrawFullscreenMap(ref string mouseText)
    {
        AtlasNpcTooltip.Clear();
        AtlasPaperTooltip.Clear();

        if (_mapState?.IsMouseOverInterface() != true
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

        _mapInterface?.Draw(Main.spriteBatch, new GameTime());
        AtlasNpcTooltip.DrawPending(Main.spriteBatch);
        AtlasPaperTooltip.DrawPending(Main.spriteBatch);
    }

    private void DrawMap(On_Main.orig_DrawMap orig, Main self, GameTime gameTime)
    {
        var mouseOverInterface = _mapState?.IsMouseOverInterface() == true;
        var rightMouseDown = Main.mouseRight;
        _deleteDeathPointRequested = !mouseOverInterface
            && AtlasNativeDeathMarkerHoverResolver.IsHovered()
            && rightMouseDown
            && !_wasRightMouseDown;
        _wasRightMouseDown = rightMouseDown;

        if (!mouseOverInterface)
        {
            orig(self, gameTime);
            return;
        }

        var mouseLeft = Main.mouseLeft;
        var mouseRight = Main.mouseRight;
        Main.mouseLeft = false;
        Main.mouseRight = false;

        try
        {
            orig(self, gameTime);
        }
        finally
        {
            Main.mouseLeft = mouseLeft;
            Main.mouseRight = mouseRight;
        }
    }
}
