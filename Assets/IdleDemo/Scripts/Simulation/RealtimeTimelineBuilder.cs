using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    public sealed class RealtimeTimelineProjection
    {
        public readonly List<string> fullTimeline = new List<string>();
        public readonly List<string> keyEvents = new List<string>();
    }

    public static class RealtimeTimelineBuilder
    {
        private sealed class Candidate
        {
            public float time;
            public int score;
            public int order;
            public string text;
            public RealtimeEventType eventType;
        }

        public static RealtimeTimelineProjection Build(RealtimeBattleResult realtime)
        {
            var projection = new RealtimeTimelineProjection();
            if (realtime == null)
            {
                return projection;
            }

            var eventCandidates = BuildEventCandidates(realtime);
            var milestoneCandidates = BuildStageMilestones(realtime);
            var fullCandidates = new List<Candidate>(eventCandidates);
            fullCandidates.AddRange(milestoneCandidates);
            fullCandidates.Sort(CompareCandidateTime);
            for (var i = 0; i < fullCandidates.Count; i++)
            {
                AddLine(projection.fullTimeline, fullCandidates[i].text);
            }

            var keyCandidates = new List<Candidate>(eventCandidates);
            keyCandidates.AddRange(milestoneCandidates);
            keyCandidates.Sort(CompareCandidateImportance);
            for (var i = 0; i < keyCandidates.Count && projection.keyEvents.Count < 8; i++)
            {
                if (keyCandidates[i].score < 34 && projection.keyEvents.Count >= 4)
                {
                    continue;
                }

                AddUnique(projection.keyEvents, keyCandidates[i].text);
            }

            projection.keyEvents.Sort(CompareLineTime);
            return projection;
        }

        private static List<Candidate> BuildEventCandidates(RealtimeBattleResult realtime)
        {
            var candidates = new List<Candidate>();
            if (realtime.eventLog == null)
            {
                return candidates;
            }

            for (var i = 0; i < realtime.eventLog.Count; i++)
            {
                var eventData = realtime.eventLog[i];
                var text = BuildEventTimelineText(eventData);
                if (string.IsNullOrEmpty(text))
                {
                    continue;
                }

                candidates.Add(new Candidate
                {
                    time = eventData.time,
                    score = ScoreEvent(eventData),
                    order = i,
                    eventType = eventData.eventType,
                    text = text
                });
            }

            return candidates;
        }

        private static List<Candidate> BuildStageMilestones(RealtimeBattleResult realtime)
        {
            var candidates = new List<Candidate>();
            AddSnapshotMilestone(candidates, realtime, 0f, "开局航线", 0);
            AddSnapshotMilestone(candidates, realtime, 90f, "落地搜刮", 1);
            AddSnapshotMilestone(candidates, realtime, 240f, "首圈运营", 2);
            AddSnapshotMilestone(candidates, realtime, 420f, "中期转移", 3);
            AddSnapshotMilestone(candidates, realtime, 600f, "空投/圈边争夺", 4);
            AddSnapshotMilestone(candidates, realtime, 780f, "决赛圈前", 5);
            AddSnapshotMilestone(candidates, realtime, Math.Max(0f, realtime.duration), "结算态势", 6);
            return candidates;
        }

        private static void AddSnapshotMilestone(List<Candidate> candidates, RealtimeBattleResult realtime, float time, string label, int milestoneIndex)
        {
            var snapshot = RealtimeBattleQueryUtility.FindSnapshotAtOrAfter(realtime, time);
            if (snapshot == null)
            {
                return;
            }

            var player = RealtimeBattleQueryUtility.FindTeam(snapshot, 1);
            var playerText = player == null ? "我方状态未知" : "我方 " + player.aliveCount + " 人存活，倒地 " + player.knockedCount;
            var line = TimeLabel(snapshot.time) + " " + label + "：存活 " + snapshot.aliveTeamCount + " 队/" + snapshot.alivePlayerCount + " 人，"
                       + playerText + "，安全区第 " + snapshot.circle.circleIndex + " 圈。";
            candidates.Add(new Candidate
            {
                time = snapshot.time,
                score = 26 + snapshot.circle.circleIndex * 3,
                order = -1000 + milestoneIndex,
                eventType = RealtimeEventType.Circle,
                text = line
            });
        }

        private static int ScoreEvent(RealtimeEventData eventData)
        {
            var score = eventData.severity * 8;
            if (eventData.primaryTeamId == 1 || eventData.secondaryTeamId == 1)
            {
                score += 46;
            }

            switch (eventData.eventType)
            {
                case RealtimeEventType.Elimination:
                    score += 36;
                    break;
                case RealtimeEventType.Knock:
                    score += 30;
                    break;
                case RealtimeEventType.Airdrop:
                case RealtimeEventType.FinalCircle:
                    score += 28;
                    break;
                case RealtimeEventType.ThirdParty:
                    score += 24;
                    break;
                case RealtimeEventType.Fight:
                    score += 20;
                    break;
                case RealtimeEventType.Rescue:
                    score += 18;
                    break;
                case RealtimeEventType.EnemySpotted:
                case RealtimeEventType.GunfireHeard:
                    score += 16;
                    break;
                case RealtimeEventType.ZoneDamage:
                    score += 15;
                    break;
                case RealtimeEventType.Circle:
                case RealtimeEventType.Rotation:
                case RealtimeEventType.Mobility:
                    score += 10;
                    break;
                default:
                    score += 6;
                    break;
            }

            if (eventData.time >= 720f)
            {
                score += 10;
            }

            if (IsMatchEndingEvent(eventData))
            {
                score += 120;
            }

            return score;
        }

        private static string BuildEventTimelineText(RealtimeEventData eventData)
        {
            if (eventData == null || string.IsNullOrEmpty(eventData.text))
            {
                return string.Empty;
            }

            return HasTimePrefix(eventData.text) ? eventData.text : TimeLabel(eventData.time) + " " + eventData.text;
        }

        private static bool IsMatchEndingEvent(RealtimeEventData eventData)
        {
            return eventData != null
                   && eventData.eventType == RealtimeEventType.FinalCircle
                   && !string.IsNullOrEmpty(eventData.text)
                   && (eventData.text.Contains("比赛结束") || eventData.text.Contains("Booyah"));
        }

        private static void AddUnique(List<string> lines, string value)
        {
            if (!string.IsNullOrEmpty(value) && !lines.Contains(value))
            {
                lines.Add(value);
            }
        }

        private static void AddLine(List<string> lines, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                lines.Add(value);
            }
        }

        private static bool HasTimePrefix(string text)
        {
            return !string.IsNullOrEmpty(text)
                   && text.Length >= 5
                   && char.IsDigit(text[0])
                   && char.IsDigit(text[1])
                   && text[2] == ':'
                   && char.IsDigit(text[3])
                   && char.IsDigit(text[4]);
        }

        private static string TimeLabel(float time)
        {
            var minutes = (int)(time / 60f);
            var seconds = (int)(time % 60f);
            return minutes.ToString("00") + ":" + seconds.ToString("00");
        }

        private static int CompareCandidateTime(Candidate a, Candidate b)
        {
            var time = a.time.CompareTo(b.time);
            return time != 0 ? time : a.order.CompareTo(b.order);
        }

        private static int CompareCandidateImportance(Candidate a, Candidate b)
        {
            var score = b.score.CompareTo(a.score);
            if (score != 0)
            {
                return score;
            }

            var time = a.time.CompareTo(b.time);
            return time != 0 ? time : a.order.CompareTo(b.order);
        }

        private static int CompareLineTime(string a, string b)
        {
            return ParseLineTime(a).CompareTo(ParseLineTime(b));
        }

        private static float ParseLineTime(string line)
        {
            if (string.IsNullOrEmpty(line) || line.Length < 5 || line[2] != ':')
            {
                return 0f;
            }

            int minutes;
            int seconds;
            if (!int.TryParse(line.Substring(0, 2), out minutes) || !int.TryParse(line.Substring(3, 2), out seconds))
            {
                return 0f;
            }

            return minutes * 60f + seconds;
        }
    }
}
