using System.Collections.Generic;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.Training;

namespace IdleDemo.Gameplay
{
    public sealed class IdleTeamActionResult
    {
        public int trainingTicksCompleted;
        public int commercialTicksCompleted;
        public readonly List<string> messages = new List<string>();
    }

    public sealed class IdleTeamActionService
    {
        private readonly TeamRosterService teamRosterService = new TeamRosterService();
        private readonly PlayerProgressionService playerProgressionService = new PlayerProgressionService();
        private readonly ClubProgressionService clubProgressionService = new ClubProgressionService();

        public IdleTeamActionResult ProcessTick(
            ClubState club,
            List<ManagedTeam> teams,
            List<PlayerData> players,
            TacticType selectedTactic)
        {
            var result = new IdleTeamActionResult();
            if (teams == null)
            {
                return result;
            }

            foreach (var team in teams)
            {
                var roster = teamRosterService.GetTeamPlayers(team, players);
                if (roster.Count < TeamRosterService.RequiredTeamSize)
                {
                    continue;
                }

                team.completedTicks++;
                if (team.actionType == TeamActionType.Training)
                {
                    ApplyTrainingTick(club, team, roster, selectedTactic, result);
                }
                else
                {
                    ApplyCommercialTick(club, team, roster, result);
                }
            }

            return result;
        }

        private void ApplyTrainingTick(
            ClubState club,
            ManagedTeam team,
            List<PlayerData> roster,
            TacticType selectedTactic,
            IdleTeamActionResult result)
        {
            foreach (var player in roster)
            {
                playerProgressionService.ApplyIdleTrainingFocus(player, selectedTactic);
            }

            clubProgressionService.AddTrainingPoints(club, 1);
            result.trainingTicksCompleted++;
            result.messages.Add(team.teamName + " 完成挂机训练 Tick：" + TeamRosterService.RequiredTeamSize + " 名选手按各自训练方向成长，训练点 +1。");
        }

        private void ApplyCommercialTick(
            ClubState club,
            ManagedTeam team,
            List<PlayerData> roster,
            IdleTeamActionResult result)
        {
            var reward = clubProgressionService.ApplyCommercialMatchTick(club);
            foreach (var player in roster)
            {
                playerProgressionService.ApplyCommercialMatchPlayerTick(player);
            }

            result.commercialTicksCompleted++;
            result.messages.Add(team.teamName + " 完成一轮商业赛挂机：资金 +" + reward.funds + "，声望 +" + reward.reputation + "，粉丝 +" + reward.fans + "。");
        }
    }
}
