#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

using System;
using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Atlas.Systems;
using Atlas.UI.Controls;
using Atlas.UI.Panels;
using Atlas.UI.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI;

public sealed class AtlasMapUIState : UIState
{
    private const string AtlasButtonClosedTexturePath = "Atlas/Assets/UI/Buttons/atlas";
    private const string AtlasButtonOpenTexturePath = "Atlas/Assets/UI/Buttons/atlas_open";
    private const string CleanMapButtonTexturePath = "Atlas/Assets/UI/Buttons/clean_map";
    private const string SmartSearchButtonTexturePath = "Atlas/Assets/UI/Buttons/smart_search";
    private const string MultiplayerButtonTexturePath = "Atlas/Assets/UI/Buttons/multiplayer";
    private const float ToolbarLeft = 18f;
    private const float ToolbarTop = 176f;
    private const float ButtonSize = 48f;
    private const float AtlasButtonOpenWidth = 64f;
    private const float AtlasButtonOpenHeight = 48f;
    private const float PanelLeft = ToolbarLeft + ButtonSize + 12f;
    private const float PanelTop = ToolbarTop;
    private const float PanelWidth = 528f;
    private const float PanelHeight = 480f;
    private const float ToolPanelWidth = 144f;
    private const float CategoryTabTop = PanelTop - 22f;
    private const float CategoryTabSpacing = 43f;
    private const float LeftCategoryTabsLeft = PanelLeft + 33f;
    private const float RightCategoryTabsLeft = PanelLeft + 225f;
    private const float CleanMapButtonSize = 64f;
    private const float CleanMapButtonLeft = PanelLeft + PanelWidth - 106f;
    private const float CleanMapButtonTop = PanelTop + 38f;
    private const float SmartSearchButtonSize = 64f;
    private const float SmartSearchButtonLeft = CleanMapButtonLeft;
    private const float SmartSearchButtonTop = CleanMapButtonTop + 74f;
    private const float MultiplayerButtonSize = 64f;
    private const float MultiplayerButtonLeft = CleanMapButtonLeft;
    private const float MultiplayerButtonTop = SmartSearchButtonTop + 74f;
    private const float InfoButtonSize = 40f;
    private const float InfoButtonLeft = PanelLeft + PanelWidth - ToolPanelWidth - InfoButtonSize - 26f;
    private const float InfoButtonTop = PanelTop + 24f;

    private AtlasBareIconButton? _atlasButton;
    private AtlasBareIconButton? _multiplayerButton;
    private AtlasBareIconButton? _cleanMapButton;
    private AtlasBareIconButton? _smartSearchButton;
    private AtlasLegendInfoButton? _infoButton;
    private AtlasNavigationPanel? _navigationPanel;
    private AtlasCategoryTabButton? _npcCategoryButton;
    private AtlasCategoryTabButton? _favoriteCategoryButton;
    private AtlasCategoryTabButton? _deathCategoryButton;
    private AtlasCategoryTabButton? _playerCategoryButton;
    private AtlasCategoryTabButton? _pylonCategoryButton;
    private AtlasCategoryTabButton? _customPointCategoryButton;
    private AtlasDeathDeleteConfirmation? _deleteConfirmation;
    private AtlasCustomPointEditor? _customPointEditor;
    private AtlasRoleSelectionPanel? _roleSelectionPanel;
    private int _refreshTimer;
    private bool _isMouseInteractingWithInterface;

    public override void OnInitialize()
    {
        _atlasButton = new AtlasBareIconButton(
            () => ModContent.Request<Texture2D>(GetAtlasButtonTexturePath()).Value,
            () => Language.GetTextValue("Mods.Atlas.UI.OpenAtlas"),
            ToggleNpcPanel,
            maxDrawSize: new Vector2(AtlasButtonOpenWidth, AtlasButtonOpenHeight),
            playClickSound: false);
        _atlasButton.Left.Set(ToolbarLeft, 0f);
        _atlasButton.Top.Set(ToolbarTop, 0f);
        _atlasButton.Width.Set(ButtonSize, 0f);
        _atlasButton.Height.Set(ButtonSize, 0f);
        Append(_atlasButton);

        _navigationPanel = new AtlasNavigationPanel(
            OpenDeathDeleteConfirmation,
            OpenCustomPointEditor,
            OpenRoleSelectionPanel);
        _navigationPanel.Left.Set(PanelLeft, 0f);
        _navigationPanel.Top.Set(PanelTop, 0f);
        _navigationPanel.Width.Set(PanelWidth, 0f);
        _navigationPanel.Height.Set(PanelHeight, 0f);
        _navigationPanel.Hide();
        Append(_navigationPanel);

        Main.instance.LoadItem(ItemID.GoldCoin);
        Main.instance.LoadItem(ItemID.Tombstone);
        Main.instance.LoadItem(ItemID.GPS);
        Main.instance.LoadItem(ItemID.TeleportationPylonPurity);

        _favoriteCategoryButton = CreateFavoriteCategoryButton(
            "Mods.Atlas.UI.Favorites.Title",
            AtlasMapCategory.Favorites,
            LeftCategoryTabsLeft);
        _customPointCategoryButton = CreateCustomPointCategoryButton(
            "Mods.Atlas.UI.CustomPoints.Title",
            AtlasMapCategory.CustomPoints,
            LeftCategoryTabsLeft + CategoryTabSpacing);
        _npcCategoryButton = CreateGuideCategoryButton(
            "Mods.Atlas.UI.TownNpcs",
            AtlasMapCategory.TownNpcs,
            LeftCategoryTabsLeft + CategoryTabSpacing * 2f);
        _deathCategoryButton = CreateCategoryButton(
            ItemID.Tombstone,
            "Mods.Atlas.UI.DeathPoints.Title",
            AtlasMapCategory.DeathPoints,
            RightCategoryTabsLeft);
        _playerCategoryButton = CreatePlayerCategoryButton(
            "Mods.Atlas.UI.PlayerPoints.Title",
            AtlasMapCategory.PlayerPoints,
            RightCategoryTabsLeft + CategoryTabSpacing);
        _pylonCategoryButton = CreateCategoryButton(
            ItemID.TeleportationPylonPurity,
            "Mods.Atlas.UI.Pylons.Title",
            AtlasMapCategory.Pylons,
            RightCategoryTabsLeft + CategoryTabSpacing * 2f);

        _cleanMapButton = new AtlasBareIconButton(
            () => ModContent.Request<Texture2D>(CleanMapButtonTexturePath).Value,
            () => Language.GetTextValue(AtlasCleanMapSystem.IsActive
                ? "Mods.Atlas.UI.CleanMap.Show"
                : "Mods.Atlas.UI.CleanMap.Hide"),
            AtlasCleanMapSystem.Toggle,
            maxDrawSize: new Vector2(CleanMapButtonSize));
        _cleanMapButton.Left.Set(CleanMapButtonLeft, 0f);
        _cleanMapButton.Top.Set(CleanMapButtonTop, 0f);
        _cleanMapButton.Width.Set(CleanMapButtonSize, 0f);
        _cleanMapButton.Height.Set(CleanMapButtonSize, 0f);
        Append(_cleanMapButton);

        _smartSearchButton = new AtlasBareIconButton(
            () => ModContent.Request<Texture2D>(SmartSearchButtonTexturePath).Value,
            () => Language.GetTextValue("Mods.Atlas.UI.SmartSearch.Title"),
            OpenSmartSearch,
            maxDrawSize: new Vector2(SmartSearchButtonSize));
        _smartSearchButton.Left.Set(SmartSearchButtonLeft, 0f);
        _smartSearchButton.Top.Set(SmartSearchButtonTop, 0f);
        _smartSearchButton.Width.Set(SmartSearchButtonSize, 0f);
        _smartSearchButton.Height.Set(SmartSearchButtonSize, 0f);
        Append(_smartSearchButton);

        _multiplayerButton = new AtlasBareIconButton(
            () => ModContent.Request<Texture2D>(MultiplayerButtonTexturePath).Value,
            () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.Title"),
            OpenMultiplayer,
            maxDrawSize: new Vector2(MultiplayerButtonSize));
        _multiplayerButton.Left.Set(MultiplayerButtonLeft, 0f);
        _multiplayerButton.Top.Set(MultiplayerButtonTop, 0f);
        _multiplayerButton.Width.Set(MultiplayerButtonSize, 0f);
        _multiplayerButton.Height.Set(MultiplayerButtonSize, 0f);
        Append(_multiplayerButton);

        _infoButton = new AtlasLegendInfoButton();
        _infoButton.Left.Set(InfoButtonLeft, 0f);
        _infoButton.Top.Set(InfoButtonTop, 0f);
        _infoButton.Width.Set(InfoButtonSize, 0f);
        _infoButton.Height.Set(InfoButtonSize, 0f);
        Append(_infoButton);

        HideCategoryButtons();
    }

    public override void Update(GameTime gameTime)
    {
        var mouseOverInterfaceBeforeUpdate = IsMouseOverInterface();

        if (mouseOverInterfaceBeforeUpdate)
        {
            BlockVanillaMapInput();
        }

        base.Update(gameTime);
        SyncCategoryButtons();

        var mouseOverInterface = IsMouseOverInterface();
        UpdateInterfaceInteractionState(mouseOverInterface);

        if (mouseOverInterface || _isMouseInteractingWithInterface)
        {
            BlockVanillaMapInput();
        }

        if (_navigationPanel?.Visible != true)
        {
            return;
        }

        AtlasSmartSearchSystem.UpdateScan();
        _refreshTimer++;
        if (_refreshTimer < 30) return;
        _refreshTimer = 0;
        _navigationPanel.Refresh();
    }

    public void ClosePanel(bool playSound = false)
    {
        if (playSound && _navigationPanel?.Visible == true)
        {
            AtlasUISounds.PlayAtlasClose();
        }

        _navigationPanel?.Hide();
        _atlasButton?.SetActive(false);
        _multiplayerButton?.SetActive(false);
        CloseDeleteConfirmation();
        CloseCustomPointEditor();
        CloseRoleSelectionPanel();
        HideCategoryButtons();
        _isMouseInteractingWithInterface = false;
    }

    public bool IsMouseOverInterface()
    {
        return _isMouseInteractingWithInterface || IsCursorOverInterface();
    }

    private bool IsCursorOverInterface()
    {
        if (_deleteConfirmation is not null || _customPointEditor is not null || _roleSelectionPanel is not null)
        {
            return true;
        }

        var mousePosition = Main.MouseScreen;
        var panelVisible = _navigationPanel?.Visible == true;

        return _atlasButton?.ContainsPoint(mousePosition) == true
            || _multiplayerButton?.ContainsPoint(mousePosition) == true
            || panelVisible && (_navigationPanel?.ContainsPoint(mousePosition) == true
                || _navigationPanel?.IsMouseOverPanel() == true
                || _npcCategoryButton?.ContainsPoint(mousePosition) == true
                || _npcCategoryButton?.IsMouseOverButton == true
                || _favoriteCategoryButton?.ContainsPoint(mousePosition) == true
                || _favoriteCategoryButton?.IsMouseOverButton == true
                || _deathCategoryButton?.ContainsPoint(mousePosition) == true
                || _deathCategoryButton?.IsMouseOverButton == true
                || _playerCategoryButton?.ContainsPoint(mousePosition) == true
                || _playerCategoryButton?.IsMouseOverButton == true
                || _pylonCategoryButton?.ContainsPoint(mousePosition) == true
                || _pylonCategoryButton?.IsMouseOverButton == true
                || _customPointCategoryButton?.ContainsPoint(mousePosition) == true
                || _customPointCategoryButton?.IsMouseOverButton == true
                || _cleanMapButton?.ContainsPoint(mousePosition) == true
                || _smartSearchButton?.ContainsPoint(mousePosition) == true
                || _infoButton?.ContainsPoint(mousePosition) == true)
            || _deleteConfirmation?.ContainsPoint(mousePosition) == true
            || _customPointEditor?.ContainsPoint(mousePosition) == true
            || _roleSelectionPanel?.ContainsPoint(mousePosition) == true;
    }

    private void UpdateInterfaceInteractionState(bool mouseOverInterface)
    {
        if (mouseOverInterface && (Main.mouseLeft || Main.mouseRight))
        {
            _isMouseInteractingWithInterface = true;
            return;
        }

        if (!Main.mouseLeft && !Main.mouseRight)
        {
            _isMouseInteractingWithInterface = false;
        }
    }

    private static void BlockVanillaMapInput()
    {
        Main.LocalPlayer.mouseInterface = true;
        PlayerInput.LockVanillaMouseScroll("Atlas");
    }

    public void OpenDeathDeleteConfirmationFromMap()
    {
        if (_navigationPanel is null || _atlasButton is null)
        {
            return;
        }

        var wasVisible = _navigationPanel.Visible;
        _navigationPanel.ShowDeathPoints();
        PlayAtlasOpenSoundIfNeeded(wasVisible);
        _atlasButton.SetActive(true);
        ShowCategoryButtons();
        SyncCategoryButtons();
        OpenDeathDeleteConfirmation();
    }

    public void OpenCustomPointEditorFromMap(Vector2 worldPosition)
    {
        if (_navigationPanel is null || _atlasButton is null)
        {
            return;
        }

        var wasVisible = _navigationPanel.Visible;
        _navigationPanel.Show();
        PlayAtlasOpenSoundIfNeeded(wasVisible);
        _navigationPanel.SelectCategory(AtlasMapCategory.CustomPoints);
        _atlasButton.SetActive(true);
        ShowCategoryButtons();
        SyncCategoryButtons();
        OpenCustomPointEditor(null, worldPosition);
    }

    public void OpenCustomPointEditorFromMap(AtlasCustomPointInfo point)
    {
        if (_navigationPanel is null || _atlasButton is null)
        {
            return;
        }

        var wasVisible = _navigationPanel.Visible;
        _navigationPanel.Show();
        PlayAtlasOpenSoundIfNeeded(wasVisible);
        _navigationPanel.SelectCategory(AtlasMapCategory.CustomPoints);
        _navigationPanel.Refresh(force: true);
        _atlasButton.SetActive(true);
        ShowCategoryButtons();
        SyncCategoryButtons();
        OpenCustomPointEditor(point);
    }

    private void ToggleNpcPanel()
    {
        if (_navigationPanel is null || _atlasButton is null)
        {
            return;
        }

        if (_navigationPanel.Visible)
        {
            ClosePanel(playSound: true);
            return;
        }

        _navigationPanel.Show();
        AtlasSmartSearchSystem.StartScan(force: true);
        AtlasUISounds.PlayAtlasOpen();
        _navigationPanel.Refresh(force: true);
        _atlasButton.SetActive(true);
        ShowCategoryButtons();
        SyncCategoryButtons();
    }

    private void OpenSmartSearch()
    {
        if (_navigationPanel is null || _atlasButton is null)
        {
            return;
        }

        var wasVisible = _navigationPanel.Visible;
        _navigationPanel.Show();
        AtlasSmartSearchSystem.StartScan(force: true);
        PlayAtlasOpenSoundIfNeeded(wasVisible);
        _navigationPanel.SelectCategory(AtlasMapCategory.SmartSearch);
        _navigationPanel.Refresh(force: true);
        _atlasButton.SetActive(true);
        ShowCategoryButtons();
        SyncCategoryButtons();
    }

    private void OpenMultiplayer()
    {
        if (_navigationPanel is null || _atlasButton is null)
        {
            return;
        }

        var wasVisible = _navigationPanel.Visible;
        _navigationPanel.Show();
        PlayAtlasOpenSoundIfNeeded(wasVisible);
        _navigationPanel.SelectCategory(AtlasMapCategory.Multiplayer);
        _navigationPanel.Refresh(force: true);
        _atlasButton.SetActive(true);
        ShowCategoryButtons();
        SyncCategoryButtons();
    }

    private AtlasCategoryTabButton CreateCategoryButton(
        int itemId,
        string localizationKey,
        AtlasMapCategory category,
        float left)
    {
        var button = new AtlasCategoryTabButton(
            () => TextureAssets.Item[itemId].Value,
            () => Language.GetTextValue(localizationKey),
            () =>
            {
                _navigationPanel?.SelectCategory(category);
                SyncCategoryButtons();
            });
        button.Left.Set(left, 0f);
        button.Top.Set(CategoryTabTop, 0f);
        button.Width.Set(40f, 0f);
        button.Height.Set(40f, 0f);
        Append(button);
        return button;
    }


    private AtlasCategoryTabButton CreatePlayerCategoryButton(
        string localizationKey,
        AtlasMapCategory category,
        float left)
    {
        var button = new AtlasCategoryTabButton(
            DrawPlayerCategoryIcon,
            () => Language.GetTextValue(localizationKey),
            () =>
            {
                _navigationPanel?.SelectCategory(category);
                SyncCategoryButtons();
            });
        button.Left.Set(left, 0f);
        button.Top.Set(CategoryTabTop, 0f);
        button.Width.Set(40f, 0f);
        button.Height.Set(40f, 0f);
        Append(button);
        return button;
    }

    private AtlasCategoryTabButton CreateCustomPointCategoryButton(
        string localizationKey,
        AtlasMapCategory category,
        float left)
    {
        var button = new AtlasCategoryTabButton(
            DrawCustomPointCategoryIcon,
            () => Language.GetTextValue(localizationKey),
            () =>
            {
                _navigationPanel?.SelectCategory(category);
                SyncCategoryButtons();
            });
        button.Left.Set(left, 0f);
        button.Top.Set(CategoryTabTop, 0f);
        button.Width.Set(40f, 0f);
        button.Height.Set(40f, 0f);
        Append(button);
        return button;
    }

    private AtlasCategoryTabButton CreateFavoriteCategoryButton(
        string localizationKey,
        AtlasMapCategory category,
        float left)
    {
        var button = new AtlasCategoryTabButton(
            DrawFavoriteCategoryIcon,
            () => Language.GetTextValue(localizationKey),
            () =>
            {
                _navigationPanel?.SelectCategory(category);
                SyncCategoryButtons();
            });
        button.Left.Set(left, 0f);
        button.Top.Set(CategoryTabTop, 0f);
        button.Width.Set(40f, 0f);
        button.Height.Set(40f, 0f);
        Append(button);
        return button;
    }
    
    private AtlasCategoryTabButton CreateGuideCategoryButton(
        string localizationKey,
        AtlasMapCategory category,
        float left)
    {
        var button = new AtlasCategoryTabButton(
            DrawGuideCategoryIcon,
            () => Language.GetTextValue(localizationKey),
            () =>
            {
                _navigationPanel?.SelectCategory(category);
                SyncCategoryButtons();
            });

        button.Left.Set(left, 0f);
        button.Top.Set(CategoryTabTop, 0f);
        button.Width.Set(40f, 0f);
        button.Height.Set(40f, 0f);
        Append(button);
        return button;
    }
    
    private static void DrawGuideCategoryIcon(SpriteBatch spriteBatch, Rectangle bounds, Color iconColor)
    {
        var head = TextureAssets.NpcHead[NPCHeadID.Guide].Value;
        var center = new Vector2(bounds.X + 20f, bounds.Y + 18f);
        var scale = MathF.Min(25f / head.Width, 25f / head.Height);

        spriteBatch.Draw(
            head,
            center,
            null,
            iconColor,
            0f,
            head.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawPlayerCategoryIcon(SpriteBatch spriteBatch, Rectangle bounds, Color iconColor)
    {
        var center = new Vector2(bounds.X + 20f, bounds.Y + 18f);
        
        if (AtlasPlayerHeadRenderer.TryDraw(spriteBatch, center, 1f, iconColor.A / 255f))
        {
            return;
        }

        Main.instance.LoadItem(ItemID.GPS);
        var icon = TextureAssets.Item[ItemID.GPS].Value;
        var iconScale = MathF.Min(25f / icon.Width, 25f / icon.Height);

        spriteBatch.Draw(
            icon,
            center,
            null,
            iconColor,
            0f,
            icon.Size() * 0.5f,
            iconScale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawFavoriteCategoryIcon(SpriteBatch spriteBatch, Rectangle bounds, Color iconColor)
    {
        const string texturePath = "Images/UI/Bestiary/Icon_Rank_Light";
        var icon = Main.Assets.Request<Texture2D>(texturePath).Value;
        var center = new Vector2(bounds.X + 20f, bounds.Y + 18f);
        var iconScale = MathF.Min(27f / icon.Width, 27f / icon.Height);

        spriteBatch.Draw(
            icon,
            center,
            null,
            iconColor,
            0f,
            icon.Size() * 0.5f,
            iconScale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawCustomPointCategoryIcon(SpriteBatch spriteBatch, Rectangle bounds, Color iconColor)
    {
        AtlasCustomMarkerIconRenderer.Draw(
            spriteBatch,
            AtlasCustomMarkerIconCatalog.CategoryIconKey,
            new Vector2(bounds.X + 20f, bounds.Y + 20f),
            30f,
            iconColor.A / 255f);
    }

    private void SyncCategoryButtons()
    {
        if (_navigationPanel is null)
        {
            return;
        }

        _npcCategoryButton?.SetActive(_navigationPanel.Category == AtlasMapCategory.TownNpcs);
        _favoriteCategoryButton?.SetActive(_navigationPanel.Category == AtlasMapCategory.Favorites);
        _deathCategoryButton?.SetActive(_navigationPanel.Category == AtlasMapCategory.DeathPoints);
        _playerCategoryButton?.SetActive(_navigationPanel.Category == AtlasMapCategory.PlayerPoints);
        _pylonCategoryButton?.SetActive(_navigationPanel.Category == AtlasMapCategory.Pylons);
        _customPointCategoryButton?.SetActive(_navigationPanel.Category == AtlasMapCategory.CustomPoints);
        _multiplayerButton?.SetActive(_navigationPanel.Category == AtlasMapCategory.Multiplayer);
        _cleanMapButton?.SetActive(AtlasCleanMapSystem.IsActive);
        _smartSearchButton?.SetActive(_navigationPanel.Category == AtlasMapCategory.SmartSearch);
    }

    private string GetAtlasButtonTexturePath()
    {
        return _navigationPanel?.Visible == true
            ? AtlasButtonOpenTexturePath
            : AtlasButtonClosedTexturePath;
    }

    private static void PlayAtlasOpenSoundIfNeeded(bool wasVisible)
    {
        if (!wasVisible)
        {
            AtlasUISounds.PlayAtlasOpen();
        }
    }

    private void ShowCategoryButtons()
    {
        _npcCategoryButton?.Show();
        _favoriteCategoryButton?.Show();
        _deathCategoryButton?.Show();
        _playerCategoryButton?.Show();
        _pylonCategoryButton?.Show();
        _customPointCategoryButton?.Show();
        _cleanMapButton?.Show();
        _smartSearchButton?.Show();
        _multiplayerButton?.Show();
        _infoButton?.Show();
    }

    private void HideCategoryButtons()
    {
        _npcCategoryButton?.Hide();
        _favoriteCategoryButton?.Hide();
        _deathCategoryButton?.Hide();
        _playerCategoryButton?.Hide();
        _pylonCategoryButton?.Hide();
        _customPointCategoryButton?.Hide();
        _cleanMapButton?.Hide();
        _smartSearchButton?.Hide();
        _multiplayerButton?.Hide();
        _infoButton?.Hide();
    }

    private void OpenDeathDeleteConfirmation()
    {
        if (_deleteConfirmation is not null || _navigationPanel is null)
        {
            return;
        }

        _deleteConfirmation = new AtlasDeathDeleteConfirmation(
            () =>
            {
                _navigationPanel.DeleteDeathPoint();
                CloseDeleteConfirmation();
            },
            CloseDeleteConfirmation);
        Append(_deleteConfirmation);
    }

    private void CloseDeleteConfirmation()
    {
        _deleteConfirmation?.Remove();
        _deleteConfirmation = null;
    }

    private void OpenCustomPointEditor(AtlasCustomPointInfo? point)
    {
        OpenCustomPointEditor(point, point?.WorldPosition ?? Vector2.Zero);
    }

    private void OpenCustomPointEditor(AtlasCustomPointInfo? point, Vector2 worldPosition)
    {
        if (point is null && !AtlasCustomPointSystem.CanCreatePoint()
            || point is not null && !AtlasCustomPointSystem.CanEditPoint(point))
        {
            return;
        }

        CloseCustomPointEditor();
        _customPointEditor = new AtlasCustomPointEditor(
            point,
            worldPosition,
            Language.GetTextValue(
                "Mods.Atlas.UI.CustomPoints.DefaultName",
                AtlasCustomPointSystem.GetNextPointNumber()),
            CloseCustomPointEditor,
            () => _navigationPanel?.Refresh(force: true));
        Append(_customPointEditor);
    }

    private void CloseCustomPointEditor()
    {
        _customPointEditor?.Remove();
        _customPointEditor = null;
    }

    private void OpenRoleSelectionPanel(AtlasPlayerIdentity identity)
    {
        CloseRoleSelectionPanel();
        _roleSelectionPanel = new AtlasRoleSelectionPanel(
            identity,
            CloseRoleSelectionPanel,
            () => _navigationPanel?.Refresh(force: true));
        Append(_roleSelectionPanel);
    }

    private void CloseRoleSelectionPanel()
    {
        _roleSelectionPanel?.Remove();
        _roleSelectionPanel = null;
    }
}
#pragma warning restore CS8632
