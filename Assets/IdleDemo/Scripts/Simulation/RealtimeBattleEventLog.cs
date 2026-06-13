using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleEventLog
    {
        public static void Add(RealtimeBattleResult result, float time, RealtimeEventType type, int primaryTeamId, int secondaryTeamId, string zoneId, int severity, string text)
        {
            var tile = result == null || result.tileMap == null ? null : ResolveEventTile(result, zoneId);
            result.eventLog.Add(new RealtimeEventData
            {
                time = time,
                eventType = type,
                primaryTeamId = primaryTeamId,
                secondaryTeamId = secondaryTeamId,
                zoneId = zoneId,
                tileId = tile == null ? -1 : tile.tileId,
                poiId = tile == null ? zoneId : tile.poiId,
                terrainReason = tile == null ? string.Empty : tile.terrainType.ToString(),
                severity = severity,
                text = text
            });
        }

        public static string TimeLabel(float time)
        {
            var minutes = (int)(time / 60f);
            var seconds = (int)(time % 60f);
            return minutes.ToString("00") + ":" + seconds.ToString("00");
        }

        private static RealtimeBattleTile ResolveEventTile(RealtimeBattleResult result, string zoneId)
        {
            if (string.IsNullOrEmpty(zoneId))
            {
                return null;
            }

            var landmark = result.tileMap.landmarks.Find(x => x.poiId == zoneId || x.landmarkId == zoneId);
            if (landmark != null)
            {
                return RealtimeBattleTileQueryService.GetTile(result.tileMap, landmark.tileId);
            }

            return null;
        }
    }
}
