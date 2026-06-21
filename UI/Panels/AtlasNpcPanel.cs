using System;
using System.Collections.Generic;
using System.Linq;
using Atlas.UI.Controls;
using Atlas.UI.Rendering;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;

namespace Atlas.UI.Panels;

public sealed class AtlasNpcPanel : UIElement
{
    private readonly UIList _npcList;
    private readonly UIText _emptyText;
    private readonly List<int> _shownNpcIds = [];

    public bool Visible { get; private set; }

    public AtlasNpcPanel()
    {
        SetPadding(14f);

        _npcList = new UIList
        {
            ListPadding = 7f
        };
        _npcList.Top.Set(54f, 0f);
        _npcList.Width.Set(-22f, 1f);
        _npcList.Height.Set(-66f, 1f);
        Append(_npcList);

        var scrollbar = new UIScrollbar();
        scrollbar.Left.Set(-16f, 1f);
        scrollbar.Top.Set(54f, 0f);
        scrollbar.Height.Set(-66f, 1f);
        Append(scrollbar);
        _npcList.SetScrollbar(scrollbar);

        _emptyText = new UIText(Language.GetTextValue("Mods.Atlas.UI.NoTownNpcs"), 0.82f)
        {
            TextColor = new Color(174, 191, 207),
            HAlign = 0.5f
        };
        _emptyText.Top.Set(92f, 0f);

    }

    public void Show()
    {
        Visible = true;
    }

    public void Hide()
    {
        Visible = false;
    }

    public void RefreshNpcRows(bool force = false)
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
        _npcList.Clear();

        if (npcIds.Count == 0)
        {
            if (_emptyText.Parent is null)
            {
                Append(_emptyText);
            }

            return;
        }

        _emptyText.Remove();
        foreach (var npcId in npcIds)
        {
            _npcList.Add(new AtlasNpcRow(npcId));
        }
    }

    public bool IsMouseOverPanel()
    {
        return Visible && ContainsPoint(Main.MouseScreen);
    }

    public override void Update(GameTime gameTime)
    {
        if (!Visible)
        {
            return;
        }

        base.Update(gameTime);
        if (!ContainsPoint(Main.MouseScreen)) return;
        Main.LocalPlayer.mouseInterface = true;
        PlayerInput.LockVanillaMouseScroll("Atlas/NpcPanel");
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

        var headerIcon = TextureAssets.Item[ItemID.Compass].Value;
        var headerCenter = new Vector2(bounds.X + 29f, bounds.Y + 29f);
        var iconScale = MathF.Min(30f / headerIcon.Width, 30f / headerIcon.Height);
        spriteBatch.Draw(
            headerIcon,
            headerCenter,
            null,
            Color.White,
            0f,
            headerIcon.Size() * 0.5f,
            iconScale,
            SpriteEffects.None,
            0f);

        Utils.DrawBorderString(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.TownNpcs"),
            new Vector2(bounds.X + 52f, bounds.Y + 19f),
            new Color(253, 226, 174),
            0.88f);
    }
}
