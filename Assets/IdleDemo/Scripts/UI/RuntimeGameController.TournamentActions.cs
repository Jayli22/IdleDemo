using System.Collections.Generic;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.Gameplay;
using IdleDemo.Share;
using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void RefreshMajorTournamentNow()
        {
            if (!majorTournamentAvailable)
            {
                majorTournamentSeason++;
            }

            majorTournamentTimer = 0f;
            majorTournamentAvailable = true;
            AddLog("Debug：大型比赛倒计时已刷新，赛季杯 S" + majorTournamentSeason + " 现在可参加。");
        }

        private string BuildObjectiveText()
        {
            return homeObjectivePresenter.BuildObjectiveText(new ClubHomeObjectiveContext
            {
                club = club,
                hasFullTeam = HasFullTeam(),
                hasMatchReport = lastReport != null,
                recruitObjectiveCompleted = club.recruitCount > 0 || players.Count > 4,
                commercialTicks = objectiveCommercialTicks,
                teamClaimed = objectiveTeamClaimed,
                recruitClaimed = objectiveRecruitClaimed,
                commercialClaimed = objectiveCommercialClaimed,
                tournamentClaimed = objectiveTournamentClaimed,
                majorTournamentSeason = majorTournamentSeason,
                rankedState = rankedState
            });
        }

        private void ClaimCompletedObjectives()
        {
            var claimState = new ObjectiveClaimState
            {
                teamClaimed = objectiveTeamClaimed,
                recruitClaimed = objectiveRecruitClaimed,
                commercialClaimed = objectiveCommercialClaimed,
                tournamentClaimed = objectiveTournamentClaimed
            };
            var result = clubProgressionService.ClaimCompletedObjectives(
                club,
                claimState,
                HasFullTeam(),
                club.recruitCount > 0 || players.Count > 4,
                objectiveCommercialTicks >= 3,
                club.matchesPlayed > 0);

            objectiveTeamClaimed = claimState.teamClaimed;
            objectiveRecruitClaimed = claimState.recruitClaimed;
            objectiveCommercialClaimed = claimState.commercialClaimed;
            objectiveTournamentClaimed = claimState.tournamentClaimed;

            foreach (var message in result.messages)
            {
                AddLog(message);
            }

            if (!result.claimedAny)
            {
                AddLog("暂无可领取目标奖励。");
            }
        }

        private bool HasFullTeam()
        {
            return teamRosterService.HasFullTeam(teams, players);
        }

        private void OpenMajorTournamentConfig()
        {
            EnsureTeams();
            ResetSelectedTeamRolesToRecommended();
            selectedOpponentStyle = majorTournamentPlayService.GetSeasonOpponentStyle(majorTournamentSeason, club.matchesPlayed);
            reportModeOpen = false;
            currentPage = Page.Match;
            scrollPosition = Vector2.zero;
            AddLog("进入大型比赛队伍配置：本轮对手为“" + DescribeOpponentStyle(selectedOpponentStyle) + "”，请确认队伍、战术、赛中决策和队员定位。");
        }

        private void OpenLatestReport()
        {
            if (lastReport == null)
            {
                AddLog("暂无战报。先确认阵容并参加一场大型比赛。");
                OpenMajorTournamentConfig();
                return;
            }

            reportModeOpen = true;
            selectedReportTab = ReportTab.Overview;
            currentPage = Page.Match;
            scrollPosition = Vector2.zero;
            MarkUguiDirty();
        }

        private void PlayMatch()
        {
            if (majorTournamentGenerationActive)
            {
                AddLog("大型比赛正在生成中：对局回放模拟已在后台运行，完成后会自动进入战报。", false);
                currentPage = Page.Match;
                return;
            }

            PendingMajorTournamentMatch request;
            if (!TryCreateMajorTournamentRequest(out request))
            {
                return;
            }

            StartMajorTournamentGeneration(request);
        }

        private void PlayMatchSynchronouslyForAutomation()
        {
            PendingMajorTournamentMatch request;
            if (!TryCreateMajorTournamentRequest(out request))
            {
                return;
            }

            var playResult = majorTournamentPlayService.Play(
                club,
                request.lineup,
                request.season,
                request.tactic,
                request.lootPreference,
                request.midMatchDecision,
                request.opponentStyle,
                request.isFirstMatch,
                request.previousWeaknessTags);
            ApplyMajorTournamentPlayResult(playResult, request);
        }

        private bool TryCreateMajorTournamentRequest(out PendingMajorTournamentMatch request)
        {
            request = null;
            if (!majorTournamentAvailable)
            {
                AddLog("大型比赛尚未开放，约 " + GetMajorTournamentRemainingSeconds().ToString("0") + " 秒后刷新。队伍挂机会继续产出。");
                currentPage = Page.Match;
                return false;
            }

            var selectedTeam = GetSelectedTeam();
            var lineup = selectedTeam == null ? new List<PlayerData>() : GetTeamPlayers(selectedTeam);
            if (lineup.Count < TeamSize)
            {
                AddLog("大型比赛需要选择一支满编 4 人队伍。请先到队伍页编成。");
                currentPage = Page.Teams;
                return false;
            }

            request = new PendingMajorTournamentMatch
            {
                teamName = selectedTeam == null ? "参赛队伍" : selectedTeam.teamName,
                lineup = new List<PlayerData>(lineup),
                simulationLineup = MajorTournamentPlayService.CloneLineupForSimulation(lineup),
                season = majorTournamentSeason,
                matchesPlayed = club.matchesPlayed,
                firstBooyahEligible = club.trophies == 0,
                tactic = selectedTactic,
                lootPreference = selectedLoot,
                midMatchDecision = selectedMidMatchDecision,
                opponentStyle = selectedOpponentStyle,
                startedAt = Time.unscaledTime,
                isFirstMatch = club.matchesPlayed == 0,
                previousWeaknessTags = lastReport != null ? new List<WeaknessTag>(lastReport.currentWeaknessTags) : new List<WeaknessTag>()
            };
            return true;
        }

        private void StartMajorTournamentGeneration(PendingMajorTournamentMatch request)
        {
            pendingMajorTournamentMatch = request;
            majorTournamentGenerationActive = true;
            reportModeOpen = false;
            currentPage = Page.Match;
            AddLog(request.teamName + " 开始生成大型比赛：对局回放模拟转入后台，界面会保持响应。", false);
            pendingMajorTournamentTask = System.Threading.Tasks.Task.Run(delegate
            {
                var service = new MajorTournamentPlayService();
                return service.Simulate(
                    request.simulationLineup,
                    request.season,
                    request.matchesPlayed,
                    request.firstBooyahEligible,
                    request.tactic,
                    request.lootPreference,
                    request.midMatchDecision,
                    request.opponentStyle,
                    request.isFirstMatch,
                    request.previousWeaknessTags);
            });
        }

        private void UpdateMajorTournamentGeneration()
        {
            if (!majorTournamentGenerationActive || pendingMajorTournamentTask == null || !pendingMajorTournamentTask.IsCompleted)
            {
                return;
            }

            var completedTask = pendingMajorTournamentTask;
            var request = pendingMajorTournamentMatch;
            pendingMajorTournamentTask = null;
            pendingMajorTournamentMatch = null;
            majorTournamentGenerationActive = false;

            if (completedTask.IsFaulted)
            {
                var exception = completedTask.Exception == null ? null : completedTask.Exception.GetBaseException();
                if (exception != null)
                {
                    Debug.LogException(exception);
                }

                AddLog("大型比赛生成失败：" + (exception == null ? "未知错误" : exception.Message));
                currentPage = Page.Match;
                return;
            }

            if (completedTask.IsCanceled)
            {
                AddLog("大型比赛生成已取消。");
                currentPage = Page.Match;
                return;
            }

            ApplyMajorTournamentPlayResult(completedTask.Result, request);
        }

        private void ApplyMajorTournamentPlayResult(MajorTournamentPlayResult playResult, PendingMajorTournamentMatch request)
        {
            if (playResult == null || playResult.setup == null || playResult.simulationResult == null || playResult.report == null)
            {
                AddLog("大型比赛生成失败：结果数据不完整。");
                currentPage = Page.Match;
                return;
            }

            playResult.rewards = majorTournamentPlayService.ApplyProgression(club, request == null ? null : request.lineup, playResult.simulationResult);

            var setup = playResult.setup;
            lastRealtimeBattle = playResult.realtimeBattle;
            lastResult = playResult.simulationResult;
            lastReport = playResult.report;
            lastShareTeam = setup.team;
            reportModeOpen = true;
            selectedReportTab = ReportTab.Realtime;
            matchPlaybackActive = true;
            matchPlaybackTimer = 0f;
            matchPlaybackFrameIndex = 0;
            realtimeBattleActive = true;
            realtimeBattlePlaybackTime = 0f;
            realtimeBattleSnapshotIndex = 0;
            realtimeBattleSpeed = RealtimeBattlePlaybackSpeed;
            currentShareTrigger = playResult.shareTrigger;
            currentShareCard = null;
            var rewards = playResult.rewards;

            majorTournamentAvailable = false;
            majorTournamentTimer = 0f;
            var teamName = request == null ? "参赛队伍" : request.teamName;
            var season = request == null ? majorTournamentSeason : request.season;
            AddLog(teamName + " 完成大型比赛 S" + season + "：难度 "
                   + setup.enemyDifficulty + "，排名 " + lastResult.rank + "/16，击倒 " + lastResult.kills
                   + "，对手 " + DescribeOpponentStyle(request == null ? selectedOpponentStyle : request.opponentStyle)
                   + "，决策 " + DescribeMidMatchDecision(request == null ? selectedMidMatchDecision : request.midMatchDecision)
                   + "，试训券 +" + rewards.tryoutTicketsGained + "，获得大量资金、声望和选手成长。");
            if (playResult.timing != null)
            {
                var wallMs = request == null ? 0 : Mathf.RoundToInt((Time.unscaledTime - request.startedAt) * 1000f);
                var timingSummary = playResult.timing.BuildSummary() + " / wall " + wallMs + "ms";
                AddLog("大型比赛生成耗时：" + timingSummary, false);
                Debug.Log("IdleDemo major tournament generation: " + timingSummary);
            }

            if (currentShareTrigger != null && currentShareTrigger.triggerType != ShareTriggerType.None)
            {
                currentShareSource = ShareModalSource.MatchReport;
                AddLog("本场触发可分享高光：" + currentShareTrigger.triggerType + " / " + DescribeShareCardType(currentShareTrigger.cardType) + "。可在赛事页点击“分享战报”手动生成。");
            }

            currentPage = Page.Match;
        }
    }
}
