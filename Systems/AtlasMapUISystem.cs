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
    }

    public override void Unload()
    {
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
        }
    }

    public override void PostDrawFullscreenMap(ref string mouseText)
    {
        AtlasNpcTooltip.Clear();

        if (_mapState?.IsMouseOverInterface() != true
            && AtlasNativeMapNpcHoverResolver.Resolve(mouseText) is { } hoveredNpc)
        {
            AtlasNpcTooltip.Request(hoveredNpc.whoAmI);
            mouseText = string.Empty;
        }

        _mapInterface?.Draw(Main.spriteBatch, new GameTime());
        AtlasNpcTooltip.DrawPending(Main.spriteBatch);
    }
}
