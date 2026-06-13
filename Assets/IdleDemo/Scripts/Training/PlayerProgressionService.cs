using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Training
{
    public readonly struct TrainingStateResult
    {
        public readonly bool fatigued;
        public readonly bool hotHand;

        public TrainingStateResult(bool fatigued, bool hotHand)
        {
            this.fatigued = fatigued;
            this.hotHand = hotHand;
        }
    }

    public sealed class PlayerProgressionService
    {
        public void ApplyAssaultTrainingBonus(PlayerData player)
        {
            player.growth.shooting = ClampScore(player.growth.shooting + 3);
            player.SetWeaponMastery(WeaponType.Smg, PlayerAttributeUtility.GetWeaponMastery(player, WeaponType.Smg) + 4);
        }

        public void ApplySniperTrainingBonus(PlayerData player)
        {
            player.SetWeaponMastery(WeaponType.Sniper, PlayerAttributeUtility.GetWeaponMastery(player, WeaponType.Sniper) + 5);
            player.growth.mapMastery = ClampScore(player.growth.mapMastery + 2);
        }

        public void ApplyFocusedTrainingEffects(PlayerData player, TacticType selectedTactic)
        {
            var activeRole = PlayerAttributeUtility.GetActiveRole(player);
            switch (player.trainingFocus)
            {
                case TrainingFocusType.Shooting:
                    player.growth.shooting = ClampScore(player.growth.shooting + 3);
                    break;
                case TrainingFocusType.Weapon:
                    var weapon = GetRecommendedWeapon(activeRole);
                    player.SetWeaponMastery(weapon, PlayerAttributeUtility.GetWeaponMastery(player, weapon) + 5);
                    break;
                case TrainingFocusType.Role:
                    player.SetRoleMastery(activeRole, PlayerAttributeUtility.GetRoleMastery(player, activeRole) + 4);
                    break;
                case TrainingFocusType.Map:
                    player.growth.mapMastery = ClampScore(player.growth.mapMastery + 4);
                    break;
                case TrainingFocusType.Tactic:
                    player.SetTacticUnderstanding(selectedTactic, PlayerAttributeUtility.GetTacticUnderstanding(player, selectedTactic) + 4);
                    break;
                case TrainingFocusType.Teamwork:
                    player.growth.teamChemistry = ClampScore(player.growth.teamChemistry + 4);
                    break;
                case TrainingFocusType.Stamina:
                    player.growth.staminaBase = ClampScore(player.growth.staminaBase + 1);
                    player.state.currentStamina = ClampScore(player.state.currentStamina + 24);
                    break;
                case TrainingFocusType.Mental:
                    player.state.morale = ClampScore(player.state.morale + 10);
                    player.state.mindset = ClampScore(player.state.mindset + 8);
                    break;
                case TrainingFocusType.Review:
                    player.growth.matchExperience = ClampScore(player.growth.matchExperience + 3);
                    player.SetTacticUnderstanding(selectedTactic, PlayerAttributeUtility.GetTacticUnderstanding(player, selectedTactic) + 2);
                    break;
            }
        }

        public TrainingStateResult ApplyPostTrainingState(PlayerData player, int clubDay)
        {
            player.state.currentStamina = Math.Max(20, player.state.currentStamina - 6);
            if (player.state.currentStamina <= 35)
            {
                player.state.morale = ClampScore(player.state.morale - 2);
                return new TrainingStateResult(true, false);
            }

            if ((player.growth.matchExperience + clubDay + player.displayName.Length) % 5 == 0)
            {
                player.state.morale = ClampScore(player.state.morale + 4);
                player.growth.shooting = ClampScore(player.growth.shooting + (player.trainingFocus == TrainingFocusType.Shooting ? 1 : 0));
                return new TrainingStateResult(false, true);
            }

            return new TrainingStateResult(false, false);
        }

        public void ApplyTeamTraining(List<PlayerData> players)
        {
            foreach (var player in players)
            {
                player.growth.teamChemistry = ClampScore(player.growth.teamChemistry + 2);
            }
        }

        public void ApplyTeamRecovery(List<PlayerData> players)
        {
            foreach (var player in players)
            {
                player.state.currentStamina = ClampScore(player.state.currentStamina + 20);
                player.state.morale = ClampScore(player.state.morale + 5);
            }
        }

        public void ApplyIdleTrainingFocus(PlayerData player, TacticType selectedTactic)
        {
            var activeRole = PlayerAttributeUtility.GetActiveRole(player);
            switch (player.trainingFocus)
            {
                case TrainingFocusType.Shooting:
                    player.growth.shooting = ClampScore(player.growth.shooting + 1);
                    break;
                case TrainingFocusType.Weapon:
                    var weapon = GetRecommendedWeapon(activeRole);
                    player.SetWeaponMastery(weapon, PlayerAttributeUtility.GetWeaponMastery(player, weapon) + 1);
                    break;
                case TrainingFocusType.Role:
                    player.SetRoleMastery(activeRole, PlayerAttributeUtility.GetRoleMastery(player, activeRole) + 1);
                    break;
                case TrainingFocusType.Map:
                    player.growth.mapMastery = ClampScore(player.growth.mapMastery + 1);
                    break;
                case TrainingFocusType.Tactic:
                    player.SetTacticUnderstanding(selectedTactic, PlayerAttributeUtility.GetTacticUnderstanding(player, selectedTactic) + 1);
                    break;
                case TrainingFocusType.Teamwork:
                    player.growth.teamChemistry = ClampScore(player.growth.teamChemistry + 1);
                    break;
                case TrainingFocusType.Stamina:
                    player.state.currentStamina = ClampScore(player.state.currentStamina + 3);
                    break;
                case TrainingFocusType.Mental:
                    player.state.morale = ClampScore(player.state.morale + 2);
                    player.state.mindset = ClampScore(player.state.mindset + 1);
                    break;
                case TrainingFocusType.Review:
                    player.growth.matchExperience = ClampScore(player.growth.matchExperience + 1);
                    break;
            }
        }

        public void ApplyCommercialMatchPlayerTick(PlayerData player)
        {
            player.growth.matchExperience = ClampScore(player.growth.matchExperience + 1);
            player.state.currentStamina = Math.Max(25, player.state.currentStamina - 2);
        }

        public void ApplyMajorTournamentGrowth(List<PlayerData> players, MatchSimulationResult result)
        {
            foreach (var player in players)
            {
                player.growth.matchExperience = ClampScore(player.growth.matchExperience + (result.rank <= 4 ? 5 : 3));
                player.growth.brMastery = ClampScore(player.growth.brMastery + (result.rank <= 4 ? 3 : 1));
                var activeRole = PlayerAttributeUtility.GetActiveRole(player);
                player.SetRoleMastery(activeRole, PlayerAttributeUtility.GetRoleMastery(player, activeRole) + 2);
                player.state.currentStamina = Math.Max(20, player.state.currentStamina - 12);
                player.state.morale = ClampScore(player.state.morale + (result.rank <= 4 ? 5 : -3));
            }
        }

        public static WeaponType GetRecommendedWeapon(PlayerRole role)
        {
            switch (role)
            {
                case PlayerRole.Assault:
                    return WeaponType.Smg;
                case PlayerRole.Sniper:
                    return WeaponType.Sniper;
                case PlayerRole.Support:
                    return WeaponType.Lmg;
                default:
                    return WeaponType.Ar;
            }
        }

        private static int ClampScore(int value)
        {
            return PlayerAttributeUtility.ClampToScore(value);
        }
    }
}
