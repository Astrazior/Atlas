#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Atlas.Systems;
using Atlas.UI.Controls;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Atlas.UI.Tooltips;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI.Panels;

public sealed class AtlasNavigationPanel : UIElement
{
    private const float ContentLeft = 26f;
    private const float HeaderIconLeft = 44f;
    private const float HeaderIconTop = 53f;
    private const float HeaderTextLeft = 68f;
    private const float HeaderTextTop = 44f;
    private const float ListTop = 78f;
    private const float SmartSearchInputTop = 82f;
    private const float SmartSearchInputHeight = 42f;
    private const float SmartSearchListTop = 134f;
    private const float ListRightInset = 34f;
    private const float ScrollbarRightInset = 32f;
    private const float EmptyTextTop = 125f;
    private const float ListBottomInset = 104f;
    private const float ToolPanelWidth = 144f;
    private const string RouteArrowTexturePath = "Atlas/Assets/UI/Frames/arrow";
    private const float RouteButtonBottomInset = 42f;
    private const float RouteButtonSize = 96f;
    private const float RouteArrowMaxWidth = 58f;
    private const float RouteArrowMaxHeight = 78f;

    private readonly UIList _entryList;
    private readonly UIScrollbar _scrollbar;
    private readonly AtlasTextInputBox _smartSearchInput;
    private readonly UIText _emptyText;
    private readonly Action _requestDeleteDeathPoint;
    private readonly Action<AtlasCustomPointInfo> _requestEditCustomPoint;
    private readonly Action<AtlasPlayerIdentity> _requestRoleSelection;
    private readonly List<int> _shownNpcIds = [];
    private readonly List<string> _shownPlayerPointKeys = [];
    private readonly Dictionary<string, AtlasPlayerPointRow> _playerPointRows = [];
    private readonly List<AtlasPylonInfo> _shownPylons = [];
    private readonly List<int> _shownSmartSearchKeys = [];
    private int _shownCustomPointsVersion = -1;
    private int _shownSmartSearchVersion = -1;
    private int _shownMultiplayerVersion = -1;
    private string _shownSmartSearchQuery = string.Empty;
    private bool _shownSmartSearchScanning;
    private bool _deathPointWasVisible;
    private bool _routeButtonWasHovered;

    public bool Visible { get; private set; }
    public AtlasMapCategory Category { get; private set; } = AtlasMapCategory.TownNpcs;

    public AtlasNavigationPanel(
        Action requestDeleteDeathPoint,
        Action<AtlasCustomPointInfo> requestEditCustomPoint,
        Action<AtlasPlayerIdentity> requestRoleSelection)
    {
        _requestDeleteDeathPoint = requestDeleteDeathPoint;
        _requestEditCustomPoint = requestEditCustomPoint;
        _requestRoleSelection = requestRoleSelection;
        SetPadding(14f);

        _entryList = new UIList
        {
            ListPadding = 7f
        };
        _entryList.Left.Set(ContentLeft, 0f);
        _entryList.Top.Set(ListTop, 0f);
        _entryList.Width.Set(-(ContentLeft + ListRightInset + ToolPanelWidth), 1f);
        _entryList.Height.Set(-ListBottomInset, 1f);
        Append(_entryList);

        _scrollbar = new AtlasScrollbar();
        _scrollbar.Left.Set(-(ScrollbarRightInset + ToolPanelWidth), 1f);
        _scrollbar.Top.Set(ListTop, 0f);
        _scrollbar.Width.Set(20f, 0f);
        _scrollbar.Height.Set(-ListBottomInset, 1f);
        Append(_scrollbar);
        _entryList.SetScrollbar(_scrollbar);

        _smartSearchInput = new AtlasTextInputBox(
            string.Empty,
            () => Language.GetTextValue("Mods.Atlas.UI.SmartSearch.Placeholder"));
        _smartSearchInput.Left.Set(ContentLeft, 0f);
        _smartSearchInput.Top.Set(SmartSearchInputTop, 0f);
        _smartSearchInput.Width.Set(-(ContentLeft + ListRightInset + ToolPanelWidth), 1f);
        _smartSearchInput.Height.Set(SmartSearchInputHeight, 0f);

        _emptyText = new UIText(string.Empty, 0.82f)
        {
            TextColor = AtlasTheme.EmptyText,
            TextOriginX = 0.5f
        };
        _emptyText.Left.Set(ContentLeft, 0f);
        _emptyText.Top.Set(EmptyTextTop, 0f);
        _emptyText.Width.Set(-(ContentLeft + ListRightInset + ToolPanelWidth), 1f);

        Refresh(force: true);
    }

    public void Show()
    {
        Visible = true;
    }

    public void Hide()
    {
        Visible = false;
    }

    public void Refresh(bool force = false)
    {
        ConfigureSmartSearchLayout(Category == AtlasMapCategory.SmartSearch);

        switch (Category)
        {
            case AtlasMapCategory.TownNpcs:
                RefreshNpcRows(force);
                break;

            case AtlasMapCategory.Favorites:
                RefreshFavorites();
                break;

            case AtlasMapCategory.DeathPoints:
                RefreshDeathPoint(force);
                break;

            case AtlasMapCategory.PlayerPoints:
                RefreshPlayerPoints(force);
                break;

            case AtlasMapCategory.Pylons:
                RefreshPylons(force);
                break;

            case AtlasMapCategory.CustomPoints:
                RefreshCustomPoints(force);
                break;

            case AtlasMapCategory.Multiplayer:
                RefreshMultiplayer(force);
                break;

            case AtlasMapCategory.SmartSearch:
                RefreshSmartSearch(force);
                break;

            default:
                Category = AtlasMapCategory.TownNpcs;
                RefreshNpcRows(force);
                break;
        }
    }

    public bool IsMouseOverPanel()
    {
        return Visible && ContainsPoint(Main.MouseScreen);
    }

    public void ShowDeathPoints()
    {
        Show();
        SelectCategory(AtlasMapCategory.DeathPoints);
    }

    public override void Update(GameTime gameTime)
    {
        if (!Visible)
        {
            return;
        }

        base.Update(gameTime);
        if (Category == AtlasMapCategory.SmartSearch)
        {
            RefreshSmartSearch();
        }

        if (!ContainsPoint(Main.MouseScreen))
        {
            _routeButtonWasHovered = false;
            return;
        }

        UpdateRouteButtonHover();
        TryHandleRouteButtonPressed();
        Main.LocalPlayer.mouseInterface = true;
        PlayerInput.LockVanillaMouseScroll("Atlas/NavigationPanel");
    }

    public override void LeftClick(UIMouseEvent evt)
    {
        base.LeftClick(evt);
        TryClearRouteFromPoint(evt.MousePosition);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        if (Visible)
        {
            base.Draw(spriteBatch);
        }
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        AtlasPanelRenderer.DrawBronzePanel(spriteBatch, bounds);

        var headerIconPosition = new Vector2(bounds.X + HeaderIconLeft, bounds.Y + HeaderIconTop);
        switch (Category)
        {
            case AtlasMapCategory.PlayerPoints:
                DrawPlayerHeadHeaderIcon(spriteBatch, headerIconPosition);
                break;
            case AtlasMapCategory.CustomPoints:
                DrawCustomPointHeaderIcon(spriteBatch, headerIconPosition);
                break;
            case AtlasMapCategory.Favorites:
                DrawFavoriteHeaderIcon(spriteBatch, headerIconPosition);
                break;
            case AtlasMapCategory.SmartSearch:
                DrawSmartSearchHeaderIcon(spriteBatch, headerIconPosition);
                break;
            case AtlasMapCategory.Multiplayer:
                DrawMultiplayerHeaderIcon(spriteBatch, headerIconPosition);
                break;
            case AtlasMapCategory.TownNpcs:
                DrawGuideHeaderIcon(spriteBatch, headerIconPosition);
                break;
            case AtlasMapCategory.DeathPoints:
            case AtlasMapCategory.Pylons:
            default:
                DrawItemHeaderIcon(spriteBatch, headerIconPosition, GetCategoryIconItemId());
                break;
        }

        Utils.DrawBorderString(
            spriteBatch,
            GetCategoryTitle(),
            new Vector2(bounds.X + HeaderTextLeft, bounds.Y + HeaderTextTop),
            AtlasTheme.PanelTitleText,
            0.82f);

        DrawRouteButton(spriteBatch, bounds);
    }

    private static void DrawRouteButton(SpriteBatch spriteBatch, Rectangle bounds)
    {
        var buttonBounds = GetRouteButtonBounds(bounds);
        var isHovered = buttonBounds.Contains(Main.MouseScreen.ToPoint());
        var texture = ModContent.Request<Texture2D>(RouteArrowTexturePath).Value;
        var color = GetRouteArrowColor(isHovered);
        var scale = MathF.Min(RouteArrowMaxWidth / texture.Width, RouteArrowMaxHeight / texture.Height);

        spriteBatch.Draw(
            texture,
            buttonBounds.Center.ToVector2(),
            null,
            color,
            0f,
            texture.Size() * 0.5f,
            scale * (isHovered ? 1.08f : 1f),
            SpriteEffects.None,
            0f);

        if (isHovered)
        {
            RequestRouteTooltip();
        }
    }

    private static Color GetRouteArrowColor(bool isHovered)
    {
        if (!AtlasNavigationTargetSystem.Active)
        {
            return new Color(12, 11, 10, isHovered ? 210 : 185);
        }

        return isHovered ? AtlasTheme.HighlightPulseInner : Color.White;
    }

    private static void RequestRouteTooltip()
    {
        if (!AtlasNavigationTargetSystem.Active)
        {
            AtlasRouteTooltip.RequestInactive();
            return;
        }

        var distanceText = Language.GetTextValue(
            "Mods.Atlas.UI.NavigationArrow.Distance",
            AtlasNavigationTargetSystem.GetDistanceTiles(Main.LocalPlayer.Center));

        AtlasRouteTooltip.RequestActive(
            AtlasNavigationTargetSystem.DisplayName,
            distanceText);
    }

    private void UpdateRouteButtonHover()
    {
        var hovered = GetRouteButtonBounds(GetDimensions().ToRectangle()).Contains(Main.MouseScreen.ToPoint());
        if (hovered && !_routeButtonWasHovered)
        {
            AtlasUISounds.PlayHover();
        }

        _routeButtonWasHovered = hovered;
    }

    private void TryHandleRouteButtonPressed()
    {
        if (!Main.mouseLeft)
        {
            return;
        }

        TryClearRouteFromPoint(Main.MouseScreen);
    }

    private void TryClearRouteFromPoint(Vector2 point)
    {
        if (!AtlasNavigationTargetSystem.Active
            || !GetRouteButtonBounds(GetDimensions().ToRectangle()).Contains(point.ToPoint()))
        {
            return;
        }

        AtlasNavigationTargetSystem.Clear();
        AtlasUISounds.PlayButtonClick();
    }

    private static Rectangle GetRouteButtonBounds(Rectangle bounds)
    {
        return new Rectangle(
            (int)(bounds.Right - ToolPanelWidth + (ToolPanelWidth - RouteButtonSize) * 0.5f),
            (int)(bounds.Bottom - RouteButtonBottomInset - RouteButtonSize),
            (int)RouteButtonSize,
            (int)RouteButtonSize);
    }

    private static void DrawGuideHeaderIcon(SpriteBatch spriteBatch, Vector2 position)
    {
        var head = TextureAssets.NpcHead[NPCHeadID.Guide].Value;
        var scale = MathF.Min(30f / head.Width, 30f / head.Height);

        spriteBatch.Draw(
            head,
            position,
            null,
            Color.White,
            0f,
            head.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawItemHeaderIcon(SpriteBatch spriteBatch, Vector2 position, int itemId)
    {
        Main.instance.LoadItem(itemId);
        var headerIcon = TextureAssets.Item[itemId].Value;
        var iconScale = MathF.Min(30f / headerIcon.Width, 30f / headerIcon.Height);
        spriteBatch.Draw(
            headerIcon,
            position,
            null,
            Color.White,
            0f,
            headerIcon.Size() * 0.5f,
            iconScale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawPlayerHeadHeaderIcon(SpriteBatch spriteBatch, Vector2 position)
    {
        if (AtlasPlayerHeadRenderer.TryDraw(position, 1f))
        {
            return;
        }

        DrawItemHeaderIcon(spriteBatch, position, ItemID.GPS);
    }

    private static void DrawCustomPointHeaderIcon(SpriteBatch spriteBatch, Vector2 position)
    {
        AtlasCustomMarkerIconRenderer.Draw(
            spriteBatch,
            AtlasCustomMarkerIconCatalog.CategoryIconKey,
            position,
            34f);
    }

    private static void DrawFavoriteHeaderIcon(SpriteBatch spriteBatch, Vector2 position)
    {
        const string texturePath = "Images/UI/Bestiary/Icon_Rank_Light";
        var icon = Main.Assets.Request<Texture2D>(texturePath).Value;
        var scale = MathF.Min(32f / icon.Width, 32f / icon.Height);

        spriteBatch.Draw(
            icon,
            position,
            null,
            Color.White,
            0f,
            icon.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawSmartSearchHeaderIcon(SpriteBatch spriteBatch, Vector2 position)
    {
        const string texturePath = "Atlas/Assets/UI/Buttons/smart_search";
        var icon = ModContent.Request<Texture2D>(texturePath).Value;
        var scale = MathF.Min(34f / icon.Width, 34f / icon.Height);

        spriteBatch.Draw(
            icon,
            position,
            null,
            Color.White,
            0f,
            icon.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    private static void DrawMultiplayerHeaderIcon(SpriteBatch spriteBatch, Vector2 position)
    {
        const string texturePath = "Atlas/Assets/UI/Buttons/multiplayer";
        var icon = ModContent.Request<Texture2D>(texturePath).Value;
        var scale = MathF.Min(34f / icon.Width, 34f / icon.Height);

        spriteBatch.Draw(
            icon,
            position,
            null,
            Color.White,
            0f,
            icon.Size() * 0.5f,
            scale,
            SpriteEffects.None,
            0f);
    }

    public void SelectCategory(AtlasMapCategory category)
    {
        if (Category == category)
        {
            return;
        }

        Category = category;
        Refresh(force: true);
    }

    private void RefreshNpcRows(bool force)
    {
        var npcIds = Main.npc
            .Where(static npc => npc is { active: true, isLikeATownNPC: true })
            .OrderBy(static npc => npc.FullName, StringComparer.CurrentCultureIgnoreCase)
            .Select(static npc => npc.whoAmI)
            .ToList();

        if (!force && npcIds.SequenceEqual(_shownNpcIds))
        {
            return;
        }

        _shownNpcIds.Clear();
        _shownNpcIds.AddRange(npcIds);
        _entryList.Clear();
        _emptyText.Remove();

        if (npcIds.Count == 0)
        {
            ShowEmpty("Mods.Atlas.UI.NoTownNpcs");
            return;
        }

        foreach (var npcId in npcIds)
        {
            _entryList.Add(new AtlasNpcRow(npcId));
        }
    }

    private void RefreshFavorites()
    {
        _entryList.Clear();
        _emptyText.Remove();

        var shown = 0;
        foreach (var favorite in AtlasFavoriteSystem.GetFavorites())
        {
            if (TryAddFavoriteRow(favorite))
            {
                shown++;
                continue;
            }

            _entryList.Add(new AtlasUnavailableFavoriteRow(favorite.Target));
            shown++;
        }

        if (shown == 0)
        {
            ShowEmpty("Mods.Atlas.UI.Favorites.Empty");
        }
    }

    private bool TryAddFavoriteRow(AtlasFavoriteEntry favorite)
    {
        switch (favorite.Target.Kind)
        {
            case AtlasFavoriteTargetKind.TownNpc:
                if (!TryResolveFavoriteNpc(favorite.Target.Key, out var npcId)) return false;
                _entryList.Add(new AtlasNpcRow(npcId));
                return true;

            case AtlasFavoriteTargetKind.PlayerPoint:
                if (!TryResolveFavoritePlayerPoint(favorite.Target.Key, out var playerPoint)) return false;
                _entryList.Add(new AtlasPlayerPointRow(playerPoint));
                return true;

            case AtlasFavoriteTargetKind.Pylon:
                if (!TryResolveFavoritePylon(favorite.Target.Key, out var pylon)) return false;
                _entryList.Add(new AtlasPylonRow(pylon));
                return true;

            case AtlasFavoriteTargetKind.CustomPoint:
                if (!TryResolveFavoriteCustomPoint(favorite.Target.Key, out var customPoint)
                    || customPoint is null) return false;
                _entryList.Add(new AtlasCustomPointRow(customPoint, _requestEditCustomPoint));
                return true;

            case AtlasFavoriteTargetKind.DeathPoint:
                if (!Main.LocalPlayer.showLastDeath) return false;
                _entryList.Add(new AtlasDeathPointRow(_requestDeleteDeathPoint));
                return true;

            default:
                return false;
        }
    }

    private static bool TryResolveFavoriteNpc(string key, out int npcId)
    {
        npcId = -1;
        if (!int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var npcType))
        {
            return false;
        }

        for (var index = 0; index < Main.maxNPCs; index++)
        {
            var npc = Main.npc[index];
            if (npc is not { active: true, isLikeATownNPC: true } || npc.type != npcType)
            {
                continue;
            }

            npcId = npc.whoAmI;
            return true;
        }

        return false;
    }

    private static bool TryResolveFavoritePlayerPoint(string key, out AtlasPlayerPointInfo point)
    {
        if (!Enum.TryParse(key, out AtlasPlayerPointKind kind))
        {
            point = default;
            return false;
        }

        foreach (var playerPoint in AtlasPlayerPointResolver.Resolve()
                     .Where(playerPoint => playerPoint.Kind == kind && playerPoint.FavoriteAllowed))
        {
            point = playerPoint;
            return true;
        }

        point = default;
        return false;
    }

    private static bool TryResolveFavoritePylon(string key, out AtlasPylonInfo pylon)
    {
        var parts = key.Split(':');
        if (parts.Length != 3
            || !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out var pylonType)
            || !short.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var tileX)
            || !short.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var tileY))
        {
            pylon = default;
            return false;
        }

        foreach (var candidate in AtlasPylonResolver.Resolve().Where(candidate => (int)candidate.PylonType == pylonType
                     && candidate.TilePosition.X == tileX
                     && candidate.TilePosition.Y == tileY))
        {
            pylon = candidate;
            return true;
        }

        pylon = default;
        return false;
    }

    private static bool TryResolveFavoriteCustomPoint(string key, out AtlasCustomPointInfo? point)
    {
        if (!int.TryParse(key, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
        {
            point = null;
            return false;
        }

        foreach (var customPoint in AtlasCustomPointSystem.GetVisiblePoints().Where(customPoint => customPoint.Id == id))
        {
            point = customPoint;
            return true;
        }

        point = null;
        return false;
    }

    private void RefreshDeathPoint(bool force)
    {
        var visible = Main.LocalPlayer.showLastDeath;
        if (!force && visible == _deathPointWasVisible)
        {
            return;
        }

        _deathPointWasVisible = visible;
        _entryList.Clear();
        _emptyText.Remove();

        if (!visible)
        {
            ShowEmpty("Mods.Atlas.UI.DeathPoints.Empty");
            return;
        }

        _entryList.Add(new AtlasDeathPointRow(_requestDeleteDeathPoint));
    }

    private void RefreshPlayerPoints(bool force)
    {
        var playerPoints = AtlasPlayerPointResolver.Resolve();
        var otherPlayers = AtlasPlayerPointResolver.ResolveOtherPlayers();
        var points = new List<AtlasPlayerPointInfo>(playerPoints);
        points.AddRange(otherPlayers);
        var pointKeys = points
            .Select(GetPlayerPointKey)
            .ToList();

        if (!force && pointKeys.SequenceEqual(_shownPlayerPointKeys))
        {
            UpdatePlayerPointRows(points);
            return;
        }

        _shownPlayerPointKeys.Clear();
        _shownPlayerPointKeys.AddRange(pointKeys);
        _playerPointRows.Clear();
        _entryList.Clear();
        _emptyText.Remove();

        switch (playerPoints.Count)
        {
            case 0 when otherPlayers.Count == 0:
                ShowEmpty("Mods.Atlas.UI.PlayerPoints.Empty");
                return;
            case > 0:
                _entryList.Add(new AtlasCustomPointSectionHeader(
                    () => Language.GetTextValue("Mods.Atlas.UI.PlayerPoints.PointsSection")));
                AddPlayerPointRows(playerPoints);
                break;
        }

        if (otherPlayers.Count == 0)
        {
            return;
        }

        _entryList.Add(new AtlasCustomPointSectionHeader(
            () => Language.GetTextValue("Mods.Atlas.UI.PlayerPoints.OtherPlayersSection")));
        AddPlayerPointRows(otherPlayers);
    }

    private void AddPlayerPointRows(List<AtlasPlayerPointInfo> points)
    {
        foreach (var point in points)
        {
            var row = new AtlasPlayerPointRow(point);
            _playerPointRows[GetPlayerPointKey(point)] = row;
            _entryList.Add(row);
        }
    }

    private void UpdatePlayerPointRows(List<AtlasPlayerPointInfo> points)
    {
        foreach (var point in points)
        {
            if (_playerPointRows.TryGetValue(GetPlayerPointKey(point), out var row))
            {
                row.SetInfo(point);
            }
        }
    }

    private static string GetPlayerPointKey(AtlasPlayerPointInfo point)
    {
        return $"{point.Kind}:{point.PlayerSlot}";
    }

    private void RefreshPylons(bool force)
    {
        var pylons = AtlasPylonResolver.Resolve();

        if (!force && pylons.SequenceEqual(_shownPylons))
        {
            return;
        }

        _shownPylons.Clear();
        _shownPylons.AddRange(pylons);
        _entryList.Clear();
        _emptyText.Remove();

        if (pylons.Count == 0)
        {
            ShowEmpty("Mods.Atlas.UI.Pylons.Empty");
            return;
        }

        foreach (var pylon in pylons)
        {
            _entryList.Add(new AtlasPylonRow(pylon));
        }
    }

    private void RefreshCustomPoints(bool force)
    {
        var version = AtlasCustomPointSystem.Version;
        if (!force && version == _shownCustomPointsVersion)
        {
            return;
        }

        _shownCustomPointsVersion = version;
        _entryList.Clear();
        _emptyText.Remove();

        var active = AtlasCustomPointResolver.ResolveActive();
        var hidden = AtlasCustomPointResolver.ResolveHidden();
        switch (active.Count)
        {
            case 0 when hidden.Count == 0:
                ShowEmpty("Mods.Atlas.UI.CustomPoints.Empty");
                return;
            case > 0:
            {
                _entryList.Add(new AtlasCustomPointSectionHeader(
                    () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.ActiveSection")));
                foreach (var point in active)
                {
                    _entryList.Add(new AtlasCustomPointRow(point, _requestEditCustomPoint));
                }

                break;
            }
        }

        if (hidden.Count == 0)
        {
            return;
        }

        _entryList.Add(new AtlasCustomPointSectionHeader(
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.HiddenSection")));
        foreach (var point in hidden)
        {
            _entryList.Add(new AtlasCustomPointRow(point, _requestEditCustomPoint));
        }
    }

    private void RefreshMultiplayer(bool force)
    {
        var version = AtlasMultiplayerSystem.Version;
        if (!force && version == _shownMultiplayerVersion)
        {
            return;
        }

        _shownMultiplayerVersion = version;
        _entryList.Clear();
        _emptyText.Remove();

        _entryList.Add(new AtlasCustomPointSectionHeader(
            () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.PersonalSettings")));
        _entryList.Add(new AtlasMultiplayerSettingRow(
            () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.ShowMarkerOwners"),
            () => AtlasMultiplayerSystem.ShowMarkerOwners,
            () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.Enabled"),
            () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.Disabled"),
            AtlasMultiplayerSystem.ToggleShowMarkerOwners));
        _entryList.Add(new AtlasMultiplayerSettingRow(
            () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.ShowOtherMarkers"),
            () => AtlasMultiplayerSystem.ShowOtherPlayersMarkers,
            () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.Enabled"),
            () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.Disabled"),
            AtlasMultiplayerSystem.ToggleShowOtherPlayersMarkers));

        if (!AtlasMultiplayerSystem.LocalPlayerIsHost)
        {
            _entryList.Add(new AtlasCustomPointSectionHeader(
                () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.HostOnly")));
            return;
        }

        _entryList.Add(new AtlasCustomPointSectionHeader(
            () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.HostPermissions")));

        foreach (var identity in AtlasMultiplayerSystem.GetActivePlayerIdentities())
        {
            _entryList.Add(new AtlasMultiplayerPermissionRow(identity, _requestRoleSelection));
        }
    }

    private void RefreshSmartSearch(bool force = false)
    {
        AtlasSmartSearchSystem.EnsureStarted();
        AtlasSmartSearchSystem.UpdateScan();

        var query = _smartSearchInput.Text.Trim();
        var results = AtlasSmartSearchSystem.Resolve(query);
        var searchKeys = results
            .Select(static result => result.SearchKey)
            .ToList();

        if (!force
            && _shownSmartSearchVersion == AtlasSmartSearchSystem.Version
            && _shownSmartSearchScanning == AtlasSmartSearchSystem.IsScanning
            && string.Equals(_shownSmartSearchQuery, query, StringComparison.Ordinal)
            && searchKeys.SequenceEqual(_shownSmartSearchKeys))
        {
            return;
        }

        _shownSmartSearchVersion = AtlasSmartSearchSystem.Version;
        _shownSmartSearchScanning = AtlasSmartSearchSystem.IsScanning;
        _shownSmartSearchQuery = query;
        _shownSmartSearchKeys.Clear();
        _shownSmartSearchKeys.AddRange(searchKeys);
        _entryList.Clear();
        _emptyText.Remove();

        if (results.Count == 0)
        {
            ShowEmpty(AtlasSmartSearchSystem.IsScanning
                ? "Mods.Atlas.UI.SmartSearch.Scanning"
                : "Mods.Atlas.UI.SmartSearch.Empty");
            return;
        }

        foreach (var result in results)
        {
            _entryList.Add(new AtlasSmartSearchTileRow(result));
        }
    }

    private void ConfigureSmartSearchLayout(bool smartSearchVisible)
    {
        var listTop = smartSearchVisible ? SmartSearchListTop : ListTop;
        _entryList.Top.Set(listTop, 0f);
        _entryList.Height.Set(-(ListBottomInset + listTop - ListTop), 1f);
        _scrollbar.Top.Set(listTop, 0f);
        _scrollbar.Height.Set(-(ListBottomInset + listTop - ListTop), 1f);

        if (smartSearchVisible)
        {
            if (_smartSearchInput.Parent is null)
            {
                Append(_smartSearchInput);
            }

            return;
        }

        _smartSearchInput.Remove();
    }

    private void ShowEmpty(string localizationKey)
    {
        _emptyText.SetText(Language.GetTextValue(localizationKey));
        if (_emptyText.Parent is null)
        {
            Append(_emptyText);
        }
    }

    public void DeleteDeathPoint()
    {
        var player = Main.LocalPlayer;
        player.showLastDeath = false;
        player.lastDeathPostion = Vector2.Zero;
        player.lastDeathTime = default;
        AtlasUISounds.PlayMarkerDelete();
        RefreshDeathPoint(force: true);
    }

    private string GetCategoryTitle()
    {
        return Category switch
        {
            AtlasMapCategory.TownNpcs => Language.GetTextValue("Mods.Atlas.UI.TownNpcs"),
            AtlasMapCategory.Favorites => Language.GetTextValue("Mods.Atlas.UI.Favorites.Title"),
            AtlasMapCategory.DeathPoints => Language.GetTextValue("Mods.Atlas.UI.DeathPoints.Title"),
            AtlasMapCategory.PlayerPoints => Language.GetTextValue("Mods.Atlas.UI.PlayerPoints.Title"),
            AtlasMapCategory.Pylons => Language.GetTextValue("Mods.Atlas.UI.Pylons.Title"),
            AtlasMapCategory.CustomPoints => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.Title"),
            AtlasMapCategory.Multiplayer => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.Title"),
            AtlasMapCategory.SmartSearch => Language.GetTextValue("Mods.Atlas.UI.SmartSearch.Title"),
            _ => string.Empty
        };
    }

    private int GetCategoryIconItemId()
    {
        return Category switch
        {
            AtlasMapCategory.DeathPoints => ItemID.Tombstone,
            AtlasMapCategory.PlayerPoints => ItemID.GPS,
            AtlasMapCategory.Pylons => ItemID.TeleportationPylonPurity,
            _ => ItemID.Compass
        };
    }
}
#pragma warning restore CS8632
