using System;
using Atlas.UI.Controls;
using Atlas.UI.Rendering;
using Atlas.UI.Styling;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Atlas.UI.Panels;

public sealed class AtlasDeathDeleteConfirmation : UIElement
{
    public AtlasDeathDeleteConfirmation(Action confirm, Action cancel)
    {
        Width.Set(250f, 0f);
        Height.Set(138f, 0f);
        HAlign = 0.5f;
        VAlign = 0.5f;

        Main.instance.LoadItem(ItemID.TrashCan);

        var confirmButton = new AtlasBareIconButton(
            () => TextureAssets.Item[ItemID.TrashCan].Value,
            () => Language.GetTextValue("Mods.Atlas.UI.DeathPoints.ConfirmDelete"),
            confirm);
        confirmButton.Left.Set(-43f, 0.5f);
        confirmButton.Top.Set(-43f, 1f);
        confirmButton.Width.Set(34f, 0f);
        confirmButton.Height.Set(34f, 0f);
        Append(confirmButton);

        var cancelButton = new AtlasBareIconButton(
            () => Main.Assets.Request<Texture2D>("Images/UI/SearchCancel").Value,
            () => Language.GetTextValue("Mods.Atlas.UI.DeathPoints.CancelDelete"),
            cancel,
            AtlasTheme.DangerIcon);
        cancelButton.Left.Set(9f, 0.5f);
        cancelButton.Top.Set(-42f, 1f);
        cancelButton.Width.Set(32f, 0f);
        cancelButton.Height.Set(32f, 0f);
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
            Language.GetTextValue("Mods.Atlas.UI.DeathPoints.DeleteTitle"),
            bounds.Center.X,
            bounds.Y + 18f,
            AtlasTheme.InkDialogTitle,
            0.76f);
        DrawCenteredText(
            spriteBatch,
            Language.GetTextValue("Mods.Atlas.UI.DeathPoints.DeleteWarning"),
            bounds.Center.X,
            bounds.Y + 48f,
            AtlasTheme.InkDialogText,
            0.6f);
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
}
