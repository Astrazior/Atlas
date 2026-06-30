namespace Atlas.Networking;

internal enum AtlasPacketType : byte
{
    IdentityHello,
    FullMarkerSync,
    CreateMarkerRequest,
    UpdateMarkerRequest,
    DeleteMarkerRequest,
    PermissionSnapshot,
    PermissionChangeRequest
}
