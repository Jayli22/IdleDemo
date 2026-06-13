using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Club
{
    public sealed class TeamRosterChangeResult
    {
        public bool success;
        public string message;
        public string removedPlayerName;
    }

    public sealed class TeamRosterService
    {
        public const int RequiredTeamSize = 4;

        public void EnsureDefaultTeam(List<ManagedTeam> teams, List<PlayerData> players)
        {
            if (teams.Count > 0)
            {
                return;
            }

            var team = new ManagedTeam { teamName = "一队" };
            teams.Add(team);
            AutoFillTeam(team, players);
        }

        public ManagedTeam CreateTeam(List<ManagedTeam> teams, List<PlayerData> players, string teamName)
        {
            var team = new ManagedTeam { teamName = teamName };
            teams.Add(team);
            AutoFillTeam(team, players);
            return team;
        }

        public void AutoFillTeam(ManagedTeam team, List<PlayerData> players)
        {
            if (team == null)
            {
                return;
            }

            team.playerIds.Clear();
            while (team.playerIds.Count < RequiredTeamSize && team.playerIds.Count < players.Count)
            {
                var best = FindBestUnassignedTeamPlayer(team, players);
                if (best == null)
                {
                    break;
                }

                best.assignedRole = best.preferredRole;
                team.playerIds.Add(best.playerId);
            }
        }

        public TeamRosterChangeResult AddPlayerToTeam(ManagedTeam team, PlayerData player, List<PlayerData> players)
        {
            if (team == null || player == null)
            {
                return new TeamRosterChangeResult
                {
                    success = false,
                    message = "加入队伍失败：当前没有可操作队伍或选手。"
                };
            }

            if (team.playerIds.Contains(player.playerId))
            {
                return new TeamRosterChangeResult
                {
                    success = false,
                    message = player.displayName + " 已在 " + team.teamName + " 中。"
                };
            }

            string removedName = null;
            if (team.playerIds.Count >= RequiredTeamSize)
            {
                var removed = FindPlayerById(players, team.playerIds[0]);
                removedName = removed == null ? "原队员" : removed.displayName;
                team.playerIds.RemoveAt(0);
            }

            player.assignedRole = player.preferredRole;
            team.playerIds.Add(player.playerId);
            return new TeamRosterChangeResult
            {
                success = true,
                removedPlayerName = removedName,
                message = player.displayName + " 加入 " + team.teamName + "。"
            };
        }

        public void ResetRolesToRecommended(ManagedTeam team, List<PlayerData> players)
        {
            foreach (var player in GetTeamPlayers(team, players))
            {
                player.assignedRole = player.preferredRole;
            }
        }

        public List<PlayerData> GetTeamPlayers(ManagedTeam team, List<PlayerData> players)
        {
            var roster = new List<PlayerData>();
            if (team == null)
            {
                return roster;
            }

            foreach (var playerId in team.playerIds)
            {
                var player = FindPlayerById(players, playerId);
                if (player != null && !roster.Contains(player))
                {
                    roster.Add(player);
                }
            }

            return roster;
        }

        public bool HasFullTeam(List<ManagedTeam> teams, List<PlayerData> players)
        {
            foreach (var team in teams)
            {
                if (GetTeamPlayers(team, players).Count >= RequiredTeamSize)
                {
                    return true;
                }
            }

            return false;
        }

        public PlayerData FindBestPlayer(List<PlayerData> players)
        {
            if (players == null || players.Count == 0)
            {
                return null;
            }

            var best = players[0];
            var bestScore = ScorePlayer(best);
            foreach (var player in players)
            {
                var score = ScorePlayer(player);
                if (score > bestScore)
                {
                    best = player;
                    bestScore = score;
                }
            }

            return best;
        }

        public static int ScorePlayer(PlayerData player)
        {
            return player.growth.shooting + player.growth.brMastery + player.growth.matchExperience + player.natural.awareness;
        }

        private static PlayerData FindBestUnassignedTeamPlayer(ManagedTeam team, List<PlayerData> players)
        {
            PlayerData best = null;
            var bestScore = -1;
            foreach (var player in players)
            {
                if (team.playerIds.Contains(player.playerId))
                {
                    continue;
                }

                var score = ScorePlayer(player) + PlayerAttributeUtility.GetRoleAptitude(player, player.preferredRole);
                if (score > bestScore)
                {
                    best = player;
                    bestScore = score;
                }
            }

            return best;
        }

        private static PlayerData FindPlayerById(List<PlayerData> players, string playerId)
        {
            return players == null ? null : players.Find(p => p.playerId == playerId);
        }
    }
}
