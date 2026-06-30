using System.IO;
using Atlas.Systems;
using Terraria.ModLoader;

namespace Atlas
{
	// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
	public class Atlas : Mod
	{
		public override void HandlePacket(BinaryReader reader, int whoAmI)
		{
			AtlasMultiplayerSystem.HandlePacket(reader, whoAmI);
		}
	}
}
