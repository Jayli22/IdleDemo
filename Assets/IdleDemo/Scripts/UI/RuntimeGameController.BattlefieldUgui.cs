using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void AdvanceMatchPlayback()
        {
            if (!matchPlaybackActive || lastReport == null || lastReport.battlefieldFrames.Count == 0)
            {
                return;
            }

            matchPlaybackTimer += Time.unscaledDeltaTime;
            var maxIndex = lastReport.battlefieldFrames.Count - 1;
            var nextIndex = Mathf.Clamp(Mathf.FloorToInt(matchPlaybackTimer / MatchPlaybackFrameSeconds), 0, maxIndex);
            if (nextIndex != matchPlaybackFrameIndex)
            {
                matchPlaybackFrameIndex = nextIndex;
                MarkUguiDirty();
            }

            if (matchPlaybackFrameIndex >= maxIndex && matchPlaybackTimer >= lastReport.battlefieldFrames.Count * MatchPlaybackFrameSeconds)
            {
                matchPlaybackActive = false;
                AddLog("战场直播完成，可在战报页重播关键进程。", false);
            }
        }

        private void AdvanceRealtimeBattlePlayback()
        {
            if (!realtimeBattleActive || lastRealtimeBattle == null || lastRealtimeBattle.snapshots.Count == 0)
            {
                return;
            }

            realtimeBattlePlaybackTime += Time.unscaledDeltaTime * realtimeBattleSpeed;
            var maxIndex = lastRealtimeBattle.snapshots.Count - 1;
            var nextIndex = FindRealtimeSnapshotIndex(realtimeBattlePlaybackTime);
            if (nextIndex != realtimeBattleSnapshotIndex)
            {
                realtimeBattleSnapshotIndex = nextIndex;
                if (Time.unscaledTime >= realtimeBattleNextUiRefreshTime || realtimeBattleSnapshotIndex >= maxIndex)
                {
                    realtimeBattleNextUiRefreshTime = Time.unscaledTime + RealtimeBattleUiRefreshInterval;
                    if (!TryRefreshRealtimeBattleDynamicPanel())
                    {
                        MarkUguiDirty();
                    }
                }
            }

            if (realtimeBattleSnapshotIndex >= maxIndex)
            {
                realtimeBattleActive = false;
                AddLog("对局回放播放完成，可继续回看或查看战报聚合。", false);
            }
        }

        private int FindRealtimeSnapshotIndex(float playbackTime)
        {
            if (lastRealtimeBattle == null || lastRealtimeBattle.snapshots.Count == 0)
            {
                return 0;
            }

            var low = 0;
            var high = lastRealtimeBattle.snapshots.Count - 1;
            while (low < high)
            {
                var mid = (low + high + 1) / 2;
                if (lastRealtimeBattle.snapshots[mid].time <= playbackTime)
                {
                    low = mid;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return low;
        }

        private void StartBattlefieldReplay()
        {
            if (lastReport == null || lastReport.battlefieldFrames.Count == 0)
            {
                AddLog("暂无可重播的战场进程。");
                return;
            }

            selectedReportTab = ReportTab.Battlefield;
            matchPlaybackActive = true;
            matchPlaybackTimer = 0f;
            matchPlaybackFrameIndex = 0;
            AddLog("开始重播战场进程。", false);
        }

        private void StepBattlefieldFrame(int direction)
        {
            if (lastReport == null || lastReport.battlefieldFrames.Count == 0)
            {
                return;
            }

            matchPlaybackActive = false;
            matchPlaybackFrameIndex = Mathf.Clamp(matchPlaybackFrameIndex + direction, 0, lastReport.battlefieldFrames.Count - 1);
            matchPlaybackTimer = matchPlaybackFrameIndex * MatchPlaybackFrameSeconds;
        }

        private void ToggleRealtimeBattlePlayback()
        {
            if (lastRealtimeBattle == null || lastRealtimeBattle.snapshots.Count == 0)
            {
                AddLog("暂无对局回放录像。");
                return;
            }

            realtimeBattleActive = !realtimeBattleActive;
            realtimeBattleNextUiRefreshTime = 0f;
        }

        private void StartRealtimeBattleReplay()
        {
            if (lastRealtimeBattle == null || lastRealtimeBattle.snapshots.Count == 0)
            {
                AddLog("暂无对局回放录像。");
                return;
            }

            selectedReportTab = ReportTab.Realtime;
            realtimeBattleActive = true;
            realtimeBattlePlaybackTime = 0f;
            realtimeBattleSnapshotIndex = 0;
            realtimeBattleNextUiRefreshTime = 0f;
            AddLog("开始播放对局回放：16队全局推演。", false);
        }

        private void ToggleRealtimeBattleSpeed()
        {
            if (Mathf.Approximately(realtimeBattleSpeed, 1f))
            {
                realtimeBattleSpeed = 2f;
            }
            else if (Mathf.Approximately(realtimeBattleSpeed, 2f))
            {
                realtimeBattleSpeed = 4f;
            }
            else if (Mathf.Approximately(realtimeBattleSpeed, 4f))
            {
                realtimeBattleSpeed = 8f;
            }
            else
            {
                realtimeBattleSpeed = 1f;
            }
        }

        private void JumpRealtimeBattleToEnd()
        {
            if (lastRealtimeBattle == null || lastRealtimeBattle.snapshots.Count == 0)
            {
                return;
            }

            realtimeBattleActive = false;
            realtimeBattleSnapshotIndex = lastRealtimeBattle.snapshots.Count - 1;
            realtimeBattlePlaybackTime = lastRealtimeBattle.snapshots[realtimeBattleSnapshotIndex].time;
            realtimeBattleNextUiRefreshTime = 0f;
        }
    }
}
