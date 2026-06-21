using System;
using System.Linq;
using Terraria;

namespace Atlas.UI.Controllers;

public static class AtlasNativeMapNpcHoverResolver
{
    public static NPC? Resolve(string nativeMouseText)
    {
        if (string.IsNullOrWhiteSpace(nativeMouseText))
        {
            return null;
        }

        return Main.npc
            .Where(static npc => npc is { active: true, isLikeATownNPC: true })
            .FirstOrDefault(npc => string.Equals(
                npc.FullName,
                nativeMouseText,
                StringComparison.CurrentCulture));
    }
}
