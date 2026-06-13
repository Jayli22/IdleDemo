using System;
using System.Collections.Generic;

namespace IdleDemo.Data
{
    public enum MatchPhase
    {
        Drop,
        Loot,
        Rotation,
        Encounter,
        FinalCircle
    }

    public enum WeaknessTag
    {
        None,
        LongRangePressure,
        RescueFailed,
        RotationRisk,
        LowFirepower,
        LowStamina,
        LowMorale
    }

    [Serializable]
    public sealed class TeamSetup
    {
        public List<PlayerData> players = new List<PlayerData>();
        public TacticType tactic;
        public LootPreferenceType lootPreference;
        public MidMatchDecisionType midMatchDecision;
    }

    [Serializable]
    public sealed class MatchSetup
    {
        public TeamSetup team = new TeamSetup();
        public string tournamentId = "rookie_cup";
        public string mapId = "bermuda";
        public int enemyDifficulty = 50;
        public int randomSeed = 1001;
        public float randomVariance = 0.05f;
        public OpponentStyleType opponentStyle = OpponentStyleType.VeteranBalanced;
    }

    [Serializable]
    public sealed class PhaseScore
    {
        public MatchPhase phase;
        public float score;
        public string summary;
    }

    [Serializable]
    public sealed class PlayerWeaponResult
    {
        public string playerId;
        public WeaponType weaponType;
        public int adaptationScore;
    }

    public enum BattlefieldUnitType
    {
        Squad,
        Enemy,
        Objective,
        SafeZone
    }

    [Serializable]
    public sealed class BattlefieldUnitState
    {
        public BattlefieldUnitType unitType;
        public string label;
        public float x;
        public float y;
        public float intensity;
    }

    [Serializable]
    public sealed class BattlefieldFrame
    {
        public string timeLabel;
        public float snapshotTime = -1f;
        public MatchPhase phase;
        public string phaseLabel;
        public string eventText;
        public int squadAdvantage;
        public int zonePressure;
        public int enemyPressure;
        public List<BattlefieldUnitState> units = new List<BattlefieldUnitState>();
    }

    [Serializable]
    public sealed class MatchSimulationResult
    {
        public int rank;
        public int kills;
        public string survivalTime;
        public bool booyah;
        public float resourceEfficiency;
        public float weaponAdaptation;
        public float teamChemistry;
        public string opponentStyleLabel;
        public string midMatchDecisionLabel;
        public string tacticLabel;
        public string tacticImpactSummary;
        public string mvp;
        public string burden;
        public string turningPoint;
        public List<PhaseScore> phaseScores = new List<PhaseScore>();
        public List<PlayerWeaponResult> weaponResults = new List<PlayerWeaponResult>();
        public List<string> keyEvents = new List<string>();
        public List<string> fullTimeline = new List<string>();
        public List<string> playerActions = new List<string>();
        public List<string> tacticInsights = new List<string>();
        public List<WeaknessTag> weaknessTags = new List<WeaknessTag>();
        public List<BattlefieldFrame> battlefieldFrames = new List<BattlefieldFrame>();
    }
}
