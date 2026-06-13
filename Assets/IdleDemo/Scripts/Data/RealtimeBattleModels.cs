using System;
using System.Collections.Generic;

namespace IdleDemo.Data
{
    public enum RealtimeTeamStyle
    {
        Player,
        AggressiveRush,
        ZoneControl,
        SniperNest,
        VeteranBalanced,
        EdgeLoot
    }

    public enum RealtimeTeamIntent
    {
        Drop,
        Loot,
        Scout,
        Rally,
        Rotate,
        HoldChoke,
        TakeHighGround,
        Fight,
        ThirdParty,
        ChaseAirdrop,
        Heal,
        Retreat,
        Eliminated
    }

    public enum RealtimeEventType
    {
        Drop,
        Loot,
        Circle,
        Rotation,
        Fight,
        Knock,
        Elimination,
        Airdrop,
        ZoneDamage,
        FinalCircle,
        Landed,
        LootFound,
        EnemySpotted,
        GunfireHeard,
        Rescue,
        ThirdParty,
        Mobility
    }

    public enum RealtimeCirclePhase
    {
        Waiting,
        Shrinking,
        Locked
    }

    public enum RealtimeFormationMode
    {
        DropSpread,
        LootPairs,
        TravelColumn,
        CombatLine,
        RescueCluster,
        SplitPressure,
        FinalTight
    }

    public enum RealtimeMemberIntent
    {
        Follow,
        Loot,
        Scout,
        HoldAngle,
        Flank,
        Fire,
        Rescue,
        Heal,
        Retreat,
        Eliminated
    }

    public enum RealtimeCombatState
    {
        None,
        Contact,
        Spotting,
        ProbeFire,
        Suppression,
        Knocked,
        Confirm,
        Rescue,
        Disengage,
        Reset
    }

    public enum RealtimeMobilityType
    {
        Vehicle,
        Zipline,
        LaunchPad
    }

    [Serializable]
    public sealed class BermudaZoneData
    {
        public string zoneId;
        public string displayName;
        public float x;
        public float y;
        public float lootDensity;
        public float coverDensity;
        public float verticalAdvantage;
        public float hotdropWeight;
        public float routeRisk;
        public float bridgeRisk;
        public float openFieldRisk;
    }

    [Serializable]
    public sealed class BermudaSubZoneData
    {
        public string subZoneId;
        public string zoneId;
        public string displayName;
        public float x;
        public float y;
        public float radius;
        public float lootDensity;
        public float coverDensity;
        public float verticalAdvantage;
        public float indoorRatio;
        public float routeRisk;
        public float sightValue;
        public float mobilityAccess;
    }

    [Serializable]
    public sealed class BermudaRouteEdgeData
    {
        public string routeId;
        public string fromZoneId;
        public string toZoneId;
        public float distanceCost;
        public float coverBonus;
        public float chokeRisk;
        public float openFieldRisk;
        public float bridgeRisk;
        public float mobilityBonus;
    }

    [Serializable]
    public sealed class RealtimeMobilityNodeData
    {
        public string nodeId;
        public RealtimeMobilityType type;
        public float x;
        public float y;
        public float speedMultiplier;
        public float noiseRadius;
        public bool available = true;
    }

    [Serializable]
    public sealed class RealtimeInventoryState
    {
        public WeaponType primaryWeapon = WeaponType.Ar;
        public WeaponType secondaryWeapon = WeaponType.Smg;
        public float ammoScore = 35f;
        public int armorLevel = 1;
        public int helmetLevel = 1;
        public int medkitCount = 1;
        public float repairScore = 20f;
        public float throwableScore = 10f;
        public int glooWallCount = 0;
    }

    [Serializable]
    public sealed class RealtimeCircleState
    {
        public int circleIndex;
        public float centerX;
        public float centerY;
        public float radius;
        public float nextCenterX;
        public float nextCenterY;
        public float nextRadius;
        public RealtimeCirclePhase phase;
        public float timeToNext;
        public int damageLevel;
    }

    [Serializable]
    public sealed class RealtimeMemberState
    {
        public string playerId;
        public string displayName;
        public int teamId;
        public int slotIndex;
        public PlayerRole role;
        public int health = 100;
        public int shield = 50;
        public WeaponType weaponType = WeaponType.Ar;
        public RealtimeInventoryState inventory = new RealtimeInventoryState();
        public float shootingSkill = 60f;
        public float awarenessSkill = 60f;
        public float brMastery = 60f;
        public float movementSkill = 60f;
        public float rescueSkill = 50f;
        public float weaponMastery = 50f;
        public float personalResourceScore = 25f;
        public float x;
        public float y;
        public float targetX;
        public float targetY;
        public float suppression;
        public float sightRange = 0.035f;
        public float hearingRange = 0.055f;
        public float noiseRadius;
        public float coverScore = 35f;
        public string currentSubZoneId;
        public int currentTileId = -1;
        public int targetTileId = -1;
        public List<int> pathTileIds = new List<int>();
        public int groupId;
        public RealtimeMemberIntent localIntent = RealtimeMemberIntent.Follow;
        public RealtimeCombatState combatState = RealtimeCombatState.None;
        public int knownEnemyTeamId = -1;
        public float lastGunfireTime = -1f;
        public float nextTargetUpdateTime;
        public float knockedTime = -1f;
        public float eliminatedTime = -1f;
        public bool knocked;
        public bool alive = true;
    }

    [Serializable]
    public sealed class RealtimeTeamState
    {
        public int teamId;
        public string teamName;
        public bool isPlayerTeam;
        public RealtimeTeamStyle style;
        public TacticType tactic = TacticType.Balanced;
        public LootPreferenceType lootPreference = LootPreferenceType.Balanced;
        public RealtimeTeamIntent intent;
        public RealtimeFormationMode formationMode = RealtimeFormationMode.DropSpread;
        public string currentZoneId;
        public string currentSubZoneId;
        public int currentTileId = -1;
        public int targetTileId = -1;
        public float x;
        public float y;
        public float targetX;
        public float targetY;
        public float nextDecisionTime;
        public int aliveCount = 4;
        public int knockedCount;
        public float resourceScore;
        public float armorScore;
        public int healingCount = 2;
        public float closeFirepower;
        public float midFirepower;
        public float longFirepower;
        public float morale = 60f;
        public float fatigue;
        public float dangerLevel;
        public float routeRisk;
        public int knownEnemyTeamId = -1;
        public float lastGunfireHeardTime = -1f;
        public int combatTargetTeamId = -1;
        public float eliminatedTime = -1f;
        public bool visibleToPlayer = true;
    }

    [Serializable]
    public sealed class RealtimeEventData
    {
        public float time;
        public RealtimeEventType eventType;
        public int primaryTeamId;
        public int secondaryTeamId = -1;
        public string zoneId;
        public int tileId = -1;
        public string poiId;
        public string terrainReason;
        public int severity;
        public string text;
    }

    [Serializable]
    public sealed class RealtimeBattleSnapshot
    {
        public float time;
        public string mapId = "bermuda";
        public int tileMapVersion;
        public RealtimeCircleState circle = new RealtimeCircleState();
        public List<RealtimeTeamState> teams = new List<RealtimeTeamState>();
        public List<RealtimeMemberState> members = new List<RealtimeMemberState>();
        public List<RealtimeEventData> recentEvents = new List<RealtimeEventData>();
        public int aliveTeamCount;
        public int alivePlayerCount;
    }

    [Serializable]
    public sealed class RealtimeBattleResult
    {
        public string mapId = "bermuda";
        public int randomSeed;
        public int playerTeamId = 1;
        public int winnerTeamId;
        public float duration;
        public RealtimeBattleTileMap tileMap;
        public List<BermudaZoneData> zones = new List<BermudaZoneData>();
        public List<BermudaSubZoneData> subZones = new List<BermudaSubZoneData>();
        public List<BermudaRouteEdgeData> routes = new List<BermudaRouteEdgeData>();
        public List<RealtimeMobilityNodeData> mobilityNodes = new List<RealtimeMobilityNodeData>();
        public List<RealtimeBattleSnapshot> snapshots = new List<RealtimeBattleSnapshot>();
        public List<RealtimeMemberState> finalMembers = new List<RealtimeMemberState>();
        public List<RealtimeEventData> eventLog = new List<RealtimeEventData>();
        public List<string> summaryLines = new List<string>();
    }
}
