using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleMathUtility
    {
        public static BermudaZoneData FindZone(List<BermudaZoneData> zones, string zoneId)
        {
            var zone = zones.Find(z => z.zoneId == zoneId);
            return zone ?? zones[0];
        }

        public static BermudaZoneData FindNearestZone(List<BermudaZoneData> zones, float x, float y)
        {
            var best = zones[0];
            var bestDistance = Distance(x, y, best.x, best.y);
            foreach (var zone in zones)
            {
                var distance = Distance(x, y, zone.x, zone.y);
                if (distance < bestDistance)
                {
                    best = zone;
                    bestDistance = distance;
                }
            }

            return best;
        }

        public static BermudaSubZoneData FindSubZone(List<BermudaSubZoneData> subZones, string subZoneId)
        {
            if (subZones == null || string.IsNullOrEmpty(subZoneId))
            {
                return null;
            }

            return subZones.Find(s => s.subZoneId == subZoneId);
        }

        public static BermudaSubZoneData FindNearestSubZone(List<BermudaSubZoneData> subZones, float x, float y)
        {
            if (subZones == null || subZones.Count == 0)
            {
                return null;
            }

            var best = subZones[0];
            var bestDistance = Distance(x, y, best.x, best.y);
            foreach (var subZone in subZones)
            {
                var distance = Distance(x, y, subZone.x, subZone.y);
                if (distance < bestDistance)
                {
                    best = subZone;
                    bestDistance = distance;
                }
            }

            return best;
        }

        public static float Distance(float ax, float ay, float bx, float by)
        {
            var dx = ax - bx;
            var dy = ay - by;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public static float RandomRange(Random random, float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
        }

        public static float Clamp01(float value)
        {
            if (value < 0.04f) return 0.04f;
            if (value > 0.96f) return 0.96f;
            return value;
        }

        public static float ClampScore(float value)
        {
            if (value < 0f) return 0f;
            if (value > 100f) return 100f;
            return value;
        }
    }
}
