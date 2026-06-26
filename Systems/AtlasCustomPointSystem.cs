using System;
using System.Collections.Generic;
using System.Linq;
using Atlas.Data.Models;
using Atlas.Data.Resolvers;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Atlas.Systems;

public sealed class AtlasCustomPointSystem : ModSystem
{
    private static readonly List<AtlasCustomPointInfo> Points = [];
    private static int _nextId = 1;
    private static int _nextOrder;

    public static int Version { get; private set; }

    public override void ClearWorld()
    {
        Points.Clear();
        _nextId = 1;
        _nextOrder = 0;
        Version++;
    }

    public override void SaveWorldData(TagCompound tag)
    {
        if (Points.Count == 0)
        {
            return;
        }

        tag["nextId"] = _nextId;
        tag["nextOrder"] = _nextOrder;
        tag["points"] = Points
            .OrderBy(static point => point.Order)
            .Select(ToTag)
            .ToList();
    }

    public override void LoadWorldData(TagCompound tag)
    {
        Points.Clear();
        _nextId = tag.ContainsKey("nextId")
            ? Math.Max(1, tag.GetInt("nextId"))
            : 1;
        _nextOrder = tag.ContainsKey("nextOrder")
            ? Math.Max(0, tag.GetInt("nextOrder"))
            : 0;

        if (!tag.ContainsKey("points"))
        {
            Version++;
            return;
        }

        foreach (var pointTag in tag.GetList<TagCompound>("points"))
        {
            var point = FromTag(pointTag);
            if (point is null)
            {
                continue;
            }

            Points.Add(point);
            _nextId = Math.Max(_nextId, point.Id + 1);
            _nextOrder = Math.Max(_nextOrder, point.Order + 1);
        }

        Version++;
    }

    public static List<AtlasCustomPointInfo> GetPoints()
    {
        return Points
            .OrderBy(static point => point.Order)
            .ToList();
    }

    public static int GetNextPointNumber()
    {
        return Points.Count + 1;
    }

    public static AtlasCustomPointInfo AddPoint(
        string name,
        Vector2 worldPosition,
        Color color,
        string iconKey,
        bool hidden)
    {
        var point = new AtlasCustomPointInfo(
            _nextId++,
            NormalizeName(name),
            worldPosition,
            color,
            AtlasCustomMarkerIconCatalog.NormalizeKey(iconKey),
            hidden,
            _nextOrder++,
            Main.LocalPlayer?.name ?? string.Empty);

        Points.Add(point);
        Version++;
        return point;
    }

    public static bool UpdatePoint(
        int id,
        string name,
        Color color,
        string iconKey,
        bool hidden)
    {
        var index = Points.FindIndex(point => point.Id == id);
        if (index < 0)
        {
            return false;
        }

        var point = Points[index];
        Points[index] = point with
        {
            Name = NormalizeName(name),
            Color = color,
            IconKey = AtlasCustomMarkerIconCatalog.NormalizeKey(iconKey),
            Hidden = hidden
        };
        Version++;
        return true;
    }

    public static bool RemovePoint(int id)
    {
        var removed = Points.RemoveAll(point => point.Id == id) > 0;
        if (removed)
        {
            Version++;
        }

        return removed;
    }

    private static string NormalizeName(string name)
    {
        name = name.Trim();
        return name.Length == 0
            ? "Marker"
            : name;
    }

    private static TagCompound ToTag(AtlasCustomPointInfo point)
    {
        return new TagCompound
        {
            ["id"] = point.Id,
            ["name"] = point.Name,
            ["x"] = point.WorldPosition.X,
            ["y"] = point.WorldPosition.Y,
            ["r"] = point.Color.R,
            ["g"] = point.Color.G,
            ["b"] = point.Color.B,
            ["a"] = point.Color.A,
            ["iconKey"] = point.IconKey,
            ["hidden"] = point.Hidden,
            ["order"] = point.Order,
            ["ownerName"] = point.OwnerName
        };
    }

    private static AtlasCustomPointInfo? FromTag(TagCompound tag)
    {
        var id = tag.GetInt("id");
        var x = tag.GetFloat("x");
        var y = tag.GetFloat("y");
        if (id <= 0 || !IsValidWorldPosition(x, y))
        {
            return null;
        }

        var name = tag.GetString("name").Trim();
        if (name.Length == 0)
        {
            name = "Marker";
        }

        var color = new Color(
            ClampColor(tag.GetInt("r")),
            ClampColor(tag.GetInt("g")),
            ClampColor(tag.GetInt("b")),
            ClampColor(tag.GetInt("a"), 255));

        return new AtlasCustomPointInfo(
            id,
            name,
            new Vector2(x, y),
            color,
            AtlasCustomMarkerIconCatalog.NormalizeKey(tag.GetString("iconKey")),
            tag.GetBool("hidden"),
            tag.GetInt("order"),
            tag.GetString("ownerName"));
    }

    private static bool IsValidWorldPosition(float x, float y)
    {
        return !float.IsNaN(x)
            && !float.IsNaN(y)
            && x >= 0f
            && y >= 0f
            && x < Main.maxTilesX * 16f
            && y < Main.maxTilesY * 16f;
    }

    private static int ClampColor(int value, int fallback = 0)
    {
        if (value == 0 && fallback > 0)
        {
            return fallback;
        }

        return Math.Clamp(value, 0, 255);
    }
}
