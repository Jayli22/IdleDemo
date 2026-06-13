using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleMapData
    {
        public static List<BermudaZoneData> CreateZones()
        {
            return new List<BermudaZoneData>
            {
                Zone("peak", "Peak", 0.49f, 0.51f, 0.92f, 0.62f, 0.72f, 0.95f),
                Zone("bimasakti", "Bimasakti Strip", 0.52f, 0.38f, 0.88f, 0.70f, 0.42f, 0.86f),
                Zone("clocktower", "Clock Tower", 0.34f, 0.32f, 0.90f, 0.72f, 0.38f, 0.88f),
                Zone("factory", "Factory", 0.46f, 0.18f, 0.94f, 0.58f, 0.32f, 0.92f),
                Zone("pochinok", "Pochinok", 0.28f, 0.27f, 0.78f, 0.70f, 0.35f, 0.62f),
                Zone("mars", "Mars Electric", 0.55f, 0.12f, 0.82f, 0.56f, 0.36f, 0.58f),
                Zone("capetown", "Cape Town", 0.78f, 0.23f, 0.66f, 0.64f, 0.30f, 0.44f),
                Zone("kotatua", "Kota Tua", 0.84f, 0.36f, 0.58f, 0.55f, 0.25f, 0.34f),
                Zone("mill", "Mill", 0.73f, 0.78f, 0.78f, 0.48f, 0.88f, 0.72f),
                Zone("riverside", "Riverside", 0.65f, 0.55f, 0.62f, 0.48f, 0.36f, 0.46f),
                Zone("plantation", "Plantation", 0.46f, 0.76f, 0.66f, 0.58f, 0.40f, 0.42f),
                Zone("shipyard", "Shipyard", 0.33f, 0.86f, 0.74f, 0.52f, 0.34f, 0.52f),
                Zone("hangar", "Hangar", 0.18f, 0.62f, 0.72f, 0.45f, 0.50f, 0.58f),
                Zone("graveyard", "Graveyard", 0.22f, 0.76f, 0.60f, 0.56f, 0.48f, 0.40f),
                Zone("observatory", "Observatory", 0.18f, 0.48f, 0.70f, 0.50f, 0.86f, 0.64f),
                Zone("sentosa", "Sentosa", 0.69f, 0.08f, 0.64f, 0.44f, 0.28f, 0.38f)
            };
        }

        public static List<BermudaSubZoneData> CreateSubZones(List<BermudaZoneData> zones)
        {
            var subZones = new List<BermudaSubZoneData>();
            foreach (var zone in zones)
            {
                subZones.Add(SubZone(zone, "core", "Core", 0f, 0f, 1.08f, 1.02f, 1.00f, 0.72f, 0.78f));
                subZones.Add(SubZone(zone, "edge", "Edge", -0.026f, 0.018f, 0.84f, 0.90f, 0.76f, 0.44f, 0.42f));
                subZones.Add(SubZone(zone, "high", "High", 0.024f, 0.020f, 0.78f, 0.82f, 1.18f, 0.28f, 1.10f));
                if (zone.hotdropWeight >= 0.84f || zone.zoneId == "sentosa")
                {
                    subZones.Add(SubZone(zone, "route", "Route", 0.018f, -0.026f, 0.68f, 0.70f, 0.70f, 0.36f, 0.56f));
                }
            }

            return subZones;
        }

        public static List<BermudaRouteEdgeData> CreateRoutes()
        {
            return new List<BermudaRouteEdgeData>
            {
                Route("peak_bimasakti", "peak", "bimasakti", 0.22f, 0.58f, 0.48f, 0.42f, 0.12f, 0.20f),
                Route("peak_riverside", "peak", "riverside", 0.24f, 0.46f, 0.58f, 0.48f, 0.18f, 0.25f),
                Route("clock_pochinok", "clocktower", "pochinok", 0.20f, 0.64f, 0.38f, 0.34f, 0.10f, 0.18f),
                Route("factory_mars", "factory", "mars", 0.18f, 0.42f, 0.46f, 0.68f, 0.10f, 0.16f),
                Route("capetown_sentosa", "capetown", "sentosa", 0.30f, 0.34f, 0.76f, 0.58f, 0.88f, 0.34f),
                Route("mill_riverside", "mill", "riverside", 0.26f, 0.44f, 0.62f, 0.46f, 0.18f, 0.20f),
                Route("shipyard_plantation", "shipyard", "plantation", 0.22f, 0.52f, 0.40f, 0.40f, 0.12f, 0.18f),
                Route("hangar_observatory", "hangar", "observatory", 0.18f, 0.50f, 0.50f, 0.64f, 0.10f, 0.26f)
            };
        }

        public static List<RealtimeMobilityNodeData> CreateMobilityNodes()
        {
            return new List<RealtimeMobilityNodeData>
            {
                Mobility("veh_factory", RealtimeMobilityType.Vehicle, 0.49f, 0.17f, 1.55f, 0.085f),
                Mobility("veh_shipyard", RealtimeMobilityType.Vehicle, 0.34f, 0.82f, 1.48f, 0.080f),
                Mobility("zip_mill", RealtimeMobilityType.Zipline, 0.71f, 0.75f, 1.35f, 0.060f),
                Mobility("pad_peak", RealtimeMobilityType.LaunchPad, 0.52f, 0.49f, 1.42f, 0.070f),
                Mobility("veh_sentosa", RealtimeMobilityType.Vehicle, 0.66f, 0.10f, 1.60f, 0.092f)
            };
        }

        private static BermudaZoneData Zone(string id, string name, float x, float y, float loot, float cover, float high, float hot)
        {
            return new BermudaZoneData
            {
                zoneId = id,
                displayName = name,
                x = x,
                y = y,
                lootDensity = loot,
                coverDensity = cover,
                verticalAdvantage = high,
                hotdropWeight = hot,
                routeRisk = 1f - cover * 0.35f + hot * 0.25f,
                bridgeRisk = id == "sentosa" || id == "riverside" || id == "capetown" ? 0.72f : 0.18f,
                openFieldRisk = id == "hangar" || id == "plantation" || id == "mars" ? 0.72f : 0.35f
            };
        }

        private static BermudaSubZoneData SubZone(BermudaZoneData zone, string suffix, string label, float dx, float dy, float loot, float cover, float high, float indoor, float sight)
        {
            return new BermudaSubZoneData
            {
                subZoneId = zone.zoneId + "_" + suffix,
                zoneId = zone.zoneId,
                displayName = zone.displayName + " " + label,
                x = Clamp01(zone.x + dx),
                y = Clamp01(zone.y + dy),
                radius = 0.035f,
                lootDensity = ClampScore(zone.lootDensity * loot),
                coverDensity = ClampScore(zone.coverDensity * cover),
                verticalAdvantage = ClampScore(zone.verticalAdvantage * high),
                indoorRatio = indoor,
                routeRisk = zone.routeRisk,
                sightValue = ClampScore(zone.verticalAdvantage * sight),
                mobilityAccess = zone.bridgeRisk > 0.55f ? 0.80f : zone.hotdropWeight > 0.80f ? 0.55f : 0.35f
            };
        }

        private static BermudaRouteEdgeData Route(string id, string from, string to, float distance, float cover, float choke, float open, float bridge, float mobility)
        {
            return new BermudaRouteEdgeData
            {
                routeId = id,
                fromZoneId = from,
                toZoneId = to,
                distanceCost = distance,
                coverBonus = cover,
                chokeRisk = choke,
                openFieldRisk = open,
                bridgeRisk = bridge,
                mobilityBonus = mobility
            };
        }

        private static RealtimeMobilityNodeData Mobility(string id, RealtimeMobilityType type, float x, float y, float speed, float noise)
        {
            return new RealtimeMobilityNodeData
            {
                nodeId = id,
                type = type,
                x = x,
                y = y,
                speedMultiplier = speed,
                noiseRadius = noise
            };
        }

        private static float Clamp01(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }

        private static float ClampScore(float value)
        {
            if (value < 0f) return 0f;
            if (value > 1f) return 1f;
            return value;
        }
    }
}
