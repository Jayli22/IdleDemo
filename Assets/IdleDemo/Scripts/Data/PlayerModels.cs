using System;
using System.Collections.Generic;

namespace IdleDemo.Data
{
    public enum PlayerRole
    {
        Assault,
        Sniper,
        Commander,
        Support
    }

    public enum PlayerRarity
    {
        Common,
        Rare,
        Elite,
        Star,
        SuperStar
    }

    public enum LearningAbility
    {
        D,
        C,
        B,
        A,
        S
    }

    public enum WeaponType
    {
        Smg,
        Ar,
        Sniper,
        Shotgun,
        Lmg,
        Marksman
    }

    public enum TacticType
    {
        Aggressive,
        Stable,
        Balanced
    }

    public enum LootPreferenceType
    {
        CloseRange,
        Rifle,
        LongRange,
        Balanced
    }

    public enum TrainingFocusType
    {
        Shooting,
        Weapon,
        Role,
        Map,
        Tactic,
        Teamwork,
        Stamina,
        Mental,
        Review
    }

    public enum OpponentStyleType
    {
        AggressiveRush,
        ZoneControl,
        SniperNest,
        VeteranBalanced
    }

    public enum MidMatchDecisionType
    {
        ChaseAirdrop,
        HoldEdge,
        HuntSolo,
        ProtectPlacement
    }

    [Serializable]
    public sealed class PlayerData
    {
        public string playerId;
        public string displayName;
        public PlayerRarity rarity;
        public PlayerRole preferredRole;
        public PlayerRole assignedRole;
        public TrainingFocusType trainingFocus = TrainingFocusType.Shooting;
        public LearningAbility learningAbility;
        public string styleTag;
        public NaturalAttributes natural = new NaturalAttributes();
        public GrowthAttributes growth = new GrowthAttributes();
        public PlayerState state = new PlayerState();
        public Dictionary<WeaponType, int> weaponMastery = new Dictionary<WeaponType, int>();
        public Dictionary<PlayerRole, int> roleMastery = new Dictionary<PlayerRole, int>();
        public Dictionary<PlayerRole, int> roleAptitude = new Dictionary<PlayerRole, int>();
        public Dictionary<TacticType, int> tacticUnderstanding = new Dictionary<TacticType, int>();

        public void SetWeaponMastery(WeaponType type, int value)
        {
            weaponMastery[type] = PlayerAttributeUtility.ClampToScore(value);
        }

        public void SetRoleMastery(PlayerRole role, int value)
        {
            roleMastery[role] = PlayerAttributeUtility.ClampToScore(value);
        }

        public void SetRoleAptitude(PlayerRole role, int value)
        {
            roleAptitude[role] = PlayerAttributeUtility.ClampToScore(value);
        }

        public void SetTacticUnderstanding(TacticType tactic, int value)
        {
            tacticUnderstanding[tactic] = PlayerAttributeUtility.ClampToScore(value);
        }
    }

    [Serializable]
    public sealed class NaturalAttributes
    {
        public int awareness;
        public int reaction;
        public int communication;
        public int pressureResistance;
    }

    [Serializable]
    public sealed class GrowthAttributes
    {
        public int brMastery;
        public int mapMastery;
        public int shooting;
        public int matchExperience;
        public int staminaBase;
        public int teamChemistry;
    }

    [Serializable]
    public sealed class PlayerState
    {
        public int morale = 50;
        public int currentStamina = 100;
        public int mindset = 50;
    }

    public static class PlayerAttributeUtility
    {
        public static float GetLearningMultiplier(LearningAbility ability)
        {
            switch (ability)
            {
                case LearningAbility.S:
                    return 1.20f;
                case LearningAbility.A:
                    return 1.12f;
                case LearningAbility.B:
                    return 1.06f;
                case LearningAbility.D:
                    return 0.95f;
                default:
                    return 1.00f;
            }
        }

        public static float GetMoraleModifier(int morale)
        {
            if (morale >= 80)
            {
                return 1.03f;
            }

            if (morale >= 50)
            {
                return 1.00f;
            }

            if (morale >= 30)
            {
                return 0.95f;
            }

            return 0.88f;
        }

        public static float GetTrainingStaminaModifier(int stamina)
        {
            if (stamina >= 80)
            {
                return 1.10f;
            }

            if (stamina >= 50)
            {
                return 1.00f;
            }

            if (stamina >= 30)
            {
                return 0.90f;
            }

            return 0.75f;
        }

        public static float GetLateMatchStaminaModifier(int stamina)
        {
            if (stamina >= 80)
            {
                return 1.00f;
            }

            if (stamina >= 50)
            {
                return 0.97f;
            }

            if (stamina >= 30)
            {
                return 0.90f;
            }

            return 0.78f;
        }

        public static int GetWeaponMastery(PlayerData player, WeaponType type)
        {
            int value;
            return player.weaponMastery != null && player.weaponMastery.TryGetValue(type, out value) ? value : 0;
        }

        public static int GetRoleMastery(PlayerData player, PlayerRole role)
        {
            int value;
            return player.roleMastery != null && player.roleMastery.TryGetValue(role, out value) ? value : 0;
        }

        public static int GetRoleAptitude(PlayerData player, PlayerRole role)
        {
            int value;
            return player.roleAptitude != null && player.roleAptitude.TryGetValue(role, out value) ? value : 45;
        }

        public static PlayerRole GetActiveRole(PlayerData player)
        {
            return player == null ? PlayerRole.Assault : player.assignedRole;
        }

        public static int GetRoleEffectiveness(PlayerData player, PlayerRole role)
        {
            var mastery = GetRoleMastery(player, role);
            var aptitude = GetRoleAptitude(player, role);
            return ClampToScore((int)(mastery * 0.55f + aptitude * 0.45f));
        }

        public static int GetTacticUnderstanding(PlayerData player, TacticType tactic)
        {
            int value;
            return player.tacticUnderstanding != null && player.tacticUnderstanding.TryGetValue(tactic, out value) ? value : 0;
        }

        public static int ClampToScore(int value)
        {
            if (value < 0) return 0;
            if (value > 100) return 100;
            return value;
        }
    }
}
