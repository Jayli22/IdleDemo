using System;
using System.Collections.Generic;

namespace IdleDemo.Data
{
    public enum RealtimeBattleTileTerrainType
    {
        Water,
        Coast,
        Road,
        Bridge,
        Urban,
        Industrial,
        HighGround,
        Slope,
        OpenField,
        Vegetation,
        Compound,
        Blocked
    }

    [Flags]
    public enum RealtimeBattleTileTag
    {
        None = 0,
        Road = 1,
        Bridge = 2,
        Coast = 4,
        HighGround = 8,
        Urban = 16,
        Industrial = 32,
        Water = 64,
        Compound = 128,
        OpenField = 256,
        Landmark = 512,
        MainIsland = 1024,
        Sentosa = 2048,
        Connector = 4096,
        Vegetation = 8192,
        Slope = 16384
    }

    [Serializable]
    public sealed class RealtimeBattleTile
    {
        public int tileId;
        public int x;
        public int y;
        public float centerX;
        public float centerY;
        public RealtimeBattleTileTerrainType terrainType;
        public string poiId;
        public string subZoneId;
        public string landmarkId;
        public bool walkable;
        public float moveCost = 1f;
        public float coverScore;
        public float elevation;
        public float lootDensity;
        public float hotdropWeight;
        public float sightBlock;
        public float sightBonus;
        public float indoorRatio;
        public float openFieldRisk;
        public float bridgeRisk;
        public float waterPenalty;
        public float soundPropagation = 0.50f;
        public RealtimeBattleTileTag tags;
        public string spriteKey;
        public int spriteMask;
    }

    [Serializable]
    public sealed class RealtimeBattleTileLandmark
    {
        public string landmarkId;
        public string displayName;
        public string poiId;
        public int tileId;
        public float x;
        public float y;
    }

    [Serializable]
    public sealed class RealtimeBattleTileRoute
    {
        public string routeId;
        public string displayName;
        public RealtimeBattleTileTerrainType routeType;
        public readonly List<int> tileIds = new List<int>();
    }

    [Serializable]
    public sealed class RealtimeBattleSightLane
    {
        public string laneId;
        public string displayName;
        public int fromTileId;
        public int toTileId;
        public float rangeBonus;
    }

    [Serializable]
    public sealed class RealtimeBattleTileMap
    {
        public string mapId = "bermuda";
        public int version = 1;
        public int width = 64;
        public int height = 64;
        public readonly List<RealtimeBattleTile> tiles = new List<RealtimeBattleTile>();
        public readonly List<RealtimeBattleTileLandmark> landmarks = new List<RealtimeBattleTileLandmark>();
        public readonly List<RealtimeBattleTileRoute> routes = new List<RealtimeBattleTileRoute>();
        public readonly List<RealtimeBattleSightLane> sightLanes = new List<RealtimeBattleSightLane>();
    }
}
