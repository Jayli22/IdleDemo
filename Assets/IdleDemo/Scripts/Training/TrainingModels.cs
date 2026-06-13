using System;
using IdleDemo.Data;

namespace IdleDemo.Training
{
    public enum TrainingType
    {
        BrMastery,
        MapMastery,
        WeaponMastery,
        RoleMastery,
        TacticUnderstanding,
        TeamChemistry,
        Shooting,
        MatchReview,
        StaminaRecovery,
        MentalCoaching
    }

    [Serializable]
    public sealed class TrainingSession
    {
        public PlayerData player;
        public TrainingType trainingType;
        public float baseGainPerHour = 1f;
        public int facilityLevel = 1;
        public float hours;
    }

    [Serializable]
    public sealed class TrainingResult
    {
        public string playerId;
        public TrainingType trainingType;
        public float gainedValue;
        public string summary;
    }
}

