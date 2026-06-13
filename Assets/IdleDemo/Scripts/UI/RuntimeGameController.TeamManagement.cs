using System.Collections.Generic;
using System.Text;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.Gameplay;
using IdleDemo.Save;
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void ProcessIdleActionTick()
        {
            EnsureTeams();
            var result = idleTeamActionService.ProcessTick(club, teams, players, selectedTactic);
            objectiveCommercialTicks += result.commercialTicksCompleted;
            foreach (var message in result.messages)
            {
                AddLog(message, false);
            }
        }

        private void EnsureTeams()
        {
            teamRosterService.EnsureDefaultTeam(teams, players);
            selectedTeamIndex = Mathf.Clamp(selectedTeamIndex, 0, teams.Count - 1);
        }

        private void CreateTeam()
        {
            var limit = GetTeamLimit();
            if (teams.Count >= limit)
            {
                AddLog("新增队伍失败：当前俱乐部评级 " + GetClubRating() + " 最多可拥有 " + limit + " 支队伍。提升评级后可解锁更多队伍栏位。");
                currentPage = Page.Teams;
                return;
            }

            var team = teamRosterService.CreateTeam(teams, players, "队伍" + (teams.Count + 1));
            selectedTeamIndex = teams.Count - 1;
            AddLog("已创建 " + team.teamName + "。当前队伍容量 " + teams.Count + "/" + GetTeamLimit() + "，每支队伍需要 4 名选手才能挂机或参赛。");
            currentPage = Page.Teams;
        }

        private void AutoFillSelectedTeam()
        {
            var team = GetSelectedTeam();
            if (team == null)
            {
                AddLog("自动编成失败：当前没有可操作队伍。");
                return;
            }

            var wasFull = team.playerIds.Count >= TeamSize;
            AutoFillTeam(team);
            AddLog(team.teamName + (wasFull ? " 已满，已按当前选手评分重新自动编成：" : " 已自动编成：") + DescribeTeamRoster(team));
            currentPage = Page.Teams;
        }

        private void AutoFillTeam(ManagedTeam team)
        {
            teamRosterService.AutoFillTeam(team, players);
        }

        private void AddPlayerToSelectedTeam(PlayerData player)
        {
            var team = GetSelectedTeam();
            if (team == null || player == null)
            {
                AddLog("加入队伍失败：当前没有可操作队伍或选手。");
                return;
            }

            var result = teamRosterService.AddPlayerToTeam(team, player, players);
            if (!result.success)
            {
                AddLog(result.message);
                return;
            }

            if (!string.IsNullOrEmpty(result.removedPlayerName))
            {
                AddLog(team.teamName + " 已满，移出 " + result.removedPlayerName + "。");
            }

            AddLog(result.message);
        }

        private void ResetSelectedTeamRolesToRecommended()
        {
            var team = GetSelectedTeam();
            if (team == null)
            {
                AddLog("恢复推荐定位失败：当前没有可操作队伍。");
                return;
            }

            teamRosterService.ResetRolesToRecommended(team, players);
        }

        private void SetSelectedTeamAction(TeamActionType actionType)
        {
            var team = GetSelectedTeam();
            if (team == null)
            {
                AddLog("指派行动失败：当前没有可操作队伍。");
                return;
            }

            team.actionType = actionType;
            AddLog(team.teamName + " 已指派为 " + DescribeTeamAction(actionType) + "。");
            currentPage = Page.Teams;
        }

        private ManagedTeam GetSelectedTeam()
        {
            if (teams.Count == 0)
            {
                return null;
            }

            selectedTeamIndex = Mathf.Clamp(selectedTeamIndex, 0, teams.Count - 1);
            return teams[selectedTeamIndex];
        }

        private List<PlayerData> GetTeamPlayers(ManagedTeam team)
        {
            return teamRosterService.GetTeamPlayers(team, players);
        }

        private PlayerData FindPlayerById(string playerId)
        {
            return players.Find(p => p.playerId == playerId);
        }

        private string DescribeTeamRoster(ManagedTeam team)
        {
            var roster = GetTeamPlayers(team);
            if (roster.Count == 0)
            {
                return "空队伍";
            }

            var sb = new StringBuilder();
            for (var i = 0; i < roster.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(" / ");
                }

                sb.Append(roster[i].displayName);
                sb.Append("(");
                sb.Append(DescribeRole(PlayerAttributeUtility.GetActiveRole(roster[i])));
                sb.Append(")");
            }

            return sb.ToString();
        }

        private static string DescribeTeamAction(TeamActionType actionType)
        {
            return actionType == TeamActionType.CommercialMatch ? "商业赛挂机" : "训练挂机";
        }

        private float GetMajorTournamentRemainingSeconds()
        {
            return Mathf.Max(0f, MajorTournamentIntervalSeconds - majorTournamentTimer);
        }

        private float GetIdleTickRemainingSeconds()
        {
            return Mathf.Max(0f, IdleTickIntervalSeconds - idleTickTimer);
        }

        private List<TeamSaveData> BuildTeamSaveData()
        {
            var data = new List<TeamSaveData>();
            foreach (var team in teams)
            {
                data.Add(new TeamSaveData
                {
                    teamName = team.teamName,
                    actionType = (int)team.actionType,
                    completedTicks = team.completedTicks,
                    playerIds = new List<string>(team.playerIds)
                });
            }

            return data;
        }

        private List<PlayerData> GetLineup()
        {
            var lineup = new List<PlayerData>();
            AddRole(lineup, PlayerRole.Assault);
            AddRole(lineup, PlayerRole.Sniper);
            AddRole(lineup, PlayerRole.Commander);
            AddRole(lineup, PlayerRole.Support);
            while (lineup.Count < 4 && lineup.Count < players.Count)
            {
                var candidate = players[lineup.Count];
                if (!lineup.Contains(candidate))
                {
                    lineup.Add(candidate);
                }
            }

            return lineup;
        }

        private string BuildFallbackLineupText()
        {
            var lineup = GetLineup();
            if (lineup.Count == 0)
            {
                return "暂无阵容";
            }

            var sb = new StringBuilder();
            for (var i = 0; i < lineup.Count; i++)
            {
                if (i > 0)
                {
                    sb.Append(" | ");
                }

                var player = lineup[i];
                sb.Append(player.displayName);
                sb.Append("/");
                sb.Append(DescribeRole(PlayerAttributeUtility.GetActiveRole(player)));
            }

            return sb.ToString();
        }

        private string BuildShareLineupText(ManagedTeam team)
        {
            var roster = GetTeamPlayers(team);
            if (roster.Count == 0)
            {
                return "暂无阵容";
            }

            var sb = new StringBuilder();
            for (var i = 0; i < roster.Count && i < TeamSize; i++)
            {
                if (i > 0)
                {
                    sb.Append(" | ");
                }

                var player = roster[i];
                sb.Append(player.displayName);
                sb.Append("/");
                sb.Append(BuildShareLineupRoleDetail(player));
            }

            return sb.ToString();
        }

        private string BuildShareLineupRoleDetail(PlayerData player)
        {
            var role = PlayerAttributeUtility.GetActiveRole(player);
            switch (role)
            {
                case PlayerRole.Assault:
                    return DescribeRole(role) + " / 枪法" + player.growth.shooting;
                case PlayerRole.Sniper:
                    return DescribeRole(role) + " / 稳定" + player.natural.pressureResistance;
                case PlayerRole.Commander:
                    return DescribeRole(role) + " / 沟通" + player.natural.communication;
                case PlayerRole.Support:
                    return DescribeRole(role) + " / 默契" + player.growth.teamChemistry;
                default:
                    return DescribeRole(role);
            }
        }

        private void AddRole(List<PlayerData> lineup, PlayerRole role)
        {
            var player = players.Find(p => PlayerAttributeUtility.GetActiveRole(p) == role);
            if (player != null && !lineup.Contains(player))
            {
                lineup.Add(player);
            }
        }

        private PlayerData GetSelectedPlayer()
        {
            if (players == null || players.Count == 0)
            {
                return null;
            }

            selectedPlayerIndex = Mathf.Clamp(selectedPlayerIndex, 0, players.Count - 1);
            return players[selectedPlayerIndex];
        }

        private PlayerData FindBestPlayer()
        {
            return teamRosterService.FindBestPlayer(players);
        }

        private static int ScorePlayer(PlayerData player)
        {
            return TeamRosterService.ScorePlayer(player);
        }
    }
}
