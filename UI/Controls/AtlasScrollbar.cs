using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;

namespace Atlas.UI.Controls;

public sealed class AtlasScrollbar : UIScrollbar
{
    private const string TrackTexturePath = "Atlas/Assets/UI/Buttons/scroll_track";
    private const string ThumbTexturePath = "Atlas/Assets/UI/Buttons/scroll_thumb";
    private const int TrackCornerHeight = 4;
    private const int ThumbCornerHeight = 2;
    private const int MinThumbHeight = 24;
    private const int MaxThumbHeight = 56;

    private bool _isDragging;
    private float _dragYOffset;

    public override void LeftMouseDown(UIMouseEvent evt)
    {
        base.LeftMouseDown(evt);
        if (!CanScroll)
        {
            return;
        }

        var mouseY = UserInterface.ActiveInstance.MousePosition.Y;
        var thumbBounds = GetThumbBounds(GetInnerDimensions().ToRectangle());
        _dragYOffset = thumbBounds.Contains(UserInterface.ActiveInstance.MousePosition.ToPoint())
            ? mouseY - thumbBounds.Y
            : thumbBounds.Height * 0.5f;
        _isDragging = true;
        UpdateViewPositionFromMouse(mouseY);
    }

    public override void LeftMouseUp(UIMouseEvent evt)
    {
        base.LeftMouseUp(evt);
        _isDragging = false;
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (_isDragging && Main.mouseLeft)
        {
            UpdateViewPositionFromMouse(UserInterface.ActiveInstance.MousePosition.Y);
        }
        else if (!Main.mouseLeft)
        {
            _isDragging = false;
        }
    }

    protected override void DrawSelf(SpriteBatch spriteBatch)
    {
        var trackBounds = GetInnerDimensions().ToRectangle();
        if (trackBounds.Width <= 0 || trackBounds.Height <= 0)
        {
            return;
        }

        DrawVerticalFrame(
            spriteBatch,
            ModContent.Request<Texture2D>(TrackTexturePath).Value,
            trackBounds,
            Color.White,
            TrackCornerHeight);

        if (!CanScroll || MaxViewSize <= 0f)
        {
            return;
        }

        var thumbBounds = GetThumbBounds(trackBounds);
        DrawVerticalFrame(
            spriteBatch,
            ModContent.Request<Texture2D>(ThumbTexturePath).Value,
            thumbBounds,
            Color.White,
            ThumbCornerHeight);
    }

    private Rectangle GetThumbBounds(Rectangle trackBounds)
    {
        var thumbHeight = GetThumbHeight(trackBounds);
        var maxPosition = Math.Max(0f, MaxViewSize - ViewSize);
        var scrollProgress = maxPosition <= 0f
            ? 0f
            : ViewPosition / maxPosition;
        var y = trackBounds.Y + (int)Math.Round((trackBounds.Height - thumbHeight) * scrollProgress);

        return new Rectangle(
            trackBounds.X,
            y,
            trackBounds.Width,
            thumbHeight);
    }

    private int GetThumbHeight(Rectangle trackBounds)
    {
        if (MaxViewSize <= 0f)
        {
            return MaxThumbHeight;
        }

        var proportionalHeight = (int)MathF.Ceiling(trackBounds.Height * ViewSize / MaxViewSize);
        return Math.Clamp(proportionalHeight, MinThumbHeight, Math.Min(MaxThumbHeight, trackBounds.Height));
    }

    private void UpdateViewPositionFromMouse(float mouseY)
    {
        var trackBounds = GetInnerDimensions().ToRectangle();
        var thumbHeight = GetThumbHeight(trackBounds);
        var movementRange = Math.Max(0, trackBounds.Height - thumbHeight);
        var maxPosition = Math.Max(0f, MaxViewSize - ViewSize);
        if (movementRange <= 0 || maxPosition <= 0f)
        {
            ViewPosition = 0f;
            return;
        }

        var thumbY = Math.Clamp(mouseY - trackBounds.Y - _dragYOffset, 0f, movementRange);
        ViewPosition = thumbY / movementRange * maxPosition;
    }

    private static void DrawVerticalFrame(
        SpriteBatch spriteBatch,
        Texture2D texture,
        Rectangle bounds,
        Color color,
        int cornerHeight)
    {
        if (bounds.Height <= cornerHeight * 2)
        {
            spriteBatch.Draw(texture, bounds, color);
            return;
        }

        spriteBatch.Draw(
            texture,
            new Rectangle(bounds.X, bounds.Y, bounds.Width, cornerHeight),
            new Rectangle(0, 0, texture.Width, cornerHeight),
            color);
        spriteBatch.Draw(
            texture,
            new Rectangle(bounds.X, bounds.Y + cornerHeight, bounds.Width, bounds.Height - cornerHeight * 2),
            new Rectangle(0, cornerHeight, texture.Width, texture.Height - cornerHeight * 2),
            color);
        spriteBatch.Draw(
            texture,
            new Rectangle(bounds.X, bounds.Bottom - cornerHeight, bounds.Width, cornerHeight),
            new Rectangle(0, texture.Height - cornerHeight, texture.Width, cornerHeight),
            color);
    }
}
