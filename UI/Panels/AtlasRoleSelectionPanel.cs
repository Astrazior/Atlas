using System;
using Atlas.Data.Models;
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

public sealed class AtlasRoleSelectionPanel : UIElement
{
    private const float PanelWidth = 384f;
    private const float PanelHeight = 286f;
    private const float ContentLeft = 30f;
    private const float RowTop = 74f;
    private const float RowHeight = 54f;
    private const float RowGap = 10f;

    private readonly AtlasPlayerIdentity _identity;

    public AtlasRoleSelectionPanel(
        AtlasPlayerIdentity identity,
        Action close,
        Action changed)
    {
        _identity = identity;
        Width.Set(PanelWidth, 0f);
        Height.Set(PanelHeight, 0f);
        HAlign = 0.5f;
        VAlign = 0.5f;

        AddRoleRow(AtlasMultiplayerRole.ViewOnly, 0, close, changed);
        AddRoleRow(AtlasMultiplayerRole.OwnMarkers, 1, close, changed);
        AddRoleRow(AtlasMultiplayerRole.ManageAllMarkers, 2, close, changed);

        var cancelButton = new AtlasImageButton(
            "Atlas/Assets/UI/Buttons/cancel",
            () => Language.GetTextValue("Mods.Atlas.UI.Multiplayer.CloseRoleSelection"),
            close);
        cancelButton.Left.Set(-56f, 1f);
        cancelButton.Top.Set(11f, 0f);
        cancelButton.Width.Set(44f, 0f);
        cancelButton.Height.Set(44f, 0f);
        Append(cancelButton);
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
            Language.GetTextValue("Mods.Atlas.UI.Multiplayer.SelectRoleTitle", _identity.DisplayName),
            bounds.Center.X,
            bounds.Y + 24f,
            AtlasTheme.InkDialogTitle,
            0.72f);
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
        var size = font.MeasureString(text) * scale;
        ChatManager.DrawColorCodedString(
            spriteBatch,
            font,
            text,
            new Vector2(centerX - size.X * 0.5f, top),
            color,
            0f,
            Vector2.Zero,
            new Vector2(scale),
            -1f,
            true);
    }

    private void AddRoleRow(
        AtlasMultiplayerRole role,
        int index,
        Action close,
        Action changed)
    {
        var row = new RoleOptionRow(
            _identity,
            role,
            () =>
            {
                AtlasMultiplayerSystem.SetPlayerRole(_identity.IdentityId, role);
                changed();
                close();
            });
        row.Left.Set(ContentLeft, 0f);
        row.Top.Set(RowTop + index * (RowHeight + RowGap), 0f);
        row.Width.Set(-(ContentLeft * 2f), 1f);
        row.Height.Set(RowHeight, 0f);
        Append(row);
    }

    private sealed class RoleOptionRow : UIElement
    {
        private readonly AtlasPlayerIdentity _identity;
        private readonly AtlasMultiplayerRole _role;
        private readonly Action _select;

        public RoleOptionRow(
            AtlasPlayerIdentity identity,
            AtlasMultiplayerRole role,
            Action select)
        {
            _identity = identity;
            _role = role;
            _select = select;
            OnLeftClick += Select;
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (IsMouseHovering)
            {
                Main.LocalPlayer.mouseInterface = true;
            }
        }

        public override void MouseOver(UIMouseEvent evt)
        {
            base.MouseOver(evt);
            AtlasUISounds.PlayHover();
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            var bounds = GetDimensions().ToRectangle();
            var active = _identity.Role == _role;
            AtlasPanelRenderer.DrawBronzeInset(spriteBatch, bounds, IsMouseHovering || active);

            Utils.DrawBorderString(
                spriteBatch,
                Language.GetTextValue(GetRoleTitleKey(_role)),
                new Vector2(bounds.X + 14f, bounds.Y + 8f),
                active ? AtlasTheme.HighlightPulseInner : AtlasTheme.RowTitleText,
                0.62f);

            Utils.DrawBorderString(
                spriteBatch,
                Language.GetTextValue(GetRoleDescriptionKey(_role)),
                new Vector2(bounds.X + 14f, bounds.Y + 30f),
                AtlasTheme.RowSecondaryText,
                0.48f);

            if (active)
            {
                DrawOutline(spriteBatch, bounds);
            }
        }

        private void Select(UIMouseEvent evt, UIElement listeningElement)
        {
            _select();
            AtlasUISounds.PlayButtonClick();
        }

        private static void DrawOutline(SpriteBatch spriteBatch, Rectangle bounds)
        {
            var pixel = TextureAssets.MagicPixel.Value;
            var color = AtlasTheme.HighlightPulseInner;
            spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, bounds.Width, 2), color);
            spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Bottom - 2, bounds.Width, 2), color);
            spriteBatch.Draw(pixel, new Rectangle(bounds.X, bounds.Y, 2, bounds.Height), color);
            spriteBatch.Draw(pixel, new Rectangle(bounds.Right - 2, bounds.Y, 2, bounds.Height), color);
        }

        private static string GetRoleTitleKey(AtlasMultiplayerRole role)
        {
            return role switch
            {
                AtlasMultiplayerRole.ManageAllMarkers => "Mods.Atlas.UI.Multiplayer.Roles.ManageAllMarkers.Title",
                AtlasMultiplayerRole.OwnMarkers => "Mods.Atlas.UI.Multiplayer.Roles.OwnMarkers.Title",
                _ => "Mods.Atlas.UI.Multiplayer.Roles.ViewOnly.Title"
            };
        }

        private static string GetRoleDescriptionKey(AtlasMultiplayerRole role)
        {
            return role switch
            {
                AtlasMultiplayerRole.ManageAllMarkers => "Mods.Atlas.UI.Multiplayer.Roles.ManageAllMarkers.Description",
                AtlasMultiplayerRole.OwnMarkers => "Mods.Atlas.UI.Multiplayer.Roles.OwnMarkers.Description",
                _ => "Mods.Atlas.UI.Multiplayer.Roles.ViewOnly.Description"
            };
        }
    }
}
