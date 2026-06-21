using Atlas.UI.Controls;
using Atlas.UI.Panels;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Atlas.UI;

public sealed class AtlasMapUIState : UIState
{
    private const float ToolbarLeft = 18f;
    private const float ToolbarTop = 176f;
    private const float ButtonSize = 48f;
    private const float PanelLeft = ToolbarLeft + ButtonSize + 12f;
    private const float PanelTop = ToolbarTop;
    private const float PanelWidth = 318f;
    private const float PanelHeight = 470f;

    private AtlasMapIconButton? _npcButton;
    private AtlasNpcPanel? _npcPanel;
    private int _refreshTimer;

    public override void OnInitialize()
    {
        Main.instance.LoadItem(ItemID.Compass);

        _npcButton = new AtlasMapIconButton(
            () => TextureAssets.Item[ItemID.Compass].Value,
            Language.GetTextValue("Mods.Atlas.UI.OpenNpcPanel"),
            ToggleNpcPanel);
        _npcButton.Left.Set(ToolbarLeft, 0f);
        _npcButton.Top.Set(ToolbarTop, 0f);
        _npcButton.Width.Set(ButtonSize, 0f);
        _npcButton.Height.Set(ButtonSize, 0f);
        Append(_npcButton);

        _npcPanel = new AtlasNpcPanel();
        _npcPanel.Left.Set(PanelLeft, 0f);
        _npcPanel.Top.Set(PanelTop, 0f);
        _npcPanel.Width.Set(PanelWidth, 0f);
        _npcPanel.Height.Set(PanelHeight, 0f);
        _npcPanel.Hide();
        Append(_npcPanel);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);

        if (_npcPanel?.Visible != true)
        {
            return;
        }

        _refreshTimer++;
        if (_refreshTimer < 30) return;
        _refreshTimer = 0;
        _npcPanel.RefreshNpcRows();
    }

    public void ClosePanel()
    {
        _npcPanel?.Hide();
        _npcButton?.SetActive(false);
    }

    public bool IsMouseOverInterface()
    {
        return _npcButton?.IsMouseHovering == true
            || _npcPanel?.IsMouseOverPanel() == true;
    }

    private void ToggleNpcPanel()
    {
        if (_npcPanel is null || _npcButton is null)
        {
            return;
        }

        if (_npcPanel.Visible)
        {
            ClosePanel();
            return;
        }

        _npcPanel.Show();
        _npcPanel.RefreshNpcRows(force: true);
        _npcButton.SetActive(true);
    }
}
