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
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Atlas.UI.Panels;

public sealed class AtlasCustomPointEditor : UIElement
{
    private static readonly Color[] Palette =
    [
        new(255, 202, 55),
        new(105, 211, 255),
        new(124, 231, 132),
        new(255, 116, 105),
        new(211, 139, 255),
        new(255, 161, 79),
        new(240, 240, 240),
        new(92, 160, 255)
    ];

    private readonly AtlasTextInputBox _nameInput;
    private readonly AtlasToggleBox _hiddenToggle;
    private readonly AtlasBareIconButton _saveButton;
    private readonly AtlasBareIconButton _cancelButton;
    private readonly AtlasBareIconButton? _deleteButton;
    private readonly List<UIElement> _editControls = [];
    private readonly Action _close;
    private readonly Action _changed;
    private readonly string _defaultName;
    private readonly int? _pointId;
    private readonly Vector2 _worldPosition;
    private string _selectedIconKey;
    private Color _selectedColor;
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
        _selectedColor = point?.Color ?? Palette[0];
        _defaultName = defaultName;
        _close = close;
        _changed = changed;

        Width.Set(330f, 0f);
        Height.Set(point is null ? 404f : 444f, 0f);
        HAlign = 0.5f;
        VAlign = 0.5f;

        _nameInput = new AtlasTextInputBox(
            point?.Name ?? defaultName,
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.NamePlaceholder"));
        _nameInput.Left.Set(22f, 0f);
        _nameInput.Top.Set(70f, 0f);
        _nameInput.Width.Set(-44f, 1f);
        _nameInput.Height.Set(38f, 0f);
        Append(_nameInput);
        _editControls.Add(_nameInput);

        for (var i = 0; i < AtlasCustomMarkerIconCatalog.Icons.Length; i++)
        {
            var icon = AtlasCustomMarkerIconCatalog.Icons[i];
            var iconButton = new AtlasMarkerIconButton(
                icon.Key,
                () => _selectedIconKey,
                key => _selectedIconKey = key);
            iconButton.Left.Set(22f + i % 7 * 40f, 0f);
            iconButton.Top.Set(141f + i / 7 * 38f, 0f);
            iconButton.Width.Set(32f, 0f);
            iconButton.Height.Set(32f, 0f);
            Append(iconButton);
            _editControls.Add(iconButton);
        }

        for (var i = 0; i < Palette.Length; i++)
        {
            var swatch = new AtlasColorSwatchButton(Palette[i], () => _selectedColor, color => _selectedColor = color);
            swatch.Left.Set(22f + i % 4 * 38f, 0f);
            swatch.Top.Set(294f + i / 4 * 34f, 0f);
            swatch.Width.Set(30f, 0f);
            swatch.Height.Set(30f, 0f);
            Append(swatch);
            _editControls.Add(swatch);
        }

        _hiddenToggle = new AtlasToggleBox(
            point?.Hidden ?? false,
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.HiddenToggle"));
        _hiddenToggle.Left.Set(184f, 0f);
        _hiddenToggle.Top.Set(295f, 0f);
        _hiddenToggle.Width.Set(120f, 0f);
        _hiddenToggle.Height.Set(30f, 0f);
        Append(_hiddenToggle);
        _editControls.Add(_hiddenToggle);

        Main.instance.LoadItem(ItemID.GoldCoin);
        _saveButton = new AtlasBareIconButton(
            () => TextureAssets.Item[ItemID.GoldCoin].Value,
            () => Language.GetTextValue("Mods.Atlas.UI.CustomPoints.Save"),
            Save);
        _saveButton.Left.Set(-52f, 0.5f);
        _saveButton.Top.Set(-45f, 1f);
        _saveButton.Width.Set(34f, 0f);
        _saveButton.Height.Set(34f, 0f);
        Append(_saveButton);

        _cancelButton = new AtlasBareIconButton(
            () => Main.Assets.Request<Texture2D>("Images/UI/SearchCancel").Value,
            () => Language.GetTextValue(_confirmDelete
                ? "Mods.Atlas.UI.CustomPoints.CancelDelete"
                : "Mods.Atlas.UI.CustomPoints.Cancel"),
            Cancel,
            AtlasTheme.DangerIcon);
        _cancelButton.Left.Set(18f, 0.5f);
        _cancelButton.Top.Set(-44f, 1f);
        _cancelButton.Width.Set(32f, 0f);
        _cancelButton.Height.Set(32f, 0f);
        Append(_cancelButton);

        if (point is null)
        {
            return;
        }

        Main.instance.LoadItem(ItemID.TrashCan);
        _deleteButton = new AtlasBareIconButton(
            () => TextureAssets.Item[ItemID.TrashCan].Value,
            () => Language.GetTextValue(_confirmDelete
                ? "Mods.Atlas.UI.CustomPoints.ConfirmDelete"
                : "Mods.Atlas.UI.CustomPoints.Delete"),
            Delete,
            AtlasTheme.DangerIcon);
        _deleteButton.Left.Set(58f, 0.5f);
        _deleteButton.Top.Set(-45f, 1f);
        _deleteButton.Width.Set(34f, 0f);
        _deleteButton.Height.Set(34f, 0f);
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
            new Vector2(bounds.X + 24f, bounds.Y + 49f),
            AtlasTheme.InkDialogText,
            0.58f);

        DrawText(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.CustomPoints.ColorLabel"),
            new Vector2(bounds.X + 24f, bounds.Y + 273f),
            AtlasTheme.InkDialogText,
            0.58f);

        DrawText(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.CustomPoints.IconLabel"),
            new Vector2(bounds.X + 24f, bounds.Y + 121f),
            AtlasTheme.InkDialogText,
            0.58f);

        var tile = _worldPosition.ToTileCoordinates();
        DrawText(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.CustomPoints.Details", tile.X, tile.Y),
            new Vector2(bounds.X + 24f, bounds.Y + 361f),
            AtlasTheme.InkDialogText,
            0.58f);
    }

    private void Save()
    {
        if (_confirmDelete)
        {
            return;
        }

        if (_pointId.HasValue)
        {
            AtlasCustomPointSystem.UpdatePoint(
                _pointId.Value,
                ResolveName(),
                _selectedColor,
                _selectedIconKey,
                _hiddenToggle.Value);
        }
        else
        {
            AtlasCustomPointSystem.AddPoint(
                ResolveName(),
                _worldPosition,
                _selectedColor,
                _selectedIconKey,
                _hiddenToggle.Value);
        }

        SoundEngine.PlaySound(SoundID.Grab);
        _changed();
        _close();
    }

    private void Cancel()
    {
        if (_confirmDelete)
        {
            _confirmDelete = false;
            SetEditControlsVisible(true);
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
            SoundEngine.PlaySound(SoundID.MenuOpen);
            return;
        }

        AtlasCustomPointSystem.RemovePoint(_pointId.Value);
        SoundEngine.PlaySound(SoundID.Grab);
        _changed();
        _close();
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
