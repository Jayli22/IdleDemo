using System;
using System.Collections.Generic;
using IdleDemo.Data;
using static IdleDemo.Simulation.RealtimeBattleMathUtility;

namespace IdleDemo.Simulation
{
    internal static class RealtimeBattleLootSystem
    {
        public static void UpdateLoot(
            List<RealtimeTeamState> teams,
            List<RealtimeMemberState> members,
            List<BermudaZoneData> zones,
            List<BermudaSubZoneData> subZones,
            RealtimeBattleTileMap tileMap,
            RealtimeBattleResult result,
            Random random,
            float time,
            float tickSeconds)
        {
            foreach (var team in teams)
            {
                if (team.aliveCount <= 0)
                {
                    continue;
                }

                var zone = FindZone(zones, team.currentZoneId);
                var subZone = FindSubZone(subZones, team.currentSubZoneId) ?? FindNearestSubZone(subZones, team.x, team.y);
                var teamTile = RealtimeBattleTileQueryService.GetTile(tileMap, team.currentTileId) ?? RealtimeBattleTileQueryService.WorldToTile(tileMap, team.x, team.y);
                var lootDensity = ResolveLootDensity(zone, subZone, teamTile);

                for (var i = 0; i < members.Count; i++)
                {
                    var member = members[i];
                    if (member.teamId != team.teamId || !member.alive || member.knocked || !IsLootingIntent(member.localIntent))
                    {
                        continue;
                    }

                    var memberTile = RealtimeBattleTileQueryService.GetTile(tileMap, member.currentTileId) ?? RealtimeBattleTileQueryService.WorldToTile(tileMap, member.x, member.y);
                    var memberLootDensity = ResolveLootDensity(zone, subZone, memberTile);
                    var gainMultiplier = IsAirdropTarget(member) ? 1.85f : member.localIntent == RealtimeMemberIntent.Loot ? 1.00f : 0.68f;
                    member.personalResourceScore = ClampScore(member.personalResourceScore + memberLootDensity * (0.06f + member.brMastery * 0.0009f) * gainMultiplier);
                    team.resourceScore = ClampScore(team.resourceScore + memberLootDensity * 0.028f * gainMultiplier);
                    team.armorScore = ClampScore(team.armorScore + memberLootDensity * 0.019f * gainMultiplier);
                    ImproveInventoryFromLoot(member, zone, subZone, memberTile, gainMultiplier, random);
                    if (time % 20f < tickSeconds)
                    {
                        member.shield = Math.Min(100, member.shield + (int)Math.Round(memberLootDensity * 7f * gainMultiplier));
                    }

                    if (member.personalResourceScore > 58f)
                    {
                        member.weaponType = RealtimeTacticProfiles.ChooseLootUpgrade(team, member.role, member.weaponType, zone, IsAirdropTarget(member));
                        member.inventory.primaryWeapon = member.weaponType;
                        member.weaponMastery = ClampScore(member.weaponMastery + memberLootDensity * 0.18f * gainMultiplier);
                        if (result != null && random.NextDouble() < 0.004d * tickSeconds)
                        {
                            RealtimeBattleEventLog.Add(result, time, RealtimeEventType.LootFound, team.teamId, -1, team.currentZoneId, team.isPlayerTeam ? 3 : 1,
                                RealtimeBattleEventLog.TimeLabel(time) + " " + team.teamName + " 在 " + zone.displayName + " 完成关键装备成型。");
                        }
                    }
                }

                if (time % 18f < tickSeconds && team.healingCount < 5 && team.resourceScore > 45f)
                {
                    team.healingCount++;
                }
            }
        }

        private static bool IsLootingIntent(RealtimeMemberIntent intent)
        {
            return intent == RealtimeMemberIntent.Loot
                   || intent == RealtimeMemberIntent.Scout
                   || intent == RealtimeMemberIntent.HoldAngle;
        }

        private static bool IsAirdropTarget(RealtimeMemberState member)
        {
            return Distance(member.targetX, member.targetY, 0.62f, 0.50f) < 0.050f
                   && (member.localIntent == RealtimeMemberIntent.Scout || member.localIntent == RealtimeMemberIntent.HoldAngle);
        }

        private static void ImproveInventoryFromLoot(RealtimeMemberState member, BermudaZoneData zone, BermudaSubZoneData subZone, RealtimeBattleTile tile, float gainMultiplier, Random random)
        {
            var lootDensity = ResolveLootDensity(zone, subZone, tile);
            member.inventory.ammoScore = ClampScore(member.inventory.ammoScore + lootDensity * 0.16f * gainMultiplier);
            member.inventory.repairScore = ClampScore(member.inventory.repairScore + lootDensity * 0.10f * gainMultiplier);
            member.inventory.throwableScore = ClampScore(member.inventory.throwableScore + lootDensity * 0.07f * gainMultiplier);
            if (random.NextDouble() < lootDensity * 0.012d * gainMultiplier)
            {
                member.inventory.medkitCount = Math.Min(5, member.inventory.medkitCount + 1);
            }

            if (random.NextDouble() < lootDensity * 0.010d * gainMultiplier)
            {
                member.inventory.glooWallCount = Math.Min(4, member.inventory.glooWallCount + 1);
            }

            if (member.personalResourceScore > 46f && random.NextDouble() < lootDensity * 0.008d * gainMultiplier)
            {
                member.inventory.armorLevel = Math.Min(3, member.inventory.armorLevel + 1);
                member.inventory.helmetLevel = Math.Min(3, member.inventory.helmetLevel + 1);
            }
        }

        private static float ResolveLootDensity(BermudaZoneData zone, BermudaSubZoneData subZone, RealtimeBattleTile tile)
        {
            var baseLoot = subZone == null ? zone.lootDensity : subZone.lootDensity;
            if (tile == null)
            {
                return baseLoot;
            }

            return ClampScore(baseLoot * 0.55f + tile.lootDensity * 0.45f);
        }

    }
}
