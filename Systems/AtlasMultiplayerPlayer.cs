using System;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Atlas.Systems;

public sealed class AtlasMultiplayerPlayer : ModPlayer
{
    private const string IdentityIdKey = "atlasIdentityId";

    public string IdentityId { get; private set; } = string.Empty;

    public override void Initialize()
    {
        EnsureIdentityId();
    }

    public override void SaveData(TagCompound tag)
    {
        tag[IdentityIdKey] = EnsureIdentityId();
    }

    public override void LoadData(TagCompound tag)
    {
        IdentityId = tag.GetString(IdentityIdKey).Trim();
        EnsureIdentityId();
    }

    public override void OnEnterWorld()
    {
        EnsureIdentityId();
        AtlasMultiplayerSystem.RegisterLocalPlayer();
    }

    public string EnsureIdentityId()
    {
        if (IdentityId.Length == 0)
        {
            IdentityId = Guid.NewGuid().ToString("N");
        }

        return IdentityId;
    }
}
