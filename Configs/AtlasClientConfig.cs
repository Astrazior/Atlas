using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace Atlas.Configs;

public sealed class AtlasClientConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [DefaultValue(false)]
    public bool ShowMarkerOwners { get; set; }

    [DefaultValue(true)]
    public bool ShowOtherPlayersMarkers { get; set; } = true;
}
