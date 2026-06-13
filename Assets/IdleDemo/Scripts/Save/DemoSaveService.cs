using System.Collections.Generic;
using System.IO;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.Ranked;
using UnityEngine;

namespace IdleDemo.Save
{
    public sealed class DemoSaveService
    {
        private const string SaveFileName = "idle_demo_save.json";

        public string SavePath
        {
            get { return Path.Combine(Application.persistentDataPath, SaveFileName); }
        }

        public void Save(
            ClubState club,
            List<PlayerData> players,
            List<TeamSaveData> teamStates = null,
            int selectedTeamIndex = 0,
            int majorTournamentSeason = 1,
            bool majorTournamentAvailable = true,
            RankedState rankedState = null)
        {
            var data = new DemoSaveData
            {
                clubName = club.clubName,
                day = club.day,
                funds = club.funds,
                reputation = club.reputation,
                fans = club.fans,
                dataPoints = club.dataPoints,
                trainingPoints = club.trainingPoints,
                tryoutTickets = club.tryoutTickets,
                playerFragments = club.playerFragments,
                friendshipPoints = club.friendshipPoints,
                trophies = club.trophies,
                matchesPlayed = club.matchesPlayed,
                bestRank = club.bestRank,
                recruitCount = club.recruitCount,
                selectedTeamIndex = selectedTeamIndex,
                majorTournamentSeason = majorTournamentSeason,
                majorTournamentAvailable = majorTournamentAvailable
            };

            foreach (var player in players)
            {
                data.ownedPlayerIds.Add(player.playerId);
                data.playerStates.Add(new PlayerSaveData
                {
                    playerId = player.playerId,
                    assignedRole = player.assignedRole,
                    trainingFocus = player.trainingFocus
                });
            }

            if (teamStates != null)
            {
                data.teamStates.AddRange(teamStates);
            }

            if (rankedState != null)
            {
                data.ranked = new RankedSaveData
                {
                    score = rankedState.score,
                    tierName = rankedState.tierName,
                    tierProgress = rankedState.tierProgress,
                    totalTicks = rankedState.totalTicks,
                    matchesPlayed = rankedState.matchesPlayed,
                    winStreak = rankedState.winStreak
                };
                if (rankedState.recentEvents != null)
                {
                    foreach (var evt in rankedState.recentEvents)
                    {
                        data.ranked.recentEvents.Add(new RankedEventSummarySaveData
                        {
                            eventType = evt.eventType,
                            description = evt.description,
                            scoreChange = evt.scoreChange,
                            fansChange = evt.fansChange,
                            fundsChange = evt.fundsChange,
                            heatChange = evt.heatChange,
                            timestamp = evt.timestamp
                        });
                    }
                }
            }

            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        }

        public bool TryLoad(out DemoSaveData data)
        {
            data = null;
            if (!File.Exists(SavePath))
            {
                return false;
            }

            var json = File.ReadAllText(SavePath);
            data = JsonUtility.FromJson<DemoSaveData>(json);
            return data != null;
        }

        public void Delete()
        {
            if (File.Exists(SavePath))
            {
                File.Delete(SavePath);
            }
        }

        public RankedState LoadRankedState(DemoSaveData data)
        {
            if (data == null || data.ranked == null)
            {
                return null;
            }

            var state = new RankedState
            {
                score = data.ranked.score,
                tierName = data.ranked.tierName,
                tierProgress = data.ranked.tierProgress,
                totalTicks = data.ranked.totalTicks,
                matchesPlayed = data.ranked.matchesPlayed,
                winStreak = data.ranked.winStreak
            };

            if (data.ranked.recentEvents != null)
            {
                foreach (var evt in data.ranked.recentEvents)
                {
                    state.recentEvents.Add(new RankedEventSummary
                    {
                        eventType = evt.eventType,
                        description = evt.description,
                        scoreChange = evt.scoreChange,
                        fansChange = evt.fansChange,
                        fundsChange = evt.fundsChange,
                        heatChange = evt.heatChange,
                        timestamp = evt.timestamp
                    });
                }
            }

            return state;
        }
    }
}
