using System;
using Atlas.Data.Models;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Atlas.Data.Resolvers;

public static class AtlasNpcInfoResolver
{
    private const int SampleRadiusX = 42;
    private const int SampleRadiusY = 28;
    private const int SampleStep = 2;

    public static AtlasNpcInfo Resolve(NPC npc)
    {
        var coordinates = npc.Center.ToTileCoordinates();
        var biome = ResolveApproximateBiome(coordinates);
        var distanceTiles = Vector2.Distance(Main.LocalPlayer.Center, npc.Center) / 16f;
        var hasHome = npc is { homeless: false, homeTileX: > 0, homeTileY: > 0 };
        var homeCoordinates = hasHome
            ? new Point(npc.homeTileX, npc.homeTileY)
            : Point.Zero;

        var status = ResolveStatus(npc, hasHome, homeCoordinates);

        return new AtlasNpcInfo(
            npc.FullName,
            coordinates,
            biome,
            distanceTiles,
            status,
            npc.life,
            npc.lifeMax,
            npc.defense,
            ResolveTownNpcAttackBonusPercent());
    }

    private static string ResolveApproximateBiome(Point position)
    {
        if (position.Y >= Main.maxTilesY - 210)
        {
            return Biome("Underworld");
        }

        if (position.X <= 380 || position.X >= Main.maxTilesX - 380)
        {
            return Biome("Ocean");
        }

        var counts = new BiomeCounts();

        for (var x = position.X - SampleRadiusX; x <= position.X + SampleRadiusX; x += SampleStep)
        {
            for (var y = position.Y - SampleRadiusY; y <= position.Y + SampleRadiusY; y += SampleStep)
            {
                if (!WorldGen.InWorld(x, y, 10))
                {
                    continue;
                }

                var tile = Framing.GetTileSafely(x, y);
                if (tile.WallType < Main.wallDungeon.Length && Main.wallDungeon[tile.WallType])
                {
                    counts.Dungeon++;
                }

                if (!tile.HasTile)
                {
                    continue;
                }

                CountTile(tile.TileType, counts);
            }
        }

        var strongest = counts.GetStrongest();
        if (strongest.Count >= 6)
        {
            return strongest.Kind switch
            {
                BiomeKind.Dungeon => Biome("Dungeon"),
                BiomeKind.Mushroom => Biome("Mushroom"),
                BiomeKind.Corruption => Biome("Corruption"),
                BiomeKind.Crimson => Biome("Crimson"),
                BiomeKind.Hallow => Biome("Hallow"),
                BiomeKind.Jungle => Biome("Jungle"),
                BiomeKind.Snow => Biome("Snow"),
                BiomeKind.Desert => Biome("Desert"),
                _ => ResolveWorldLayer(position.Y)
            };
        }

        return ResolveWorldLayer(position.Y);
    }

    private static string ResolveWorldLayer(int tileY)
    {
        if (tileY < Main.worldSurface * 0.35)
        {
            return Biome("Sky");
        }

        if (tileY < Main.worldSurface)
        {
            return Biome("Surface");
        }

        return tileY < Main.rockLayer
            ? Biome("Underground")
            : Biome("Caverns");
    }

    private static void CountTile(ushort tileType, BiomeCounts counts)
    {
        switch (tileType)
        {
            case TileID.BlueDungeonBrick:
            case TileID.GreenDungeonBrick:
            case TileID.PinkDungeonBrick:
                counts.Dungeon++;
                break;
            case TileID.MushroomGrass:
                counts.Mushroom++;
                break;
            case TileID.CorruptGrass:
            case TileID.Ebonstone:
            case TileID.Ebonsand:
                counts.Corruption++;
                break;
            case TileID.CrimsonGrass:
            case TileID.Crimstone:
            case TileID.Crimsand:
                counts.Crimson++;
                break;
            case TileID.HallowedGrass:
            case TileID.Pearlstone:
            case TileID.Pearlsand:
                counts.Hallow++;
                break;
            case TileID.JungleGrass:
            case TileID.Mud:
                counts.Jungle++;
                break;
            case TileID.SnowBlock:
            case TileID.IceBlock:
            case TileID.BreakableIce:
                counts.Snow++;
                break;
            case TileID.Sand:
            case TileID.HardenedSand:
            case TileID.Sandstone:
                counts.Desert++;
                break;
        }
    }

    private static string ResolveStatus(NPC npc, bool hasHome, Point homeCoordinates)
    {
        if (!hasHome)
        {
            return Language.GetTextValue("Mods.Atlas.UI.NpcStatus.Homeless");
        }

        var distanceFromHome = Vector2.Distance(
            npc.Center / 16f,
            homeCoordinates.ToVector2());

        return distanceFromHome <= 80f
            ? Language.GetTextValue("Mods.Atlas.UI.NpcStatus.AtHome")
            : Language.GetTextValue("Mods.Atlas.UI.NpcStatus.Away");
    }

    private static int ResolveTownNpcAttackBonusPercent()
    {
        var multiplier = 1f;

        if (NPC.combatBookWasUsed)
        {
            multiplier += 0.2f;
        }

        if (NPC.combatBookVolumeTwoWasUsed)
        {
            multiplier += 0.2f;
        }

        if (NPC.downedBoss1)
        {
            multiplier += 0.1f;
        }

        if (NPC.downedBoss2)
        {
            multiplier += 0.1f;
        }

        if (NPC.downedBoss3)
        {
            multiplier += 0.1f;
        }

        if (NPC.downedQueenBee)
        {
            multiplier += 0.1f;
        }

        if (Main.hardMode)
        {
            multiplier += 0.4f;
        }

        if (NPC.downedQueenSlime)
        {
            multiplier += 0.15f;
        }

        if (NPC.downedMechBoss1)
        {
            multiplier += 0.15f;
        }

        if (NPC.downedMechBoss2)
        {
            multiplier += 0.15f;
        }

        if (NPC.downedMechBoss3)
        {
            multiplier += 0.15f;
        }

        if (NPC.downedPlantBoss)
        {
            multiplier += 0.15f;
        }

        if (NPC.downedEmpressOfLight)
        {
            multiplier += 0.15f;
        }

        if (NPC.downedGolemBoss)
        {
            multiplier += 0.15f;
        }

        if (NPC.downedAncientCultist)
        {
            multiplier += 0.15f;
        }

        var ignoredDefense = 0;
        NPCLoader.BuffTownNPC(ref multiplier, ref ignoredDefense);

        return (int)MathF.Round((multiplier - 1f) * 100f);
    }

    private static string Biome(string key)
    {
        return Language.GetTextValue($"Mods.Atlas.UI.Biomes.{key}");
    }

    private sealed class BiomeCounts
    {
        public int Dungeon;
        public int Mushroom;
        public int Corruption;
        public int Crimson;
        public int Hallow;
        public int Jungle;
        public int Snow;
        public int Desert;

        public (BiomeKind Kind, int Count) GetStrongest()
        {
            var strongest = (Kind: BiomeKind.None, Count: 0);
            Compare(BiomeKind.Dungeon, Dungeon, ref strongest);
            Compare(BiomeKind.Mushroom, Mushroom, ref strongest);
            Compare(BiomeKind.Corruption, Corruption, ref strongest);
            Compare(BiomeKind.Crimson, Crimson, ref strongest);
            Compare(BiomeKind.Hallow, Hallow, ref strongest);
            Compare(BiomeKind.Jungle, Jungle, ref strongest);
            Compare(BiomeKind.Snow, Snow, ref strongest);
            Compare(BiomeKind.Desert, Desert, ref strongest);
            return strongest;
        }

        private static void Compare(
            BiomeKind kind,
            int count,
            ref (BiomeKind Kind, int Count) strongest)
        {
            if (count > strongest.Count)
            {
                strongest = (kind, count);
            }
        }
    }

    private enum BiomeKind
    {
        None,
        Dungeon,
        Mushroom,
        Corruption,
        Crimson,
        Hallow,
        Jungle,
        Snow,
        Desert
    }

}
