using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Atlas.Data.Models;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Atlas.Systems;

public sealed class AtlasSmartSearchSystem : ModSystem
{
    private const int TileSize = 16;
    private const int ScanBudgetPerUpdate = 60000;

    private static readonly Dictionary<int, SmartSearchTileGroup> Groups = [];
    private static readonly HashSet<SmartSearchObjectKey> SeenMultiTileObjects = [];

    private static int _scanX;
    private static int _scanY;
    private static Vector2 _scanPlayerCenter;
    private static bool _scanStarted;

    public static bool IsScanning { get; private set; }
    public static int Version { get; private set; }

    public static void EnsureStarted()
    {
        if (_scanStarted)
        {
            return;
        }

        StartScan(force: true);
    }

    public static void StartScan(bool force = false)
    {
        if (IsScanning && !force)
        {
            return;
        }

        Groups.Clear();
        SeenMultiTileObjects.Clear();
        _scanX = 0;
        _scanY = 0;
        _scanPlayerCenter = Main.LocalPlayer.Center;
        _scanStarted = true;
        IsScanning = Main.maxTilesX > 0 && Main.maxTilesY > 0;
        Version++;
    }

    public static void UpdateScan()
    {
        if (!IsScanning)
        {
            return;
        }

        var scanned = 0;
        var changed = false;
        while (scanned < ScanBudgetPerUpdate && IsScanning)
        {
            changed |= TryScanTile(_scanX, _scanY);
            AdvanceScanPosition();
            scanned++;
        }

        if (changed)
        {
            Version++;
        }
    }

    public static List<AtlasSmartSearchTileInfo> Resolve(string query)
    {
        var normalizedQuery = query.Trim();
        IEnumerable<SmartSearchTileGroup> groups = Groups.Values;

        if (normalizedQuery.Length > 0)
        {
            groups = groups.Where(group => group.DisplayName.Contains(
                normalizedQuery,
                StringComparison.CurrentCultureIgnoreCase));
        }

        return groups
            .OrderBy(static group => group.DistanceSquared)
            .ThenBy(static group => group.DisplayName, StringComparer.CurrentCultureIgnoreCase)
            .Select(static group => group.CreateInfo())
            .ToList();
    }

    public override void OnWorldUnload()
    {
        Clear();
    }

    public override void Unload()
    {
        Clear();
    }

    private static bool TryScanTile(int x, int y)
    {
        if (!Main.Map.IsRevealed(x, y))
        {
            return false;
        }

        var tile = Main.tile[x, y];
        if (!tile.HasTile)
        {
            return false;
        }

        var mapTile = MapHelper.CreateMapTile(x, y, byte.MaxValue);
        if (mapTile.Type == 0)
        {
            return false;
        }

        var searchKey = GetSearchKey(mapTile.Type, tile);
        if (!TryGetObjectAnchor(x, y, tile, out var objectAnchor))
        {
            return false;
        }

        if (objectAnchor.HasValue
            && !SeenMultiTileObjects.Add(new SmartSearchObjectKey(searchKey, objectAnchor.Value.X, objectAnchor.Value.Y)))
        {
            return false;
        }

        var worldPosition = new Vector2(x * TileSize + TileSize / 2f, y * TileSize + TileSize / 2f);
        if (objectAnchor.HasValue)
        {
            worldPosition = new Vector2(
                objectAnchor.Value.X * TileSize + TileSize / 2f,
                objectAnchor.Value.Y * TileSize + TileSize / 2f);
        }

        var displayName = GetDisplayName(mapTile.Type, tile);
        if (string.IsNullOrWhiteSpace(displayName))
        {
            return false;
        }

        if (!Groups.TryGetValue(searchKey, out var group))
        {
            group = new SmartSearchTileGroup(
                searchKey,
                displayName,
                GetIconItemId(tile),
                tile.TileType,
                GetTileSourceRectangle(tile),
                GetMapColor(ref mapTile));
            Groups[searchKey] = group;
        }

        group.AddOccurrence(new Point16(objectAnchor?.X ?? x, objectAnchor?.Y ?? y), worldPosition, _scanPlayerCenter);
        return true;
    }

    private static void AdvanceScanPosition()
    {
        _scanX++;
        if (_scanX < Main.maxTilesX)
        {
            return;
        }

        _scanX = 0;
        _scanY++;
        if (_scanY < Main.maxTilesY)
        {
            return;
        }

        IsScanning = false;
        SeenMultiTileObjects.Clear();
        Version++;
    }

    private static bool TryGetObjectAnchor(int x, int y, Tile tile, out Point16? objectAnchor)
    {
        objectAnchor = null;
        if (tile.TileType >= Main.tileFrameImportant.Length || !Main.tileFrameImportant[tile.TileType])
        {
            return true;
        }

        var data = TileObjectData.GetTileData(tile);
        if (data is null or { Width: <= 1, Height: <= 1 })
        {
            objectAnchor = new Point16(x, y);
            return true;
        }

        var localX = GetLocalFrameX(tile.TileFrameX, data);
        var localY = GetLocalFrameY(tile.TileFrameY, data);
        var anchorX = Math.Clamp(x - localX, 0, Math.Max(0, Main.maxTilesX - 1));
        var anchorY = Math.Clamp(y - localY, 0, Math.Max(0, Main.maxTilesY - 1));
        objectAnchor = new Point16(anchorX, anchorY);
        return true;
    }

    private static int GetLocalFrameX(short frameX, TileObjectData data)
    {
        var stride = Math.Max(1, data.CoordinateWidth + data.CoordinatePadding);
        var fullWidth = Math.Max(stride, data.CoordinateFullWidth);
        return Math.Clamp(Math.Abs(frameX) % fullWidth / stride, 0, Math.Max(0, data.Width - 1));
    }

    private static int GetLocalFrameY(short frameY, TileObjectData data)
    {
        var coordinateHeight = data.CoordinateHeights is { Length: > 0 }
            ? data.CoordinateHeights[0]
            : data.CoordinateWidth;
        var stride = Math.Max(1, coordinateHeight + data.CoordinatePadding);
        var fullHeight = Math.Max(stride, data.CoordinateFullHeight);
        return Math.Clamp(Math.Abs(frameY) % fullHeight / stride, 0, Math.Max(0, data.Height - 1));
    }

    private static string GetDisplayName(ushort mapType, Tile tile)
    {
        var mapName = Lang.GetMapObjectName(mapType);
        if (IsContainerTile(tile))
        {
            var containerName = TileLoader.DefaultContainerName(tile.TileType, tile.TileFrameX, tile.TileFrameY);
            if (!string.IsNullOrWhiteSpace(mapName)
                && (string.IsNullOrWhiteSpace(containerName)
                    || mapName.Length >= containerName.Length))
            {
                return mapName;
            }

            if (!string.IsNullOrWhiteSpace(containerName))
            {
                return containerName;
            }

            var containerItemName = GetItemDisplayName(tile);
            if (!string.IsNullOrWhiteSpace(containerItemName))
            {
                return containerItemName;
            }
        }

        if (!string.IsNullOrWhiteSpace(mapName))
        {
            return mapName;
        }

        var modTile = TileLoader.GetTile(tile.TileType);
        if (modTile is not null && !string.IsNullOrWhiteSpace(modTile.Name))
        {
            return modTile.Name;
        }

        var vanillaTileName = TileID.Search.GetName(tile.TileType);
        return !string.IsNullOrWhiteSpace(vanillaTileName)
            ? vanillaTileName
            : string.Format(CultureInfo.InvariantCulture, "Tile {0}", tile.TileType);
    }

    private static int GetIconItemId(Tile tile)
    {
        var style = TileObjectData.GetTileStyle(tile);
        var itemId = TileLoader.GetItemDropFromTypeAndStyle(tile.TileType, style);
        return itemId > ItemID.None ? itemId : ItemID.None;
    }

    private static int GetSearchKey(ushort mapType, Tile tile)
    {
        if (!IsContainerTile(tile))
        {
            return mapType;
        }

        var style = TileObjectData.GetTileStyle(tile);
        return HashCode.Combine(mapType, tile.TileType, style);
    }

    private static bool IsContainerTile(Tile tile)
    {
        return tile.TileType < TileID.Sets.IsAContainer.Length
            && TileID.Sets.IsAContainer[tile.TileType];
    }

    private static string GetItemDisplayName(Tile tile)
    {
        var itemId = GetIconItemId(tile);
        if (itemId <= ItemID.None)
        {
            return string.Empty;
        }

        var itemName = Lang.GetItemNameValue(itemId);
        return string.Equals(itemName, "None", StringComparison.OrdinalIgnoreCase)
            ? string.Empty
            : itemName;
    }

    private static Rectangle GetTileSourceRectangle(Tile tile)
    {
        if (tile.TileType >= Main.tileFrameImportant.Length || !Main.tileFrameImportant[tile.TileType])
        {
            return new Rectangle(Math.Max(0, (int)tile.TileFrameX), Math.Max(0, (int)tile.TileFrameY), TileSize, TileSize);
        }

        var data = TileObjectData.GetTileData(tile);
        if (data is null)
        {
            return new Rectangle(Math.Max(0, (int)tile.TileFrameX), Math.Max(0, (int)tile.TileFrameY), TileSize, TileSize);
        }

        var localX = GetLocalFrameX(tile.TileFrameX, data);
        var localY = GetLocalFrameY(tile.TileFrameY, data);
        var strideX = Math.Max(1, data.CoordinateWidth + data.CoordinatePadding);
        var coordinateHeight = data.CoordinateHeights is { Length: > 0 }
            ? data.CoordinateHeights[0]
            : data.CoordinateWidth;
        var strideY = Math.Max(1, coordinateHeight + data.CoordinatePadding);

        return new Rectangle(
            Math.Max(0, tile.TileFrameX - localX * strideX),
            Math.Max(0, tile.TileFrameY - localY * strideY),
            Math.Max(TileSize, data.CoordinateFullWidth),
            Math.Max(TileSize, data.CoordinateFullHeight));
    }

    private static Color GetMapColor(ref MapTile mapTile)
    {
        try
        {
            return MapHelper.GetMapTileXnaColor(ref mapTile);
        }
        catch (Exception exception)
        {
            ModContent.GetInstance<Atlas>().Logger.Debug(
                "Failed to resolve Atlas smart search map tile color.",
                exception);
            return new Color(174, 191, 207);
        }
    }

    private static void Clear()
    {
        Groups.Clear();
        SeenMultiTileObjects.Clear();
        _scanX = 0;
        _scanY = 0;
        _scanStarted = false;
        IsScanning = false;
        Version++;
    }

    private sealed class SmartSearchTileGroup(
        int searchKey,
        string displayName,
        int iconItemId,
        ushort tileType,
        Rectangle tileSourceRectangle,
        Color mapColor)
    {
        private Point16 _nearestTilePosition;
        private Vector2 _nearestWorldPosition;

        private int SearchKey { get; } = searchKey;
        public string DisplayName { get; } = displayName;
        private int Count { get; set; }
        private int IconItemId { get; } = iconItemId;
        private ushort TileType { get; } = tileType;
        private Rectangle TileSourceRectangle { get; } = tileSourceRectangle;
        private Color MapColor { get; } = mapColor;
        public float DistanceSquared { get; private set; } = float.MaxValue;

        public void AddOccurrence(Point16 tilePosition, Vector2 worldPosition, Vector2 playerCenter)
        {
            Count++;

            var distanceSquared = Vector2.DistanceSquared(playerCenter, worldPosition);
            if (distanceSquared >= DistanceSquared)
            {
                return;
            }

            DistanceSquared = distanceSquared;
            _nearestTilePosition = tilePosition;
            _nearestWorldPosition = worldPosition;
        }

        public AtlasSmartSearchTileInfo CreateInfo()
        {
            var distanceTiles = MathF.Round(MathF.Sqrt(DistanceSquared) / TileSize);
            return new AtlasSmartSearchTileInfo(
                SearchKey,
                DisplayName,
                Language.GetTextValue(
                "Mods.Atlas.UI.SmartSearch.Details",
                    Count,
                    _nearestTilePosition.X,
                    _nearestTilePosition.Y,
                    distanceTiles),
                IconItemId,
                TileType,
                TileSourceRectangle,
                MapColor,
                _nearestTilePosition,
                _nearestWorldPosition);
        }
    }

    private readonly record struct SmartSearchObjectKey(int SearchKey, int X, int Y);
}
