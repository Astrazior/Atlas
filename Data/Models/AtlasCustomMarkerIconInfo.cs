namespace Atlas.Data.Models;

public readonly record struct AtlasCustomMarkerIconInfo(
    string Key,
    string TexturePath,
    int BestiaryFrame = -1,
    int ItemId = 0);
