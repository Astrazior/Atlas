using Microsoft.Xna.Framework;

namespace Atlas.UI.Styling;

internal static class AtlasTheme
{
    public static readonly Color PanelBackground = new(77, 52, 34, 248);
    public static readonly Color PanelBorder = new(170, 116, 57);

    public static readonly Color ParchmentBackground = new(205, 169, 105, 252);
    public static readonly Color ParchmentBorder = new(127, 76, 34);
    public static readonly Color ParchmentTop = new(231, 205, 149);
    public static readonly Color ParchmentMiddle = new(211, 177, 113);
    public static readonly Color ParchmentBottom = new(184, 139, 79);

    public static readonly Color InsetBorder = new(139, 92, 48);
    public static readonly Color InsetBorderHighlighted = new(225, 168, 80);
    public static readonly Color InsetBackground = new(85, 58, 38);
    public static readonly Color InsetBackgroundHighlighted = new(112, 75, 42);

    public static readonly Color TabInactive = new(165, 111, 59);
    public static readonly Color TabInactiveHovered = new(202, 143, 72);
    public static readonly Color TabActive = new(219, 157, 75);
    public static readonly Color TabActiveHovered = new(244, 190, 105);

    public static readonly Color PanelTitleText = new(253, 226, 174);
    public static readonly Color RowTitleText = new(250, 224, 173);
    public static readonly Color RowSecondaryText = new(207, 179, 133);
    public static readonly Color EmptyText = new(211, 183, 139);

    public static readonly Color InkTitle = new(45, 39, 34);
    public static readonly Color InkText = new(52, 46, 40);
    public static readonly Color InkTooltipText = new(53, 45, 38);
    public static readonly Color InkDialogTitle = new(54, 43, 35);
    public static readonly Color InkDialogText = new(78, 59, 42);
    public static readonly Color DangerIcon = new(238, 92, 76);

    public static readonly Color HighlightPulseOuter = new(255, 222, 121);
    public static readonly Color HighlightPulseInner = new(255, 248, 205);
}
