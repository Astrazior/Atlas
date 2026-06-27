using System.Globalization;
using Atlas.Data.Models;

namespace Atlas.Data.Resolvers;

public static class AtlasFavoriteTargetFactory
{
    public static AtlasFavoriteTarget CreateTownNpc(int npcType)
    {
        return new AtlasFavoriteTarget(
            AtlasFavoriteTargetKind.TownNpc,
            npcType.ToString(CultureInfo.InvariantCulture));
    }

    public static AtlasFavoriteTarget CreatePlayerPoint(AtlasPlayerPointKind kind)
    {
        return new AtlasFavoriteTarget(
            AtlasFavoriteTargetKind.PlayerPoint,
            kind.ToString());
    }

    public static AtlasFavoriteTarget CreatePylon(AtlasPylonInfo info)
    {
        return new AtlasFavoriteTarget(
            AtlasFavoriteTargetKind.Pylon,
            string.Create(
                CultureInfo.InvariantCulture,
                $"{(int)info.PylonType}:{info.TilePosition.X}:{info.TilePosition.Y}"));
    }

    public static AtlasFavoriteTarget CreateCustomPoint(int id)
    {
        return new AtlasFavoriteTarget(
            AtlasFavoriteTargetKind.CustomPoint,
            id.ToString(CultureInfo.InvariantCulture));
    }

    public static AtlasFavoriteTarget CreateDeathPoint()
    {
        return new AtlasFavoriteTarget(
            AtlasFavoriteTargetKind.DeathPoint,
            "last");
    }
}
