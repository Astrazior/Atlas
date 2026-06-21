using System;
using System.Collections.Generic;
using System.Linq;
using Atlas.UI.Controls;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Atlas.UI.Panels;

public sealed class AtlasNavigationPanel : UIElement
{
    private readonly UIList _entryList;
    private readonly UIScrollbar _scrollbar;
    private readonly UIText _emptyText;
    private readonly AtlasBareIconButton _clearDeathPointsButton;
    private readonly Action _requestClearDeathPoints;
    private readonly List<int> _shownNpcIds = [];
    private bool _deathPointWasVisible;

    public bool Visible { get; private set; }
    public AtlasMapCategory Category { get; private set; } = AtlasMapCategory.TownNpcs;

    public AtlasNavigationPanel(Action requestClearDeathPoints)
    {
        _requestClearDeathPoints = requestClearDeathPoints;
        SetPadding(14f);

        _entryList = new UIList
        {
            ListPadding = 7f
        };
        _entryList.Top.Set(58f, 0f);
        _entryList.Width.Set(-22f, 1f);
        _entryList.Height.Set(-112f, 1f);
        Append(_entryList);

        _scrollbar = new UIScrollbar();
        _scrollbar.Left.Set(-16f, 1f);
        _scrollbar.Top.Set(58f, 0f);
        _scrollbar.Height.Set(-112f, 1f);
        Append(_scrollbar);
        _entryList.SetScrollbar(_scrollbar);

        _emptyText = new UIText(string.Empty, 0.82f)
        {
            TextColor = AtlasTheme.EmptyText,
            HAlign = 0.5f
        };
        _emptyText.Top.Set(105f, 0f);

        Main.instance.LoadItem(ItemID.TrashCan);
        _clearDeathPointsButton = new AtlasBareIconButton(
            () => TextureAssets.Item[ItemID.TrashCan].Value,
            () => Language.GetTextValue("Mods.Atlas.UI.DeathPoints.ClearAll"),
            _requestClearDeathPoints)
        {
            HAlign = 0.5f
        };
        _clearDeathPointsButton.Top.Set(-45f, 1f);
        _clearDeathPointsButton.Width.Set(34f, 0f);
        _clearDeathPointsButton.Height.Set(34f, 0f);

        Refresh(force: true);
    }

    public void Show()
    {
        Visible = true;
    }

    public void Hide()
    {
        Visible = false;
        _clearDeathPointsButton.Remove();
    }

    public void Refresh(bool force = false)
    {
        if (Category == AtlasMapCategory.TownNpcs)
        {
            RefreshNpcRows(force);
        }
        else
        {
            RefreshDeathPoint(force);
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
        if (!ContainsPoint(Main.MouseScreen))
        {
            return;
        }

        Main.LocalPlayer.mouseInterface = true;
        PlayerInput.LockVanillaMouseScroll("Atlas/NavigationPanel");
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

        Main.instance.LoadItem(ItemID.Compass);
        var headerIcon = TextureAssets.Item[ItemID.Compass].Value;
        var iconScale = MathF.Min(30f / headerIcon.Width, 30f / headerIcon.Height);
        spriteBatch.Draw(
            headerIcon,
            new Vector2(bounds.X + 29f, bounds.Y + 29f),
            null,
            Color.White,
            0f,
            headerIcon.Size() * 0.5f,
            iconScale,
            SpriteEffects.None,
            0f);

        Utils.DrawBorderString(
            spriteBatch,
            GetCategoryTitle(),
            new Vector2(bounds.X + 52f, bounds.Y + 19f),
            AtlasTheme.PanelTitleText,
            0.82f);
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
        SetFooterVisible(false);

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
            SetFooterVisible(false);
            ShowEmpty("Mods.Atlas.UI.DeathPoints.Empty");
            return;
        }

        _entryList.Add(new AtlasDeathPointRow(_requestClearDeathPoints));
        SetFooterVisible(true);
    }

    private void ShowEmpty(string localizationKey)
    {
        _emptyText.SetText(Language.GetTextValue(localizationKey));
        if (_emptyText.Parent is null)
        {
            Append(_emptyText);
        }
    }

    public void ClearAllDeathPoints()
    {
        var player = Main.LocalPlayer;
        player.showLastDeath = false;
        player.lastDeathPostion = Vector2.Zero;
        player.lastDeathTime = default;
        SoundEngine.PlaySound(SoundID.Grab);

        RefreshDeathPoint(force: true);
    }

    private void SetFooterVisible(bool visible)
    {
        var listBottomOffset = visible ? -112f : -70f;
        _entryList.Height.Set(listBottomOffset, 1f);
        _scrollbar.Height.Set(listBottomOffset, 1f);

        if (!visible)
        {
            _clearDeathPointsButton.Remove();
            return;
        }

        if (_clearDeathPointsButton.Parent is null)
        {
            Append(_clearDeathPointsButton);
        }
    }

    private string GetCategoryTitle()
    {
        return Category == AtlasMapCategory.TownNpcs
            ? Language.GetTextValue("Mods.Atlas.UI.TownNpcs")
            : Language.GetTextValue("Mods.Atlas.UI.DeathPoints.Title");
    }
}
