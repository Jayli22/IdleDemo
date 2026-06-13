using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    public sealed class MatchSimulationService
    {
        private readonly MatchScoringService scoringService = new MatchScoringService();

        public MatchSimulationResult Simulate(MatchSetup setup)
        {
            return Simulate(setup, null);
        }

        public MatchSimulationResult Simulate(MatchSetup setup, RealtimeBattleResult realtimeBattle)
        {
            var result = new MatchSimulationResult();
            if (setup == null || setup.team == null || setup.team.players == null || setup.team.players.Count == 0)
            {
                result.rank = 16;
                result.survivalTime = "00:00";
                result.weaknessTags.Add(WeaknessTag.LowFirepower);
                result.keyEvents.Add("阵容为空，无法完成有效比赛模拟。");
                result.battlefieldFrames.Add(CreateBattlefieldFrame(
                    "00:00",
                    MatchPhase.Drop,
                    "无法开赛",
                    0,
                    100,
                    100,
                    "阵容为空，战场模拟中止。",
                    0.50f,
                    0.50f,
                    0.50f,
                    0.50f,
                    0.86f,
                    0.56f,
                    0.68f));
                return result;
            }

            var random = new Random(setup.randomSeed);
            var scores = scoringService.Score(setup, random);
            var assignedWeapons = scores.weaponResults;
            result.weaponResults.AddRange(assignedWeapons);
            var realtime = realtimeBattle ?? new RealtimeBattleSimulationService().Simulate(setup);

            var lootScore = scores.lootScore;
            var encounterScore = scores.encounterScore;
            var rotationScore = scores.rotationScore;
            var finalScore = scores.finalCircleScore;

            result.phaseScores.Add(new PhaseScore { phase = MatchPhase.Loot, score = lootScore, summary = "搜刮阶段表现" });
            result.phaseScores.Add(new PhaseScore { phase = MatchPhase.Encounter, score = encounterScore, summary = "遭遇战表现" });
            result.phaseScores.Add(new PhaseScore { phase = MatchPhase.Rotation, score = rotationScore, summary = "中期转移表现" });
            result.phaseScores.Add(new PhaseScore { phase = MatchPhase.FinalCircle, score = finalScore, summary = "决赛圈表现" });

            result.rank = RealtimeMatchResultAnalyzer.CalculateRank(realtime);
            if (result.rank <= 0)
            {
                result.rank = MatchScoringService.CalculateFallbackRank(scores.averageScore, setup.enemyDifficulty);
            }
            result.booyah = result.rank == 1;
            result.kills = RealtimeMatchResultAnalyzer.CalculateKills(realtime);
            result.survivalTime = RealtimeMatchResultAnalyzer.FormatSurvivalTime(realtime);
            result.resourceEfficiency = lootScore;
            result.weaponAdaptation = MatchScoringService.AverageWeaponAdaptation(assignedWeapons);
            result.teamChemistry = MatchScoringService.AverageChemistry(setup.team.players);
            result.opponentStyleLabel = DescribeOpponentStyle(setup.opponentStyle);
            result.midMatchDecisionLabel = DescribeMidMatchDecision(setup.team.midMatchDecision);
            result.tacticLabel = DescribeTactic(setup.team.tactic);
            AddTacticImpact(result, setup, realtime);
            result.mvp = PickMvp(setup.team.players);
            result.burden = PickBurden(setup.team.players);
            result.turningPoint = BuildTurningPoint(result, setup);

            AddWeaknesses(result, lootScore, encounterScore, rotationScore, finalScore);
            AddEventsFromRealtime(result, setup, assignedWeapons, realtime);
            AddBattlefieldFramesFromRealtime(result, setup, realtime, lootScore, encounterScore, rotationScore, finalScore);
            return result;
        }

        private static void AddWeaknesses(MatchSimulationResult result, float loot, float encounter, float rotation, float finalCircle)
        {
            if (loot < 58f || result.weaponAdaptation < 65f)
            {
                result.weaknessTags.Add(WeaknessTag.LongRangePressure);
            }

            if (encounter < 58f)
            {
                result.weaknessTags.Add(WeaknessTag.LowFirepower);
            }

            if (rotation < 58f)
            {
                result.weaknessTags.Add(WeaknessTag.RotationRisk);
            }

            if (finalCircle < 58f)
            {
                result.weaknessTags.Add(WeaknessTag.LowMorale);
            }
        }

        private static void AddEventsFromRealtime(MatchSimulationResult result, MatchSetup setup, List<PlayerWeaponResult> weapons, RealtimeBattleResult realtime)
        {
            if (realtime == null || realtime.eventLog == null || realtime.eventLog.Count == 0)
            {
                AddTemplateEvents(result, setup, weapons);
                return;
            }

            var timeline = RealtimeTimelineBuilder.Build(realtime);
            result.fullTimeline.AddRange(timeline.fullTimeline);
            result.keyEvents.AddRange(timeline.keyEvents);

            AddRealtimePlayerActions(result, setup, weapons, realtime);

            if (result.fullTimeline.Count == 0 || result.playerActions.Count == 0)
            {
                AddTemplateEvents(result, setup, weapons);
            }
        }

        private static void AddUniqueLine(List<string> lines, string value)
        {
            if (string.IsNullOrEmpty(value) || lines.Contains(value))
            {
                return;
            }

            lines.Add(value);
        }

        private static void AddRealtimePlayerActions(MatchSimulationResult result, MatchSetup setup, List<PlayerWeaponResult> weapons, RealtimeBattleResult realtime)
        {
            foreach (var player in setup.team.players)
            {
                var actionLines = new List<string>();
                var role = PlayerAttributeUtility.GetActiveRole(player);
                var member = RealtimeBattleQueryUtility.FindFinalMember(realtime, player.playerId);
                var weapon = weapons.Find(w => w.playerId == player.playerId);
                var weaponType = member == null ? weapon == null ? WeaponType.Ar : weapon.weaponType : member.weaponType;
                var status = member == null
                    ? "结算状态缺失"
                    : member.alive ? "存活，HP " + member.health + "，护甲 " + member.shield : "已淘汰，淘汰时间 " + TimeLabel(member.eliminatedTime);
                actionLines.Add("【" + player.displayName + " / " + DescribeRole(role) + "】对局结算：" + DescribeWeapon(weaponType) + "，" + status + "。");

                var added = 0;
                for (var i = 0; i < realtime.eventLog.Count && added < 3; i++)
                {
                    var eventData = realtime.eventLog[i];
                    if (!string.IsNullOrEmpty(eventData.text) && eventData.text.Contains(player.displayName))
                    {
                        actionLines.Add("【" + player.displayName + " / " + DescribeRole(role) + "】" + eventData.text);
                        added++;
                    }
                }

                var sampleTimes = new[] { 45f, 150f, 360f, 600f, Math.Max(45f, realtime.duration) };
                for (var i = 0; i < sampleTimes.Length; i++)
                {
                    var snapshot = RealtimeBattleQueryUtility.FindSnapshotAtOrAfter(realtime, sampleTimes[i]);
                    var line = BuildRealtimePlayerSnapshotAction(player, role, snapshot);
                    if (!string.IsNullOrEmpty(line))
                    {
                        actionLines.Add(line);
                    }
                }

                for (var i = 0; i < actionLines.Count && CountPlayerActionLines(result, player.displayName) < 5; i++)
                {
                    AddUniqueLine(result.playerActions, actionLines[i]);
                }
            }
        }

        private static int CountPlayerActionLines(MatchSimulationResult result, string displayName)
        {
            var count = 0;
            for (var i = 0; i < result.playerActions.Count; i++)
            {
                if (result.playerActions[i].Contains("【" + displayName + " /"))
                {
                    count++;
                }
            }

            return count;
        }

        private static string BuildRealtimePlayerSnapshotAction(PlayerData player, PlayerRole role, RealtimeBattleSnapshot snapshot)
        {
            if (snapshot == null)
            {
                return null;
            }

            var member = RealtimeBattleQueryUtility.FindMember(snapshot, player.playerId);
            var playerTeam = RealtimeBattleQueryUtility.FindTeam(snapshot, 1);
            if (member == null)
            {
                return null;
            }

            var memberState = !member.alive ? "已淘汰" : member.knocked ? "倒地" : "存活";
            return "【" + player.displayName + " / " + DescribeRole(role) + "】"
                   + FormatRealtimeTimeForAction(snapshot.time)
                   + " 执行“" + DescribeRealtimeIntentForAction(playerTeam == null ? RealtimeTeamIntent.Rotate : playerTeam.intent)
                   + "”，状态 " + memberState
                   + "，HP " + member.health
                   + "，主武器 " + DescribeWeapon(member.weaponType) + "。";
        }

        private static string FormatRealtimeTimeForAction(float time)
        {
            return TimeLabel(time);
        }

        private static string DescribeRealtimeIntentForAction(RealtimeTeamIntent intent)
        {
            switch (intent)
            {
                case RealtimeTeamIntent.Drop:
                    return "跳伞落点";
                case RealtimeTeamIntent.Loot:
                    return "搜刮";
                case RealtimeTeamIntent.Rotate:
                    return "转移进圈";
                case RealtimeTeamIntent.HoldChoke:
                    return "卡点控圈";
                case RealtimeTeamIntent.Fight:
                    return "交火";
                case RealtimeTeamIntent.ChaseAirdrop:
                    return "争夺空投";
                case RealtimeTeamIntent.Heal:
                    return "救援恢复";
                case RealtimeTeamIntent.Retreat:
                    return "撤退重整";
                case RealtimeTeamIntent.Eliminated:
                    return "淘汰结算";
                default:
                    return intent.ToString();
            }
        }

        private static void AddTemplateEvents(MatchSimulationResult result, MatchSetup setup, List<PlayerWeaponResult> weapons)
        {
            var assault = FindPlayerByRole(setup.team.players, PlayerRole.Assault);
            var sniper = FindPlayerByRole(setup.team.players, PlayerRole.Sniper);
            var commander = FindPlayerByRole(setup.team.players, PlayerRole.Commander);
            var support = FindPlayerByRole(setup.team.players, PlayerRole.Support);
            result.fullTimeline.Add("00:00 飞机航线从 Bermuda 西北切入，队伍根据“" + DescribeTactic(setup.team.tactic) + "”战术复核跳点。");
            result.fullTimeline.Add("00:18 赛前情报显示对手主风格为“" + DescribeOpponentStyle(setup.opponentStyle) + "”，教练组提醒队伍围绕克制关系执行。");
            result.fullTimeline.Add("00:42 指挥位标记中风险资源区，队伍决定避开第一波人群，优先保证装备成型。");
            result.fullTimeline.Add("01:18 全队分散落地，" + DescribePlayerRole(assault) + "负责抢楼，" + DescribePlayerRole(sniper) + "观察高点，" + DescribePlayerRole(support) + "优先找护甲和补给。");
            result.fullTimeline.Add("02:36 搜刮阶段进入中段，当前搜刮偏好为“" + DescribeLoot(setup.team.lootPreference) + "”。");
            result.fullTimeline.Add("04:10 第一圈刷新，" + DescribePlayerRole(commander) + "判断安全区偏东，开始准备从低风险路线转移。");
            result.fullTimeline.Add("06:28 遭遇一支满编队，队伍先用掩体拉开枪线，再由" + DescribePlayerRole(assault) + "尝试突破侧翼。");
            result.fullTimeline.Add("08:05 " + DescribePlayerRole(support) + "检查队友状态，决定保留投掷物和治疗资源给后续转移。");
            result.fullTimeline.Add("09:12 手动决策触发：队伍选择“" + DescribeMidMatchDecision(setup.team.midMatchDecision) + "”，局势开始向" + DescribeDecisionMomentum(setup.team.midMatchDecision) + "倾斜。");
            result.fullTimeline.Add("10:18 中期转移完成，" + DescribePlayerRole(sniper) + "观察到高地枪线，队伍进入圈边寻找掩体。");
            result.fullTimeline.Add(result.rank <= 4
                ? "12:40 队伍成功进入决赛圈，" + DescribePlayerRole(commander) + "带队围绕掩体打信息差。"
                : "12:40 队伍没能拿到理想圈边位置，" + DescribePlayerRole(support) + "提前交出恢复资源维持队形。");
            result.fullTimeline.Add(result.booyah
                ? "14:32 最后一波交火中" + DescribePlayerRole(assault) + "完成补枪，队伍拿下 Booyah。"
                : "14:32 决赛圈队伍被高地火力持续消耗，最终排名第" + result.rank + "。");

            result.keyEvents.Add("02:14 " + DescribePlayerRole(commander) + "选择低风险路线，避免早期交战。");
            result.keyEvents.Add("09:12 队伍执行“" + DescribeMidMatchDecision(setup.team.midMatchDecision) + "”，这是本局的关键转折。");
            if (weapons.Count > 0)
            {
                result.keyEvents.Add("03:12 队伍完成搜刮，最高武器适配度为 " + result.weaponAdaptation.ToString("0") + "。");
            }

            result.keyEvents.Add(result.rank <= 4
                ? "11:35 队伍成功进入决赛圈。"
                : "10:18 队伍在中期转移中暴露短板。");

            foreach (var player in setup.team.players)
            {
                var weapon = weapons.Find(w => w.playerId == player.playerId);
                if (weapon == null)
                {
                    continue;
                }

                AddPlayerActions(result, setup, player, weapon);
            }
        }

        private static void AddBattlefieldFrames(
            MatchSimulationResult result,
            MatchSetup setup,
            float lootScore,
            float encounterScore,
            float rotationScore,
            float finalScore)
        {
            var tacticLabel = DescribeTactic(setup.team.tactic);
            var lootLabel = DescribeLoot(setup.team.lootPreference);
            var decisionLabel = DescribeMidMatchDecision(setup.team.midMatchDecision);
            var opponentLabel = DescribeOpponentStyle(setup.opponentStyle);

            result.battlefieldFrames.Add(CreateBattlefieldFrame(
                "00:42",
                MatchPhase.Drop,
                "跳伞落点",
                ScoreToAdvantage(lootScore),
                8,
                ScoreToPressure(lootScore),
                tacticLabel + "复核航线，避开第一波热区，准备围绕" + lootLabel + "成型。",
                0.20f,
                0.72f,
                0.34f,
                0.65f,
                0.62f,
                0.72f,
                0.96f));

            result.battlefieldFrames.Add(CreateBattlefieldFrame(
                "02:36",
                MatchPhase.Loot,
                "资源成型",
                ScoreToAdvantage(lootScore),
                18,
                ScoreToPressure(lootScore),
                "队伍分散搜刮，最高武器适配度 " + result.weaponAdaptation.ToString("0") + "，资源效率 " + result.resourceEfficiency.ToString("0") + "。",
                0.32f,
                0.60f,
                0.50f,
                0.54f,
                0.70f,
                0.60f,
                0.88f));

            result.battlefieldFrames.Add(CreateBattlefieldFrame(
                "06:28",
                MatchPhase.Encounter,
                "首轮交火",
                ScoreToAdvantage(encounterScore),
                36,
                ScoreToPressure(encounterScore),
                "遭遇" + opponentLabel + "，队伍尝试用枪线拉开空间，当前交火评分 " + encounterScore.ToString("0") + "。",
                0.50f,
                0.48f,
                0.58f,
                0.44f,
                0.78f,
                0.46f,
                0.76f));

            result.battlefieldFrames.Add(CreateBattlefieldFrame(
                "09:12",
                MatchPhase.Rotation,
                "赛中决策",
                ScoreToAdvantage(rotationScore),
                54,
                ScoreToPressure(rotationScore),
                "手动决策：" + decisionLabel + "。队伍转入圈边控制，转移评分 " + rotationScore.ToString("0") + "。",
                0.60f,
                0.40f,
                0.66f,
                0.38f,
                0.72f,
                0.34f,
                0.62f));

            result.battlefieldFrames.Add(CreateBattlefieldFrame(
                "12:40",
                MatchPhase.FinalCircle,
                "决赛圈压缩",
                ScoreToAdvantage(finalScore),
                78,
                ScoreToPressure(finalScore),
                result.rank <= 4
                    ? "队伍进入决赛圈，围绕掩体打信息差，准备收束最后枪线。"
                    : "圈边空间被持续压缩，队伍需要消耗恢复资源维持站位。",
                0.68f,
                0.36f,
                0.72f,
                0.32f,
                0.64f,
                0.30f,
                0.42f));

            result.battlefieldFrames.Add(CreateBattlefieldFrame(
                "14:32",
                MatchPhase.FinalCircle,
                result.booyah ? "最终收束" : "最终排名",
                ScoreToAdvantage(finalScore),
                96,
                ScoreToPressure(finalScore),
                result.booyah
                    ? "最后一波交火完成补枪，队伍拿下 Booyah。"
                    : "高地火力完成压制，队伍以第" + result.rank + "名结束本局。",
                result.booyah ? 0.74f : 0.64f,
                result.booyah ? 0.32f : 0.44f,
                result.booyah ? 0.82f : 0.70f,
                result.booyah ? 0.28f : 0.38f,
                0.50f,
                0.28f,
                0.26f));
        }

        private static void AddBattlefieldFramesFromRealtime(
            MatchSimulationResult result,
            MatchSetup setup,
            RealtimeBattleResult realtime,
            float lootScore,
            float encounterScore,
            float rotationScore,
            float finalScore)
        {
            if (realtime == null || realtime.snapshots == null || realtime.snapshots.Count == 0)
            {
                AddBattlefieldFrames(result, setup, lootScore, encounterScore, rotationScore, finalScore);
                return;
            }

            var sampleTimes = BuildBattlefieldNodeTimes(realtime);

            for (var i = 0; i < sampleTimes.Count; i++)
            {
                var snapshot = RealtimeBattleQueryUtility.FindSnapshotAtOrAfter(realtime, sampleTimes[i]);
                if (snapshot == null)
                {
                    continue;
                }

                result.battlefieldFrames.Add(CreateBattlefieldFrameFromRealtime(snapshot, setup, i, lootScore, encounterScore, rotationScore, finalScore));
            }
        }

        private sealed class BattlefieldNodeCandidate
        {
            public float time;
            public int score;
        }

        private static List<float> BuildBattlefieldNodeTimes(RealtimeBattleResult realtime)
        {
            var candidates = new List<BattlefieldNodeCandidate>();
            AddBattlefieldNodeCandidate(candidates, 0f, 1000);

            if (realtime.eventLog != null)
            {
                for (var i = 0; i < realtime.eventLog.Count; i++)
                {
                    var eventData = realtime.eventLog[i];
                    var score = ScoreBattlefieldNodeEvent(eventData);
                    if (score <= 0)
                    {
                        continue;
                    }

                    AddBattlefieldNodeCandidate(candidates, eventData.time, score);
                }
            }

            AddBattlefieldNodeCandidate(candidates, Math.Max(0f, realtime.duration), 1000);
            candidates.Sort((a, b) => b.score != a.score ? b.score.CompareTo(a.score) : a.time.CompareTo(b.time));

            var selected = new List<float>();
            for (var i = 0; i < candidates.Count && selected.Count < 14; i++)
            {
                var candidate = candidates[i];
                if (HasNearbyBattlefieldNode(selected, candidate.time, candidate.score >= 1000 ? 12f : 34f))
                {
                    continue;
                }

                selected.Add(candidate.time);
            }

            var fallbackTimes = new[]
            {
                42f,
                185f,
                395f,
                585f,
                735f,
                Math.Max(0f, realtime.duration)
            };
            for (var i = 0; i < fallbackTimes.Length && selected.Count < 6; i++)
            {
                if (!HasNearbyBattlefieldNode(selected, fallbackTimes[i], 28f))
                {
                    selected.Add(fallbackTimes[i]);
                }
            }

            selected.Sort();
            return selected;
        }

        private static void AddBattlefieldNodeCandidate(List<BattlefieldNodeCandidate> candidates, float time, int score)
        {
            candidates.Add(new BattlefieldNodeCandidate
            {
                time = Math.Max(0f, time),
                score = score
            });
        }

        private static bool HasNearbyBattlefieldNode(List<float> selected, float time, float minGap)
        {
            for (var i = 0; i < selected.Count; i++)
            {
                if (Math.Abs(selected[i] - time) < minGap)
                {
                    return true;
                }
            }

            return false;
        }

        private static int ScoreBattlefieldNodeEvent(RealtimeEventData eventData)
        {
            if (eventData == null)
            {
                return 0;
            }

            switch (eventData.eventType)
            {
                case RealtimeEventType.FinalCircle:
                    return 130 + eventData.severity;
                case RealtimeEventType.Elimination:
                    return 112 + eventData.severity * 4 + (eventData.primaryTeamId == 1 || eventData.secondaryTeamId == 1 ? 24 : 0);
                case RealtimeEventType.Circle:
                    return 104 + eventData.severity;
                case RealtimeEventType.Airdrop:
                    return 96 + eventData.severity;
                case RealtimeEventType.ThirdParty:
                    return 88 + eventData.severity * 3;
                case RealtimeEventType.Knock:
                    return eventData.severity >= 4 ? 78 + eventData.severity : 0;
                case RealtimeEventType.Rescue:
                    return eventData.severity >= 4 ? 74 + eventData.severity : 0;
                case RealtimeEventType.ZoneDamage:
                    return eventData.severity >= 4 ? 72 + eventData.severity : 0;
                case RealtimeEventType.EnemySpotted:
                case RealtimeEventType.GunfireHeard:
                    return eventData.severity >= 4 ? 70 + eventData.severity : 0;
                case RealtimeEventType.Mobility:
                case RealtimeEventType.LootFound:
                case RealtimeEventType.Landed:
                    return eventData.severity >= 4 ? 66 + eventData.severity : 0;
                case RealtimeEventType.Fight:
                    return eventData.severity >= 4 ? 64 + eventData.severity : 0;
                default:
                    return 0;
            }
        }

        private static BattlefieldFrame CreateBattlefieldFrameFromRealtime(
            RealtimeBattleSnapshot snapshot,
            MatchSetup setup,
            int index,
            float lootScore,
            float encounterScore,
            float rotationScore,
            float finalScore)
        {
            var player = RealtimeBattleQueryUtility.FindTeam(snapshot, 1);
            var enemy = FindNearestEnemy(snapshot, player);
            var phase = ResolveRealtimePhase(snapshot);
            var phaseScore = phase == MatchPhase.Loot ? lootScore : phase == MatchPhase.Encounter ? encounterScore : phase == MatchPhase.FinalCircle ? finalScore : rotationScore;
            var playerAlive = player == null ? 0 : player.aliveCount;
            var playerKnocked = player == null ? 0 : player.knockedCount;
            var enemyPressure = enemy == null ? 0 : Math.Max(12, Math.Min(100, 105 - (int)(Distance(player.x, player.y, enemy.x, enemy.y) * 150f)));
            var zonePressure = CalculateRealtimeZonePressure(snapshot, player);
            var frame = new BattlefieldFrame
            {
                timeLabel = TimeLabel(snapshot.time),
                snapshotTime = snapshot.time,
                phase = phase,
                phaseLabel = BuildRealtimePhaseLabel(phase, index),
                eventText = BuildRealtimeFrameText(snapshot, setup, phase, playerAlive, playerKnocked),
                squadAdvantage = Math.Max(0, Math.Min(100, (int)phaseScore + playerAlive * 4 - playerKnocked * 8)),
                zonePressure = zonePressure,
                enemyPressure = enemyPressure
            };

            frame.units.Add(new BattlefieldUnitState { unitType = BattlefieldUnitType.SafeZone, label = "安全区", x = snapshot.circle.centerX, y = snapshot.circle.centerY, intensity = snapshot.circle.radius });
            frame.units.Add(new BattlefieldUnitState { unitType = BattlefieldUnitType.Objective, label = "下一圈", x = snapshot.circle.nextCenterX, y = snapshot.circle.nextCenterY, intensity = snapshot.circle.nextRadius });
            if (enemy != null)
            {
                frame.units.Add(new BattlefieldUnitState { unitType = BattlefieldUnitType.Enemy, label = enemy.teamName, x = enemy.x, y = enemy.y, intensity = enemyPressure / 100f });
            }

            if (player != null)
            {
                frame.units.Add(new BattlefieldUnitState { unitType = BattlefieldUnitType.Squad, label = "我方队伍", x = player.x, y = player.y, intensity = frame.squadAdvantage / 100f });
            }

            return frame;
        }

        private static BattlefieldFrame CreateBattlefieldFrame(
            string timeLabel,
            MatchPhase phase,
            string phaseLabel,
            int squadAdvantage,
            int zonePressure,
            int enemyPressure,
            string eventText,
            float squadX,
            float squadY,
            float enemyX,
            float enemyY,
            float objectiveX,
            float objectiveY,
            float safeZoneRadius)
        {
            var frame = new BattlefieldFrame
            {
                timeLabel = timeLabel,
                phase = phase,
                phaseLabel = phaseLabel,
                eventText = eventText,
                squadAdvantage = squadAdvantage,
                zonePressure = Math.Max(0, Math.Min(100, zonePressure)),
                enemyPressure = enemyPressure
            };

            frame.units.Add(new BattlefieldUnitState { unitType = BattlefieldUnitType.SafeZone, label = "安全区", x = 0.50f, y = 0.50f, intensity = safeZoneRadius });
            frame.units.Add(new BattlefieldUnitState { unitType = BattlefieldUnitType.Objective, label = "目标点", x = objectiveX, y = objectiveY, intensity = 1f });
            frame.units.Add(new BattlefieldUnitState { unitType = BattlefieldUnitType.Enemy, label = "敌队压力", x = enemyX, y = enemyY, intensity = enemyPressure / 100f });
            frame.units.Add(new BattlefieldUnitState { unitType = BattlefieldUnitType.Squad, label = "我方队伍", x = squadX, y = squadY, intensity = squadAdvantage / 100f });
            return frame;
        }

        private static RealtimeTeamState FindNearestEnemy(RealtimeBattleSnapshot snapshot, RealtimeTeamState player)
        {
            if (snapshot == null || snapshot.teams == null || player == null)
            {
                return null;
            }

            RealtimeTeamState nearest = null;
            var nearestDistance = float.MaxValue;
            foreach (var team in snapshot.teams)
            {
                if (team.teamId == player.teamId || team.aliveCount <= 0)
                {
                    continue;
                }

                var distance = Distance(player.x, player.y, team.x, team.y);
                if (distance < nearestDistance)
                {
                    nearest = team;
                    nearestDistance = distance;
                }
            }

            return nearest;
        }

        private static MatchPhase ResolveRealtimePhase(RealtimeBattleSnapshot snapshot)
        {
            if (snapshot.time < 70f) return MatchPhase.Drop;
            if (snapshot.time < 250f) return MatchPhase.Loot;
            if (HasRecentCombat(snapshot)) return MatchPhase.Encounter;
            if (snapshot.circle.circleIndex >= 4) return MatchPhase.FinalCircle;
            return MatchPhase.Rotation;
        }

        private static bool HasRecentCombat(RealtimeBattleSnapshot snapshot)
        {
            if (snapshot.recentEvents == null)
            {
                return false;
            }

            foreach (var eventData in snapshot.recentEvents)
            {
                if (eventData.eventType == RealtimeEventType.Fight || eventData.eventType == RealtimeEventType.Knock || eventData.eventType == RealtimeEventType.Elimination)
                {
                    return true;
                }
            }

            return false;
        }

        private static int CalculateRealtimeZonePressure(RealtimeBattleSnapshot snapshot, RealtimeTeamState player)
        {
            if (player == null)
            {
                return 100;
            }

            var outside = Distance(player.x, player.y, snapshot.circle.centerX, snapshot.circle.centerY) > snapshot.circle.radius;
            var basePressure = 100 - (int)(snapshot.circle.radius * 120f);
            if (outside)
            {
                basePressure += 35;
            }

            basePressure += snapshot.circle.damageLevel * 6;
            return Math.Max(0, Math.Min(100, basePressure));
        }

        private static string BuildRealtimePhaseLabel(MatchPhase phase, int index)
        {
            switch (phase)
            {
                case MatchPhase.Drop: return "跳伞落点";
                case MatchPhase.Loot: return "资源搜刮";
                case MatchPhase.Encounter: return "真实接敌";
                case MatchPhase.FinalCircle: return index >= 5 ? "最终收束" : "决赛圈压缩";
                default: return "安全区转移";
            }
        }

        private static string BuildRealtimeFrameText(RealtimeBattleSnapshot snapshot, MatchSetup setup, MatchPhase phase, int playerAlive, int playerKnocked)
        {
            var latestEvent = LatestReadableEvent(snapshot);
            if (!string.IsNullOrEmpty(latestEvent))
            {
                return latestEvent;
            }

            if (phase == MatchPhase.Loot)
            {
                return "队伍按" + DescribeLoot(setup.team.lootPreference) + "分散搜刮，保持可支援距离。";
            }

            if (phase == MatchPhase.FinalCircle)
            {
                return "第 " + snapshot.circle.circleIndex + " 轮安全区压缩，队伍剩余 " + playerAlive + " 人，倒地 " + playerKnocked + " 人。";
            }

            if (phase == MatchPhase.Rotation)
            {
                return "队伍围绕下一圈转移，避免长时间停留在安全区外。";
            }

            return "队伍根据对局回放状态推进。";
        }

        private static string LatestReadableEvent(RealtimeBattleSnapshot snapshot)
        {
            if (snapshot.recentEvents == null || snapshot.recentEvents.Count == 0)
            {
                return null;
            }

            for (var i = snapshot.recentEvents.Count - 1; i >= 0; i--)
            {
                if (!string.IsNullOrEmpty(snapshot.recentEvents[i].text))
                {
                    return snapshot.recentEvents[i].text;
                }
            }

            return null;
        }

        private static string TimeLabel(float time)
        {
            var minutes = (int)(time / 60f);
            var seconds = (int)(time % 60f);
            return minutes.ToString("00") + ":" + seconds.ToString("00");
        }

        private static float Distance(float ax, float ay, float bx, float by)
        {
            var dx = ax - bx;
            var dy = ay - by;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private static int ScoreToAdvantage(float score)
        {
            return Math.Max(0, Math.Min(100, (int)score));
        }

        private static int ScoreToPressure(float score)
        {
            return Math.Max(0, Math.Min(100, 110 - (int)score));
        }

        private static void AddPlayerActions(
            MatchSimulationResult result,
            MatchSetup setup,
            PlayerData player,
            PlayerWeaponResult weapon)
        {
            var activeRole = PlayerAttributeUtility.GetActiveRole(player);
            var role = DescribeRole(activeRole);
            var weaponName = DescribeWeapon(weapon.weaponType);
            var adaptation = weapon.adaptationScore;
            result.playerActions.Add("【" + player.displayName + " / " + role + "】01:20 落地后负责" + DescribeDropDuty(activeRole) + "，体能 "
                                     + player.state.currentStamina + "，士气 " + player.state.morale + "。");
            result.playerActions.Add("【" + player.displayName + " / " + role + "】03:12 搜到 " + weaponName + "，武器适配度 "
                                     + adaptation + "，" + DescribeWeaponFeeling(adaptation, activeRole, weapon.weaponType) + "。");
            result.playerActions.Add("【" + player.displayName + " / " + role + "】05:46 转移阶段执行“" + DescribeTactic(setup.team.tactic)
                                     + "”，" + DescribeRotationAction(player) + "。");
            result.playerActions.Add("【" + player.displayName + " / " + role + "】07:10 遭遇战中" + DescribeEncounterAction(player, weapon.weaponType, adaptation)
                                     + "。");
            result.playerActions.Add("【" + player.displayName + " / " + role + "】13:24 决赛圈" + DescribeFinalCircleAction(player, adaptation)
                                     + "。");
        }

        private static string DescribeDropDuty(PlayerRole role)
        {
            switch (role)
            {
                case PlayerRole.Assault:
                    return "抢占第一栋楼并排查近点脚步";
                case PlayerRole.Sniper:
                    return "观察远点落伞人数并标记高点路线";
                case PlayerRole.Commander:
                    return "确认集合点和第一圈撤离方向";
                case PlayerRole.Support:
                    return "优先收集护甲、医疗包和可支援资源";
                default:
                    return "跟随队伍完成落点确认";
            }
        }

        private static string DescribeRotationAction(PlayerData player)
        {
            switch (PlayerAttributeUtility.GetActiveRole(player))
            {
                case PlayerRole.Assault:
                    return "沿房区外侧探路，发现枪线后主动回收，避免把队伍拖进混战";
                case PlayerRole.Sniper:
                    return "卡住山坡视野，提醒队伍不要从开阔地直穿";
                case PlayerRole.Commander:
                    return "根据圈型判断提前进圈，要求队伍保留载具和恢复品";
                case PlayerRole.Support:
                    return "跟在队伍中段补信息，准备救援被远点消耗的队友";
                default:
                    return "完成基础转移";
            }
        }

        private static string DescribeEncounterAction(PlayerData player, WeaponType weapon, int adaptation)
        {
            if (adaptation >= 80)
            {
                return "用" + DescribeWeapon(weapon) + "打出高适配操作，成功压低敌方血线并制造推进窗口";
            }

            if (adaptation >= 60)
            {
                return "用" + DescribeWeapon(weapon) + "完成稳定输出，但没有形成决定性击倒";
            }

            return "拿到的" + DescribeWeapon(weapon) + "和定位不够契合，交火中多次需要队友补枪";
        }

        private static string DescribeFinalCircleAction(PlayerData player, int adaptation)
        {
            var activeRole = PlayerAttributeUtility.GetActiveRole(player);
            if (activeRole == PlayerRole.Commander)
            {
                return "持续报点并尝试调整站位，但圈边掩体有限，队伍容错下降";
            }

            if (activeRole == PlayerRole.Support)
            {
                return "尝试保住残血队友，救援窗口被高地枪线压缩";
            }

            if (adaptation >= 75)
            {
                return "保持输出节奏，帮助队伍撑到最后一轮交火";
            }

            return "因为武器适配不足，关键压制没有打穿，队伍被迫后撤";
        }

        private static string DescribeWeaponFeeling(int adaptation, PlayerRole role, WeaponType weapon)
        {
            if (adaptation >= 80)
            {
                return "开镜和换点节奏很顺，局内处理显得很自信";
            }

            if (adaptation >= 60)
            {
                return "完成了稳定压制，几次换枪和补枪都比较及时";
            }

            return "交火中多次调整站位寻找手感，输出节奏略显犹豫";
        }

        private static string PickMvp(List<PlayerData> players)
        {
            if (players == null || players.Count == 0)
            {
                return "暂无";
            }

            var best = players[0];
            var bestScore = ScorePlayerImpact(best);
            foreach (var player in players)
            {
                var score = ScorePlayerImpact(player);
                if (score > bestScore)
                {
                    best = player;
                    bestScore = score;
                }
            }

            return best.displayName + " / " + DescribeRole(PlayerAttributeUtility.GetActiveRole(best));
        }

        private static string PickBurden(List<PlayerData> players)
        {
            if (players == null || players.Count == 0)
            {
                return "暂无";
            }

            var lowest = players[0];
            var lowestScore = ScorePlayerImpact(lowest);
            foreach (var player in players)
            {
                var score = ScorePlayerImpact(player);
                if (score < lowestScore)
                {
                    lowest = player;
                    lowestScore = score;
                }
            }

            return lowest.displayName + " / " + DescribeRole(PlayerAttributeUtility.GetActiveRole(lowest));
        }

        private static int ScorePlayerImpact(PlayerData player)
        {
            return player.growth.shooting
                   + player.growth.matchExperience
                   + player.growth.teamChemistry
                   + player.natural.pressureResistance
                   + PlayerAttributeUtility.GetRoleEffectiveness(player, PlayerAttributeUtility.GetActiveRole(player));
        }

        private static string BuildTurningPoint(MatchSimulationResult result, MatchSetup setup)
        {
            if (result.rank <= 4)
            {
                return "09:12 的“" + DescribeMidMatchDecision(setup.team.midMatchDecision) + "”让队伍抢到决赛圈主动权。";
            }

            return "09:12 的“" + DescribeMidMatchDecision(setup.team.midMatchDecision) + "”收益不足，对手“" + DescribeOpponentStyle(setup.opponentStyle) + "”持续压缩队伍空间。";
        }

        private static void AddTacticImpact(MatchSimulationResult result, MatchSetup setup, RealtimeBattleResult realtime)
        {
            var metrics = RealtimeBattleReviewAnalyzer.Analyze(realtime);
            var firstFight = metrics.playerFirstFightTime < 0f ? "none" : metrics.playerFirstFightTime.ToString("0") + "s";
            result.tacticImpactSummary = "Tactic " + DescribeTactic(setup.team.tactic)
                                         + ": drop=" + metrics.playerDropZoneId
                                         + ", firstFight=" + firstFight
                                         + ", lootTicks=" + metrics.playerLootSnapshotCount
                                         + ", fightTicks=" + metrics.playerFightSnapshotCount
                                         + ", holdTicks=" + metrics.playerHoldChokeSnapshotCount
                                         + ", retreatTicks=" + metrics.playerRetreatSnapshotCount + ".";

            switch (setup.team.tactic)
            {
                case TacticType.Aggressive:
                    result.tacticInsights.Add("Aggressive tactic increased pressure decisions: thirdPartyTicks=" + metrics.playerThirdPartySnapshotCount + ", fightTicks=" + metrics.playerFightSnapshotCount + ".");
                    result.tacticInsights.Add(metrics.playerRetreatSnapshotCount > 0
                        ? "Aggressive cost: the squad still had to disengage after pressure created risk."
                        : "Aggressive payoff: the squad kept pressure without a forced retreat window.");
                    break;
                case TacticType.Stable:
                    result.tacticInsights.Add("Stable tactic emphasized placement: holdTicks=" + metrics.playerHoldChokeSnapshotCount + ", retreatOrRescueTicks=" + metrics.playerRetreatSnapshotCount + ".");
                    result.tacticInsights.Add(metrics.playerFightSnapshotCount <= metrics.playerHoldChokeSnapshotCount
                        ? "Stable payoff: the squad spent more time controlling space than forcing fights."
                        : "Stable warning: enemy pressure still pulled the squad into direct fights.");
                    break;
                default:
                    result.tacticInsights.Add("Balanced tactic adapted between looting, rotating and fighting based on circle pressure.");
                    result.tacticInsights.Add("Balanced read: compare this run against Aggressive or Stable to choose a clearer risk profile.");
                    break;
            }
        }

        private static string DescribeOpponentStyle(OpponentStyleType style)
        {
            switch (style)
            {
                case OpponentStyleType.AggressiveRush:
                    return "激进冲脸队";
                case OpponentStyleType.ZoneControl:
                    return "运营控圈队";
                case OpponentStyleType.SniperNest:
                    return "远点狙击队";
                case OpponentStyleType.VeteranBalanced:
                    return "老牌均衡队";
                default:
                    return style.ToString();
            }
        }

        private static string DescribeMidMatchDecision(MidMatchDecisionType decision)
        {
            switch (decision)
            {
                case MidMatchDecisionType.ChaseAirdrop:
                    return "追空投";
                case MidMatchDecisionType.HoldEdge:
                    return "稳圈边";
                case MidMatchDecisionType.HuntSolo:
                    return "抓独狼";
                case MidMatchDecisionType.ProtectPlacement:
                    return "保排名";
                default:
                    return decision.ToString();
            }
        }

        private static string DescribeDecisionMomentum(MidMatchDecisionType decision)
        {
            switch (decision)
            {
                case MidMatchDecisionType.ChaseAirdrop:
                    return "资源上限";
                case MidMatchDecisionType.HuntSolo:
                    return "击倒节奏";
                case MidMatchDecisionType.ProtectPlacement:
                    return "稳定排名";
                default:
                    return "圈边控制";
            }
        }

        private static string DescribeRole(PlayerRole role)
        {
            switch (role)
            {
                case PlayerRole.Assault:
                    return "突击手";
                case PlayerRole.Sniper:
                    return "狙击手";
                case PlayerRole.Commander:
                    return "指挥";
                case PlayerRole.Support:
                    return "支援";
                default:
                    return role.ToString();
            }
        }

        private static string DescribeWeapon(WeaponType weapon)
        {
            switch (weapon)
            {
                case WeaponType.Smg:
                    return "MP40";
                case WeaponType.Ar:
                    return "SCAR";
                case WeaponType.Sniper:
                    return "AWM";
                case WeaponType.Shotgun:
                    return "M1014";
                case WeaponType.Lmg:
                    return "M60";
                case WeaponType.Marksman:
                    return "SVD";
                default:
                    return weapon.ToString();
            }
        }

        private static PlayerData FindPlayerByRole(List<PlayerData> players, PlayerRole role)
        {
            if (players == null)
            {
                return null;
            }

            var assigned = players.Find(p => PlayerAttributeUtility.GetActiveRole(p) == role);
            if (assigned != null)
            {
                return assigned;
            }

            var best = players[0];
            var bestAptitude = PlayerAttributeUtility.GetRoleAptitude(best, role);
            foreach (var player in players)
            {
                var aptitude = PlayerAttributeUtility.GetRoleAptitude(player, role);
                if (aptitude > bestAptitude)
                {
                    best = player;
                    bestAptitude = aptitude;
                }
            }

            return best;
        }

        private static string DescribePlayerRole(PlayerData player)
        {
            if (player == null)
            {
                return "队员";
            }

            return player.displayName + " / " + DescribeRole(PlayerAttributeUtility.GetActiveRole(player));
        }

        private static string DescribeTactic(TacticType tactic)
        {
            switch (tactic)
            {
                case TacticType.Aggressive:
                    return "激进进攻";
                case TacticType.Stable:
                    return "稳健运营";
                case TacticType.Balanced:
                    return "均衡推进";
                default:
                    return tactic.ToString();
            }
        }

        private static string DescribeLoot(LootPreferenceType preference)
        {
            switch (preference)
            {
                case LootPreferenceType.CloseRange:
                    return "近战武器";
                case LootPreferenceType.Rifle:
                    return "稳定步枪";
                case LootPreferenceType.LongRange:
                    return "远程武器";
                case LootPreferenceType.Balanced:
                    return "均衡装备";
                default:
                    return preference.ToString();
            }
        }

    }
}
