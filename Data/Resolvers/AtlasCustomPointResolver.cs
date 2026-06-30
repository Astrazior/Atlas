using System.Collections.Generic;
using System.Linq;
using Atlas.Data.Models;
using Atlas.Systems;

namespace Atlas.Data.Resolvers;

public static class AtlasCustomPointResolver
{
    public static List<AtlasCustomPointInfo> ResolveActive()
    {
        return AtlasCustomPointSystem.GetPoints()
            .Where(AtlasMultiplayerSystem.ShouldShowPoint)
            .Where(static point => !point.Hidden)
            .ToList();
    }

    public static List<AtlasCustomPointInfo> ResolveHidden()
    {
        return AtlasCustomPointSystem.GetVisiblePoints()
            .Where(static point => point.Hidden)
            .ToList();
    }
}
