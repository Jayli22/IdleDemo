using IdleDemo.Club;
using IdleDemo.Ranked;
using IdleDemo.Save;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void SaveGame()
        {
            saveService.Save(
                club,
                players,
                BuildTeamSaveData(),
                selectedTeamIndex,
                majorTournamentSeason,
                majorTournamentAvailable,
                rankedState);
            AddLog("已保存本地 Demo 存档：" + saveService.SavePath);
        }

        private void ResetSave()
        {
            saveService.Delete();
            AddLog("已删除本地存档。重新打开场景会回到初始 Demo 状态。");
        }

        private void TryLoad()
        {
            DemoSaveData data;
            if (!saveService.TryLoad(out data))
            {
                return;
            }
            club.clubName = data.clubName;
            club.day = data.day;
            club.funds = data.funds;
            club.reputation = data.reputation;
            club.fans = data.fans;
            club.dataPoints = data.dataPoints;
            club.trainingPoints = data.trainingPoints;
            club.tryoutTickets = data.tryoutTickets;
            club.playerFragments = data.playerFragments;
            club.friendshipPoints = data.friendshipPoints;
            club.trophies = data.trophies;
            club.matchesPlayed = data.matchesPlayed;
            club.bestRank = data.bestRank <= 0 ? 16 : data.bestRank;
            club.recruitCount = data.recruitCount;
            selectedTeamIndex = data.selectedTeamIndex;
            if (data.majorTournamentSeason <= 0)
            {
                majorTournamentSeason = 1;
                majorTournamentAvailable = true;
            }
            else
            {
                majorTournamentSeason = data.majorTournamentSeason;
                majorTournamentAvailable = data.majorTournamentAvailable;
            }
            if (data.playerStates != null)
            {
                foreach (var state in data.playerStates)
                {
                    var player = players.Find(p => p.playerId == state.playerId);
                    if (player == null)
                    {
                        continue;
                    }
                    player.assignedRole = state.assignedRole;
                    player.trainingFocus = state.trainingFocus;
                }
            }
            if (data.teamStates != null && data.teamStates.Count > 0)
            {
                teams.Clear();
                foreach (var teamState in data.teamStates)
                {
                    var team = new ManagedTeam
                    {
                        teamName = string.IsNullOrEmpty(teamState.teamName) ? "队伍" + (teams.Count + 1) : teamState.teamName,
                        actionType = teamState.actionType == (int)TeamActionType.CommercialMatch ? TeamActionType.CommercialMatch : TeamActionType.Training,
                        completedTicks = teamState.completedTicks
                    };
                    foreach (var playerId in teamState.playerIds)
                    {
                        if (!string.IsNullOrEmpty(playerId))
                        {
                            team.playerIds.Add(playerId);
                        }
                    }
                    teams.Add(team);
                }
            }
            var loadedRanked = saveService.LoadRankedState(data);
            if (loadedRanked != null)
            {
                rankedState = loadedRanked;
            }
        }
    }
}
