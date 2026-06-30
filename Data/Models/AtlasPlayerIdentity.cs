namespace Atlas.Data.Models;

public readonly record struct AtlasPlayerIdentity(
    string IdentityId,
    string DisplayName,
    int PlayerSlot,
    AtlasMultiplayerRole Role,
    bool IsHost);
