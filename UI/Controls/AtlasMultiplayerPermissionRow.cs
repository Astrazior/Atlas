using Atlas.Data.Models;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Localization;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasMultiplayerPermissionRow : UIElement
{
    private readonly AtlasPlayerIdentity _identity;
    private readonly Action<AtlasPlayerIdentity> _requestRoleSelection;

    public AtlasMultiplayerPermissionRow(
        AtlasPlayerIdentity identity,
        Action<AtlasPlayerIdentity> requestRoleSelection)
    {
        _identity = identity;
        _requestRoleSelection = requestRoleSelection;
        Width.Set(0f, 1f);
        Height.Set(58f, 0f);
        OnLeftClick += OpenRoleSelection;
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var bounds = GetDimensions().ToRectangle();
        AtlasPanelRenderer.DrawBronzeInset(spriteBatch, bounds, IsMouseHovering);

        Utils.DrawBorderString(
            spriteBatch,
            ResolveDisplayName(),
            new Vector2(bounds.X + 16f, bounds.Y + 9f),
            AtlasTheme.RowTitleText,
            0.72f);

        Utils.DrawBorderString(
            spriteBatch,
            Language.GetTextValue(GetRoleTitleKey(_identity.Role)),
            new Vector2(bounds.X + 16f, bounds.Y + 31f),
            AtlasTheme.RowSecondaryText,
            0.56f);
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
        if (!_identity.IsHost)
        {
            AtlasUISounds.PlayHover();
        }
    }

    private void OpenRoleSelection(UIMouseEvent evt, UIElement listeningElement)
    {
        if (_identity.IsHost)
        {
            return;
        }

        AtlasUISounds.PlayButtonClick();
        _requestRoleSelection(_identity);
    }

    private string ResolveDisplayName()
    {
        return !_identity.IsHost ? _identity.DisplayName : Language.GetTextValue("Mods.Atlas.UI.Multiplayer.HostPlayer", _identity.DisplayName);
    }

    private static string GetRoleTitleKey(AtlasMultiplayerRole role)
    {
        return role switch
        {
            AtlasMultiplayerRole.ManageAllMarkers => "Mods.Atlas.UI.Multiplayer.Roles.ManageAllMarkers.Title",
            AtlasMultiplayerRole.ViewOnly => "Mods.Atlas.UI.Multiplayer.Roles.ViewOnly.Title",
            _ => "Mods.Atlas.UI.Multiplayer.Roles.OwnMarkers.Title"
        };
    }
}
