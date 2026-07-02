#pragma warning disable CS8632 // tModLoader's in-game compiler does not honor the project nullable context.

using System;
using System.Collections.Generic;
using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Atlas.Systems;
using Atlas.UI.Controls;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Atlas.UI.Panels;

public sealed class AtlasCustomPointEditor : UIElement
{
    private const float ContentLeft = 32f;
    private const float LabelTopOffset = 6f;
    private const float NameInputTop = 76f;
    private const float IconGridTop = 150f;
    private const float HiddenToggleTop = 354f;
    private const float IconPageButtonTop = 362f;
    private const float IconPagePreviousButtonLeft = 154f;
    private const float IconPageNextButtonLeft = 202f;
    private const float ActionButtonTop = 414f;
    private const float ContentRightInset = 28f;
    private const float PanelWidth = 384f;
    private const float PanelHeight = 480f;
    private const float ButtonSize = 44f;
    private const float IconPageButtonSize = 28f;
    private const float MarkerIconButtonSize = 30f;
    private const float MarkerIconColumnSpacing = 32f;
    private const float MarkerIconRowSpacing = 32f;
    private const int MarkerIconGridColumns = 10;
    private const float SharedToggleLeft = PanelWidth - ContentRightInset - ButtonSize;
    private const float SoloSaveButtonLeft = -ButtonSize * 0.5f;
    private const float PairedSaveButtonLeft = -57f;
    private const float PairedDeleteButtonLeft = 13f;
    private const float ConfirmDeleteButtonTop = (PanelHeight - ButtonSize) * 0.5f;

    private readonly AtlasTextInputBox _nameInput;
    private readonly AtlasToggleBox _hiddenToggle;
    private readonly AtlasToggleBox _sharedToggle;
    private readonly AtlasImageButton _saveButton;
    private readonly AtlasImageButton? _deleteButton;
    private readonly List<UIElement> _editControls = [];
    private readonly List<UIElement> _iconButtons = [];
    private readonly Action _close;
    private readonly Action _changed;
    private readonly string _defaultName;
    private readonly int? _pointId;
    private readonly Vector2 _worldPosition;
    private string _selectedIconKey;
    private int _iconPageIndex;
    private bool _confirmDelete;

    public AtlasCustomPointEditor(
        AtlasCustomPointInfo? point,
        Vector2 worldPosition,
        string defaultName,
        Action close,
        Action changed)
    {
        _pointId = point?.Id;
        _worldPosition = point?.WorldPosition ?? worldPosition;
        _selectedIconKey = point?.IconKey ?? AtlasCustomMarkerIconCatalog.DefaultIconKey;
        _iconPageIndex = point is null
            ? 0
            : AtlasCustomMarkerIconCatalog.GetPageIndex(_selectedIconKey);
        _defaultName = defaultName;
        _close = close;
        _changed = changed;

        Width.Set(PanelWidth, 0f);
        Height.Set(PanelHeight, 0f);
        HAlign = 0.5f;
        VAlign = 0.5f;

        _nameInput = new AtlasTextInputBox(
            point?.Name ?? defaultName,
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.NamePlaceholder"));
        _nameInput.Left.Set(ContentLeft, 0f);
        _nameInput.Top.Set(NameInputTop, 0f);
        _nameInput.Width.Set(-(ContentLeft + ContentRightInset), 1f);
        _nameInput.Height.Set(38f, 0f);
        Append(_nameInput);
        _editControls.Add(_nameInput);

        var previousIconPageButton = new AtlasImageButton(
            "Atlas/Assets/UI/Buttons/left",
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.PreviousIconPage"),
            ShowPreviousIconPage);
        previousIconPageButton.Left.Set(IconPagePreviousButtonLeft, 0f);
        previousIconPageButton.Top.Set(IconPageButtonTop, 0f);
        previousIconPageButton.Width.Set(IconPageButtonSize, 0f);
        previousIconPageButton.Height.Set(IconPageButtonSize, 0f);
        Append(previousIconPageButton);
        _editControls.Add(previousIconPageButton);

        var nextIconPageButton = new AtlasImageButton(
            "Atlas/Assets/UI/Buttons/right",
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.NextIconPage"),
            ShowNextIconPage);
        nextIconPageButton.Left.Set(IconPageNextButtonLeft, 0f);
        nextIconPageButton.Top.Set(IconPageButtonTop, 0f);
        nextIconPageButton.Width.Set(IconPageButtonSize, 0f);
        nextIconPageButton.Height.Set(IconPageButtonSize, 0f);
        Append(nextIconPageButton);
        _editControls.Add(nextIconPageButton);

        RebuildIconButtons();

        _hiddenToggle = new AtlasToggleBox(
            point?.Hidden ?? false,
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.ShowToggle"),
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.HiddenToggle"));
        _hiddenToggle.Left.Set(ContentLeft, 0f);
        _hiddenToggle.Top.Set(HiddenToggleTop, 0f);
        _hiddenToggle.Width.Set(44f, 0f);
        _hiddenToggle.Height.Set(44f, 0f);
        Append(_hiddenToggle);
        _editControls.Add(_hiddenToggle);

        _sharedToggle = new AtlasToggleBox(
            point?.Shared ?? false,
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.PrivateToggle"),
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.SharedToggle"),
            "Atlas/Assets/UI/Buttons/locked",
            "Atlas/Assets/UI/Buttons/unlocked");
        _sharedToggle.Left.Set(SharedToggleLeft, 0f);
        _sharedToggle.Top.Set(HiddenToggleTop, 0f);
        _sharedToggle.Width.Set(44f, 0f);
        _sharedToggle.Height.Set(44f, 0f);
        Append(_sharedToggle);
        _editControls.Add(_sharedToggle);

        _saveButton = new AtlasImageButton(
            "Atlas/Assets/UI/Buttons/save",
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.Save"),
            Save,
            playClickSound: false);
        _saveButton.Left.Set(point is null ? SoloSaveButtonLeft : PairedSaveButtonLeft, 0.5f);
        _saveButton.Top.Set(ActionButtonTop, 0f);
        _saveButton.Width.Set(ButtonSize, 0f);
        _saveButton.Height.Set(ButtonSize, 0f);
        Append(_saveButton);

        var cancelButton = new AtlasImageButton(
            "Atlas/Assets/UI/Buttons/cancel",
            () => Language.GetTextValue(_confirmDelete
                ? "Mods.Atlas.UI.CustomPoints.CancelDelete"
                : "Mods.Atlas.UI.CustomPoints.Cancel"),
            Cancel);
        cancelButton.Left.Set(-56f, 1f);
        cancelButton.Top.Set(11f, 0f);
        cancelButton.Width.Set(ButtonSize, 0f);
        cancelButton.Height.Set(ButtonSize, 0f);
        Append(cancelButton);

        if (point is null)
        {
            return;
        }

        _deleteButton = new AtlasImageButton(
            "Atlas/Assets/UI/Buttons/delete",
            () => Language.GetTextValue(_confirmDelete
                ? "Mods.Atlas.UI.CustomPoints.ConfirmDelete"
                : "Mods.Atlas.UI.CustomPoints.Delete"),
            Delete);
        _deleteButton.Left.Set(PairedDeleteButtonLeft, 0.5f);
        _deleteButton.Top.Set(ActionButtonTop, 0f);
        _deleteButton.Width.Set(ButtonSize, 0f);
        _deleteButton.Height.Set(ButtonSize, 0f);
        Append(_deleteButton);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        Main.LocalPlayer.mouseInterface = true;
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        AtlasPanelRenderer.DrawParchmentTooltip(spriteBatch, bounds);

        DrawCenteredText(
            spriteBatch,
            Language.GetTextValue(_pointId.HasValue
                ? "Mods.Atlas.UI.CustomPoints.EditTitle"
                : "Mods.Atlas.UI.CustomPoints.CreateTitle"),
            bounds.Center.X,
            bounds.Y + 17f,
            AtlasTheme.InkDialogTitle,
            0.78f);

        if (_confirmDelete)
        {
            DrawCenteredText(
                spriteBatch,
                Language.GetTextValue("Mods.Atlas.UI.CustomPoints.DeleteWarning"),
                bounds.Center.X,
                bounds.Y + 48f,
                AtlasTheme.InkDialogText,
                0.62f);
            return;
        }

        DrawText(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.CustomPoints.NameLabel"),
            new Vector2(bounds.X + ContentLeft, bounds.Y + 49f + LabelTopOffset),
            AtlasTheme.InkDialogText,
            0.68f);

        DrawText(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.CustomPoints.IconLabel"),
            new Vector2(bounds.X + ContentLeft, bounds.Y + 121f + LabelTopOffset),
            AtlasTheme.InkDialogText,
            0.68f);

        DrawCenteredText(
            spriteBatch,
            Language.GetTextValue(AtlasCustomMarkerIconCatalog.GetPage(_iconPageIndex).TitleKey),
            bounds.Center.X,
            bounds.Y + 125f,
            AtlasTheme.InkDialogTitle,
            0.62f);
    }

    private void Save()
    {
        if (_confirmDelete)
        {
            return;
        }

        var isNewPoint = !_pointId.HasValue;

        if (_pointId.HasValue)
        {
            if (!AtlasCustomPointSystem.RequestUpdatePoint(
                _pointId.Value,
                ResolveName(),
                _selectedIconKey,
                _hiddenToggle.Value,
                _sharedToggle.Value))
            {
                return;
            }
        }
        else
        {
            if (!AtlasCustomPointSystem.CanCreatePoint())
            {
                return;
            }

            AtlasCustomPointSystem.RequestAddPoint(
                ResolveName(),
                _worldPosition,
                _selectedIconKey,
                _hiddenToggle.Value,
                _sharedToggle.Value);
        }

        if (isNewPoint)
        {
            AtlasUISounds.PlayMarkerCreate();
        }
        else
        {
            AtlasUISounds.PlayButtonClick();
        }

        _changed();
        _close();
    }

    private void Cancel()
    {
        if (_confirmDelete)
        {
            _confirmDelete = false;
            SetEditControlsVisible(true);
            _deleteButton?.Left.Set(PairedDeleteButtonLeft, 0.5f);
            _deleteButton?.Top.Set(ActionButtonTop, 0f);
            _deleteButton?.Recalculate();
            if (_saveButton.Parent is null)
            {
                Append(_saveButton);
            }

            return;
        }

        _close();
    }

    private void Delete()
    {
        if (!_pointId.HasValue)
        {
            return;
        }

        if (!_confirmDelete)
        {
            _confirmDelete = true;
            SetEditControlsVisible(false);
            _saveButton.Remove();
            _deleteButton?.Left.Set(SoloSaveButtonLeft, 0.5f);
            _deleteButton?.Top.Set(ConfirmDeleteButtonTop, 0f);
            _deleteButton?.Recalculate();
            AtlasUISounds.PlayButtonClick();
            return;
        }

        if (!AtlasCustomPointSystem.RequestRemovePoint(_pointId.Value))
        {
            return;
        }

        AtlasUISounds.PlayMarkerDelete();
        _changed();
        _close();
    }

    private void ShowPreviousIconPage()
    {
        _iconPageIndex = (_iconPageIndex + AtlasCustomMarkerIconCatalog.Pages.Length - 1)
            % AtlasCustomMarkerIconCatalog.Pages.Length;
        RebuildIconButtons();
    }

    private void ShowNextIconPage()
    {
        _iconPageIndex = (_iconPageIndex + 1) % AtlasCustomMarkerIconCatalog.Pages.Length;
        RebuildIconButtons();
    }

    private void RebuildIconButtons()
    {
        foreach (var iconButton in _iconButtons)
        {
            iconButton.Remove();
            _editControls.Remove(iconButton);
        }

        _iconButtons.Clear();

        var page = AtlasCustomMarkerIconCatalog.GetPage(_iconPageIndex);
        for (var i = 0; i < page.Icons.Length; i++)
        {
            var icon = page.Icons[i];
            var row = i / MarkerIconGridColumns;
            var iconButton = new AtlasMarkerIconButton(
                icon.Key,
                () => _selectedIconKey,
                key => _selectedIconKey = key);
            iconButton.Left.Set(ContentLeft + i % MarkerIconGridColumns * MarkerIconColumnSpacing, 0f);
            iconButton.Top.Set(IconGridTop + row * MarkerIconRowSpacing, 0f);
            iconButton.Width.Set(MarkerIconButtonSize, 0f);
            iconButton.Height.Set(MarkerIconButtonSize, 0f);
            Append(iconButton);
            _editControls.Add(iconButton);
            _iconButtons.Add(iconButton);
        }
    }

    private string ResolveName()
    {
        var name = _nameInput.Text.Trim();
        return name.Length == 0 ? _defaultName : name;
    }

    private void SetEditControlsVisible(bool visible)
    {
        foreach (var control in _editControls)
        {
            if (visible)
            {
                if (control.Parent is null)
                {
                    Append(control);
                }
            }
            else
            {
                control.Remove();
            }
        }
    }

    private static void DrawCenteredText(
        SpriteBatch spriteBatch,
        string text,
        float centerX,
        float top,
        Color color,
        float scale)
    {
        var font = FontAssets.MouseText.Value;
        var y = top;

        foreach (var line in text.Replace("\r", string.Empty).Split('\n'))
        {
            var size = font.MeasureString(line) * scale;
            ChatManager.DrawColorCodedString(
                spriteBatch,
                font,
                line,
                new Vector2(centerX - size.X * 0.5f, y),
                color,
                0f,
                Vector2.Zero,
                new Vector2(scale),
                -1f,
                true);
            y += font.LineSpacing * scale;
        }
    }

    private static void DrawText(
        SpriteBatch spriteBatch,
        string text,
        Vector2 position,
        Color color,
        float scale)
    {
        ChatManager.DrawColorCodedString(
            spriteBatch,
            FontAssets.MouseText.Value,
            text,
            position,
            color,
            0f,
            Vector2.Zero,
            new Vector2(scale),
            -1f,
            true);
    }
}
#pragma warning restore CS8632
