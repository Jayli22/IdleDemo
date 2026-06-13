using System.Collections.Generic;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.Ranked;
using IdleDemo.Training;

namespace IdleDemo.Gameplay
{
    public sealed class TrainingActionResult
    {
        public bool success;
        public readonly List<string> messages = new List<string>();
        public RankedProjectionResult rankedProjection;
    }

    public sealed class TrainingActionService
    {
        public const int SingleTrainingCost = 4;
        public const int TeamTrainingCost = 5;
        public const int RecoveryCost = 2;

        private readonly TrainingService trainingService = new TrainingService();
        private readonly PlayerProgressionService playerProgressionService = new PlayerProgressionService();
        private readonly ClubProgressionService clubProgressionService = new ClubProgressionService();
        private readonly RankedEfficiencyProjectionService projectionService = new RankedEfficiencyProjectionService();

        public TrainingActionResult TrainAssault(ClubState club, PlayerData player)
        {
            if (player != null)
            {
                player.trainingFocus = TrainingFocusType.Shooting;
            }

            var result = ApplySingleTraining(club, player, TrainingType.Shooting, "突击手枪法");
            if (result.success)
            {
                playerProgressionService.ApplyAssaultTrainingBonus(player);
            }

            return result;
        }

        public TrainingActionResult TrainSniper(ClubState club, PlayerData player)
        {
            if (player != null)
            {
                player.trainingFocus = TrainingFocusType.Weapon;
            }

            var result = ApplySingleTraining(club, player, TrainingType.WeaponMastery, "狙击手远程压制");
            if (result.success)
            {
                playerProgressionService.ApplySniperTrainingBonus(player);
            }

            return result;
        }

        public TrainingActionResult TrainFocusedPlayer(ClubState club, PlayerData player, TacticType selectedTactic, string label)
        {
            var result = ApplySingleTraining(club, player, GetTrainingType(player), label);
            if (result.success)
            {
                playerProgressionService.ApplyFocusedTrainingEffects(player, selectedTactic);
            }

            return result;
        }

        public TrainingActionResult TrainTeam(ClubState club, List<PlayerData> players)
        {
            var result = SpendTrainingPoints(club, TeamTrainingCost, "团队训练");
            if (!result.success)
            {
                return result;
            }

            playerProgressionService.ApplyTeamTraining(players);
            result.messages.Add("完成团队训练：消耗 " + TeamTrainingCost + " 训练点，全队默契提升。");
            return result;
        }

        public TrainingActionResult RecoverTeam(ClubState club, List<PlayerData> players)
        {
            var result = SpendTrainingPoints(club, RecoveryCost, "体能恢复");
            if (!result.success)
            {
                return result;
            }

            playerProgressionService.ApplyTeamRecovery(players);
            result.messages.Add("体能中心完成恢复：消耗 " + RecoveryCost + " 训练点，全队体能和士气提升。");
            return result;
        }

        public static TrainingType GetTrainingTypeForFocus(TrainingFocusType focus)
        {
            switch (focus)
            {
                case TrainingFocusType.Weapon:
                    return TrainingType.WeaponMastery;
                case TrainingFocusType.Role:
                    return TrainingType.RoleMastery;
                case TrainingFocusType.Map:
                    return TrainingType.MapMastery;
                case TrainingFocusType.Tactic:
                    return TrainingType.TacticUnderstanding;
                case TrainingFocusType.Teamwork:
                    return TrainingType.TeamChemistry;
                case TrainingFocusType.Stamina:
                    return TrainingType.StaminaRecovery;
                case TrainingFocusType.Mental:
                    return TrainingType.MentalCoaching;
                case TrainingFocusType.Review:
                    return TrainingType.MatchReview;
                default:
                    return TrainingType.Shooting;
            }
        }

        private TrainingActionResult ApplySingleTraining(ClubState club, PlayerData player, TrainingType type, string label)
        {
            var result = new TrainingActionResult();
            if (player == null)
            {
                result.messages.Add("当前没有可训练选手。");
                return result;
            }

            result = SpendTrainingPoints(club, SingleTrainingCost, label);
            if (!result.success)
            {
                return result;
            }

            var training = trainingService.Calculate(new TrainingSession
            {
                player = player,
                trainingType = type,
                baseGainPerHour = 1f,
                facilityLevel = club == null ? 1 : club.clubLevel,
                hours = 2f
            });
            var stateResult = playerProgressionService.ApplyPostTrainingState(player, club == null ? 1 : club.day);
            if (stateResult.fatigued)
            {
                result.messages.Add(player.displayName + " 进入疲劳状态，继续训练收益会变得不稳定。");
            }
            else if (stateResult.hotHand)
            {
                result.messages.Add("训练事件：" + player.displayName + " 状态火热，额外找到了手感。");
            }

            result.messages.Add(label + "：消耗 " + SingleTrainingCost + " 训练点，" + training.summary);

            result.rankedProjection = projectionService.CalculateProjection(
                player,
                type,
                TacticType.Stable,
                null);
            if (result.rankedProjection != null)
            {
                result.messages.Add("排位预测：" + result.rankedProjection.summary);
            }

            return result;
        }

        private TrainingActionResult SpendTrainingPoints(ClubState club, int cost, string actionName)
        {
            var result = new TrainingActionResult();
            if (!clubProgressionService.TrySpendTrainingPoints(club, cost))
            {
                var current = club == null ? 0 : club.trainingPoints;
                result.messages.Add(actionName + "失败：训练点不足，需要 " + cost + "，当前 " + current + "。");
                return result;
            }

            result.success = true;
            return result;
        }

        private static TrainingType GetTrainingType(PlayerData player)
        {
            return player == null ? TrainingType.Shooting : GetTrainingTypeForFocus(player.trainingFocus);
        }
    }
}
