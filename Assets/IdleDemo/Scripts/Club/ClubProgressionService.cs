using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Club
{
    public sealed class ObjectiveClaimState
    {
        public bool teamClaimed;
        public bool recruitClaimed;
        public bool commercialClaimed;
        public bool tournamentClaimed;
    }

    public sealed class ObjectiveClaimResult
    {
        public bool claimedAny;
        public readonly List<string> messages = new List<string>();
    }

    public readonly struct CommercialTickReward
    {
        public readonly int funds;
        public readonly int reputation;
        public readonly int fans;

        public CommercialTickReward(int funds, int reputation, int fans)
        {
            this.funds = funds;
            this.reputation = reputation;
            this.fans = fans;
        }
    }

    public sealed class TournamentRewardResult
    {
        public int fundsGained;
        public int reputationGained;
        public int fansGained;
        public int trainingPointsGained;
        public int dataPointsGained;
        public int tryoutTicketsGained;
        public bool trophyGained;
    }

    public sealed class ClubProgressionService
    {
        public bool TrySpendTrainingPoints(ClubState club, int cost)
        {
            if (club == null || club.trainingPoints < cost)
            {
                return false;
            }

            club.trainingPoints = Math.Max(0, club.trainingPoints - cost);
            return true;
        }

        public void AddTrainingPoints(ClubState club, int amount)
        {
            club.trainingPoints = Math.Max(0, club.trainingPoints + amount);
        }

        public void AddFriendshipPoints(ClubState club, int amount)
        {
            club.friendshipPoints = Math.Max(0, club.friendshipPoints + amount);
        }

        public bool TrySpendDataPoints(ClubState club, int cost)
        {
            if (club == null || club.dataPoints < cost)
            {
                return false;
            }

            club.dataPoints = Math.Max(0, club.dataPoints - cost);
            return true;
        }

        public ObjectiveClaimResult ClaimCompletedObjectives(
            ClubState club,
            ObjectiveClaimState state,
            bool hasFullTeam,
            bool hasRecruit,
            bool hasCommercialTicks,
            bool hasTournament)
        {
            var result = new ObjectiveClaimResult();
            if (!state.teamClaimed && hasFullTeam)
            {
                state.teamClaimed = true;
                AddTrainingPoints(club, 6);
                result.claimedAny = true;
                result.messages.Add("目标完成：满编一支4人队伍，训练点 +6。");
            }

            if (!state.recruitClaimed && hasRecruit)
            {
                state.recruitClaimed = true;
                club.reputation = Math.Max(0, club.reputation + 20);
                club.tryoutTickets = Math.Max(0, club.tryoutTickets + 1);
                result.claimedAny = true;
                result.messages.Add("目标完成：完成一次招募/签约，声望 +20，试训券 +1。");
            }

            if (!state.commercialClaimed && hasCommercialTicks)
            {
                state.commercialClaimed = true;
                club.funds = Math.Max(0, club.funds + 600);
                club.fans = Math.Max(0, club.fans + 120);
                result.claimedAny = true;
                result.messages.Add("目标完成：完成3次商业赛挂机，资金 +600，粉丝 +120。");
            }

            if (!state.tournamentClaimed && hasTournament)
            {
                state.tournamentClaimed = true;
                club.dataPoints = Math.Max(0, club.dataPoints + 10);
                AddFriendshipPoints(club, 5);
                result.claimedAny = true;
                result.messages.Add("目标完成：参加一次大型比赛，数据点 +10，友情点 +5。");
            }

            return result;
        }

        public CommercialTickReward ApplyCommercialMatchTick(ClubState club)
        {
            var funds = 80 + club.reputation / 10;
            club.funds = Math.Max(0, club.funds + funds);
            club.reputation = Math.Max(0, club.reputation + 3);
            club.fans = Math.Max(0, club.fans + 12);
            return new CommercialTickReward(funds, 3, 12);
        }

        public TournamentRewardResult ApplyMajorTournamentResult(ClubState club, MatchSimulationResult result)
        {
            var rewards = CalculateMajorTournamentReward(result);

            club.matchesPlayed++;
            club.day = Math.Max(club.day, 1 + club.matchesPlayed / 2);
            club.bestRank = Math.Min(club.bestRank, result.rank);
            club.funds = Math.Max(0, club.funds + rewards.fundsGained);
            club.reputation = Math.Max(0, club.reputation + rewards.reputationGained);
            club.fans = Math.Max(0, club.fans + rewards.fansGained);
            AddTrainingPoints(club, rewards.trainingPointsGained);
            club.dataPoints = Math.Max(0, club.dataPoints + rewards.dataPointsGained);
            club.tryoutTickets = Math.Max(0, club.tryoutTickets + rewards.tryoutTicketsGained);

            if (rewards.trophyGained)
            {
                club.trophies = Math.Max(0, club.trophies + 1);
            }

            return rewards;
        }

        public TournamentRewardResult CalculateMajorTournamentReward(MatchSimulationResult result)
        {
            var rank = result == null ? 16 : result.rank;
            return new TournamentRewardResult
            {
                fundsGained = 600 + Math.Max(0, 10 - rank) * 90,
                reputationGained = 30 + Math.Max(0, 10 - rank) * 6,
                fansGained = 80 + Math.Max(0, 12 - rank) * 12,
                trainingPointsGained = 12,
                dataPointsGained = 10,
                tryoutTicketsGained = CalculateMajorTournamentTryoutTickets(rank),
                trophyGained = result != null && result.booyah
            };
        }

        public int CalculateMajorTournamentTryoutTickets(int rank)
        {
            var tickets = 1;
            if (rank <= 8)
            {
                tickets++;
            }

            if (rank <= 4)
            {
                tickets++;
            }

            return tickets;
        }

        public string GetClubRating(ClubState club)
        {
            var score = club.reputation + club.fans / 4 + club.trophies * 120 + Math.Max(0, 16 - club.bestRank) * 18;
            if (score >= 900) return "S";
            if (score >= 620) return "A";
            if (score >= 380) return "B";
            if (score >= 180) return "C";
            return "D";
        }

        public int GetTeamLimit(ClubState club)
        {
            var rating = GetClubRating(club);
            if (rating == "S") return 5;
            if (rating == "A") return 4;
            if (rating == "B") return 3;
            if (rating == "C") return 2;
            return 1;
        }

        public void RefreshClubLevel(ClubState club)
        {
            var rating = GetClubRating(club);
            club.clubLevel = rating == "S" ? 5 : rating == "A" ? 4 : rating == "B" ? 3 : rating == "C" ? 2 : 1;
        }
    }
}
