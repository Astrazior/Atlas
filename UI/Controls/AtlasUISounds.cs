using Terraria.Audio;

namespace Atlas.UI.Controls;

internal static class AtlasUISounds
{
    private static readonly SoundStyle AtlasOpenSound = new("Atlas/Assets/Sounds/atlas_open");
    private static readonly SoundStyle AtlasCloseSound = new("Atlas/Assets/Sounds/atlas_close");
    private static readonly SoundStyle ButtonClickSound = new("Atlas/Assets/Sounds/button_click");
    private static readonly SoundStyle HoverSound = new("Atlas/Assets/Sounds/hover");
    private static readonly SoundStyle MarkerCreateSound = new("Atlas/Assets/Sounds/marker_create");
    private static readonly SoundStyle MarkerDeleteSound = new("Atlas/Assets/Sounds/marker_delete");
    private static readonly SoundStyle ToMarkerSound = new("Atlas/Assets/Sounds/to_marker");

    public static void PlayAtlasOpen()
    {
        SoundEngine.PlaySound(AtlasOpenSound);
    }

    public static void PlayAtlasClose()
    {
        SoundEngine.PlaySound(AtlasCloseSound);
    }

    public static void PlayButtonClick()
    {
        SoundEngine.PlaySound(ButtonClickSound);
    }

    public static void PlayHover()
    {
        SoundEngine.PlaySound(HoverSound);
    }

    public static void PlayMarkerCreate()
    {
        SoundEngine.PlaySound(MarkerCreateSound);
    }

    public static void PlayMarkerDelete()
    {
        SoundEngine.PlaySound(MarkerDeleteSound);
    }

    public static void PlayToMarker()
    {
        SoundEngine.PlaySound(ToMarkerSound);
    }
}
