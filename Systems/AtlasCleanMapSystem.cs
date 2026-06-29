using Terraria.ModLoader;

namespace Atlas.Systems;

public sealed class AtlasCleanMapSystem : ModSystem
{
    public static bool IsActive { get; private set; }

    public static void Toggle()
    {
        IsActive = !IsActive;
    }

    public override void OnWorldUnload()
    {
        IsActive = false;
    }

    public override void Unload()
    {
        IsActive = false;
    }
}
