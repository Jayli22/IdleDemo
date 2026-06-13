using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal sealed class RealtimeBattleTeamBuildResult
    {
        public readonly List<RealtimeTeamState> teams = new List<RealtimeTeamState>();
        public readonly List<RealtimeMemberState> members = new List<RealtimeMemberState>();
    }

    internal sealed class RealtimeBattleTeamBuilder
    {
        private const int TeamCount = 16;
        private const int TeamSize = 4;

        private readonly string[] aiNames =
        {
            "Rift Wolves", "Kalahari Ace", "North Mill", "Peak Hunters",
            "Clock Raiders", "Sentosa Edge", "Pochinok Four", "Mars Unit",
            "Bimasakti Rush", "Shipyard Guard", "Factory Zero", "Cape Town Line",
            "Hangar Vets", "Riverside Fox", "Observatory Eye"
        };

        public RealtimeBattleTeamBuildResult Build(MatchSetup setup, List<BermudaZoneData> zones, List<BermudaSubZoneData> subZones, Random random)
        {
            var result = new RealtimeBattleTeamBuildResult();
            var dropZoneUseCount = new Dictionary<string, int>();
            var playerTeam = CreatePlayerTeam(setup, zones, subZones, random, result.members);
            RegisterDropZone(dropZoneUseCount, playerTeam.currentZoneId);
            result.teams.Add(playerTeam);

            for (var i = 2; i <= TeamCount; i++)
            {
                var style = PickAiStyle(i);
                var zone = PickDropZone(zones, style, random, dropZoneUseCount);
                var anchorSubZone = PickTeamAnchorSubZone(subZones, zone, style, random);
                RegisterDropZone(dropZoneUseCount, zone.zoneId);
                var team = new RealtimeTeamState
                {
                    teamId = i,
                    teamName = aiNames[i - 2],
                    isPlayerTeam = false,
                    style = style,
                    tactic = TacticForStyle(style),
                    lootPreference = LootForStyle(style),
                    intent = RealtimeTeamIntent.Drop,
                    currentZoneId = zone.zoneId,
                    currentSubZoneId = anchorSubZone.subZoneId,
                    x = Clamp01(anchorSubZone.x + RandomRange(random, -0.018f, 0.018f)),
                    y = Clamp01(anchorSubZone.y + RandomRange(random, -0.018f, 0.018f)),
                    targetX = anchorSubZone.x,
                    targetY = anchorSubZone.y,
                    resourceScore = 25f + (float)random.NextDouble() * 18f,
                    armorScore = 20f + (float)random.NextDouble() * 20f,
                    closeFirepower = StyleFirepower(style, 0),
                    midFirepower = StyleFirepower(style, 1),
                    longFirepower = StyleFirepower(style, 2),
                    morale = 52f + (float)random.NextDouble() * 24f,
                    visibleToPlayer = false
                };

                for (var member = 0; member < TeamSize; member++)
                {
                    var role = (PlayerRole)member;
                    var weapon = PickAiWeapon(style, role, random);
                    var memberSubZone = PickMemberDropSubZone(subZones, zone, style, member, random);
                    AddDetachedMember(result.members, team, member, "AI" + i + "_" + member, "AI-" + i + "-" + (member + 1), role, weapon, 100, 50, random,
                        AiSkill(style, role, 58f, random),
                        AiAwareness(style, role, random),
                        AiBrMastery(style, random),
                        AiMovement(style, role, random),
                        AiRescue(role, random),
                        AiWeaponMastery(style, role, weapon, random),
                        team.resourceScore * 0.45f,
                        memberSubZone);
                }

                RealtimeTeamStateUtility.SyncTeamCounts(team, result.members);
                RealtimeTeamStateUtility.RecenterTeamOnAliveMembers(team, result.members);
                result.teams.Add(team);
            }

            return result;
        }

        public static BermudaSubZoneData PickLootSubZone(List<BermudaSubZoneData> subZones, RealtimeTeamState team, Random random)
        {
            var candidates = subZones.FindAll(s => s.zoneId == team.currentZoneId);
            if (candidates.Count == 0)
            {
                return null;
            }

            if (team.style == RealtimeTeamStyle.SniperNest)
            {
                candidates.Sort((a, b) => b.sightValue.CompareTo(a.sightValue));
            }
            else if (team.style == RealtimeTeamStyle.EdgeLoot)
            {
                candidates.Sort((a, b) => a.routeRisk.CompareTo(b.routeRisk));
            }
            else
            {
                candidates.Sort((a, b) => b.lootDensity.CompareTo(a.lootDensity));
            }

            return candidates[Math.Min(candidates.Count - 1, random.Next(Math.Min(2, candidates.Count)))];
        }

        private static RealtimeTeamState CreatePlayerTeam(MatchSetup setup, List<BermudaZoneData> zones, List<BermudaSubZoneData> subZones, Random random, List<RealtimeMemberState> members)
        {
            var style = RealtimeTeamStyle.Player;
            var tactic = setup == null || setup.team == null ? TacticType.Balanced : setup.team.tactic;
            var lootPreference = setup == null || setup.team == null ? LootPreferenceType.Balanced : setup.team.lootPreference;
            var preferredZone = RealtimeTacticProfiles.PickPlayerDropZone(setup, zones, random);
            var preferredSubZone = PickTeamAnchorSubZone(subZones, preferredZone, style, random);
            var team = new RealtimeTeamState
            {
                teamId = 1,
                teamName = "Booyah Academy",
                isPlayerTeam = true,
                style = style,
                tactic = tactic,
                lootPreference = lootPreference,
                intent = RealtimeTeamIntent.Drop,
                currentZoneId = preferredZone.zoneId,
                currentSubZoneId = preferredSubZone.subZoneId,
                x = Clamp01(preferredSubZone.x + RandomRange(random, -0.014f, 0.014f)),
                y = Clamp01(preferredSubZone.y + RandomRange(random, -0.014f, 0.014f)),
                targetX = preferredSubZone.x,
                targetY = preferredSubZone.y,
                resourceScore = 30f,
                armorScore = 25f,
                visibleToPlayer = true
            };

            if (setup != null && setup.team != null && setup.team.players != null)
            {
                foreach (var player in setup.team.players)
                {
                    var role = PlayerAttributeUtility.GetActiveRole(player);
                    var weapon = PreferredWeaponForRoleAndLoot(role, setup.team.lootPreference);
                    var memberSubZone = PickMemberDropSubZone(subZones, preferredZone, style, RealtimeTeamStateUtility.CountTeamMembers(members, team.teamId), random);
                    AddDetachedMember(members, team, RealtimeTeamStateUtility.CountTeamMembers(members, team.teamId), player.playerId, player.displayName, role, weapon, 100, Math.Max(35, player.state.currentStamina / 2), random,
                        player.growth.shooting,
                        player.natural.awareness,
                        player.growth.brMastery,
                        (player.growth.staminaBase + player.state.currentStamina) * 0.5f,
                        role == PlayerRole.Support ? Math.Max(player.growth.teamChemistry, player.natural.communication) : player.growth.teamChemistry * 0.65f + player.natural.communication * 0.35f,
                        PlayerAttributeUtility.GetWeaponMastery(player, weapon),
                        30f + player.growth.mapMastery * 0.20f,
                        memberSubZone);

                    team.closeFirepower += PlayerAttributeUtility.GetWeaponMastery(player, WeaponType.Smg) * 0.16f + player.growth.shooting * 0.09f;
                    team.midFirepower += PlayerAttributeUtility.GetWeaponMastery(player, WeaponType.Ar) * 0.14f + player.growth.shooting * 0.10f;
                    team.longFirepower += PlayerAttributeUtility.GetWeaponMastery(player, WeaponType.Sniper) * 0.12f + player.natural.awareness * 0.08f;
                    team.morale += player.state.morale * 0.10f;
                }
            }

            while (RealtimeTeamStateUtility.CountTeamMembers(members, team.teamId) < TeamSize)
            {
                var slot = RealtimeTeamStateUtility.CountTeamMembers(members, team.teamId);
                AddDetachedMember(members, team, slot, "P_FILL_" + slot, "Sub" + slot, PlayerRole.Assault, WeaponType.Ar, 100, 50, random, subZone: PickMemberDropSubZone(subZones, preferredZone, style, slot, random));
            }

            RealtimeTeamStateUtility.SyncTeamCounts(team, members);
            RealtimeTeamStateUtility.RecenterTeamOnAliveMembers(team, members);
            team.closeFirepower = ClampScore(team.closeFirepower);
            team.midFirepower = ClampScore(team.midFirepower);
            team.longFirepower = ClampScore(team.longFirepower);
            team.morale = ClampScore(team.morale);
            return team;
        }

        private static RealtimeTeamStyle PickAiStyle(int teamId)
        {
            switch (teamId % 5)
            {
                case 0: return RealtimeTeamStyle.AggressiveRush;
                case 1: return RealtimeTeamStyle.ZoneControl;
                case 2: return RealtimeTeamStyle.SniperNest;
                case 3: return RealtimeTeamStyle.EdgeLoot;
                default: return RealtimeTeamStyle.VeteranBalanced;
            }
        }

        private static TacticType TacticForStyle(RealtimeTeamStyle style)
        {
            if (style == RealtimeTeamStyle.AggressiveRush) return TacticType.Aggressive;
            if (style == RealtimeTeamStyle.ZoneControl || style == RealtimeTeamStyle.SniperNest) return TacticType.Stable;
            return TacticType.Balanced;
        }

        private static LootPreferenceType LootForStyle(RealtimeTeamStyle style)
        {
            if (style == RealtimeTeamStyle.AggressiveRush) return LootPreferenceType.CloseRange;
            if (style == RealtimeTeamStyle.SniperNest) return LootPreferenceType.LongRange;
            if (style == RealtimeTeamStyle.ZoneControl) return LootPreferenceType.Rifle;
            return LootPreferenceType.Balanced;
        }

        private static void RegisterDropZone(Dictionary<string, int> dropZoneUseCount, string zoneId)
        {
            if (!dropZoneUseCount.ContainsKey(zoneId))
            {
                dropZoneUseCount[zoneId] = 0;
            }

            dropZoneUseCount[zoneId]++;
        }

        private static BermudaZoneData PickDropZone(List<BermudaZoneData> zones, RealtimeTeamStyle style, Random random, Dictionary<string, int> dropZoneUseCount)
        {
            if (style == RealtimeTeamStyle.AggressiveRush)
            {
                var hot = zones.FindAll(z => z.hotdropWeight >= 0.84f);
                if (hot.Count == 0) hot = zones;
                return hot[random.Next(hot.Count)];
            }

            if (style == RealtimeTeamStyle.SniperNest)
            {
                var high = zones.FindAll(z => z.verticalAdvantage >= 0.80f);
                if (high.Count == 0) high = zones;
                if (random.NextDouble() < 0.35d)
                {
                    return high[random.Next(high.Count)];
                }

                high.Sort((a, b) => GetDropZoneUseCount(dropZoneUseCount, a.zoneId).CompareTo(GetDropZoneUseCount(dropZoneUseCount, b.zoneId)));
                return high[random.Next(Math.Min(high.Count, 5))];
            }

            if (style == RealtimeTeamStyle.EdgeLoot)
            {
                var edge = zones.FindAll(z => z.x < 0.25f || z.x > 0.75f || z.y < 0.18f || z.y > 0.78f);
                if (edge.Count == 0) edge = zones;
                edge.Sort((a, b) => GetDropZoneUseCount(dropZoneUseCount, a.zoneId).CompareTo(GetDropZoneUseCount(dropZoneUseCount, b.zoneId)));
                return edge[random.Next(Math.Min(edge.Count, 6))];
            }

            var candidates = zones.FindAll(z => GetDropZoneUseCount(dropZoneUseCount, z.zoneId) <= 1 || random.NextDouble() < z.hotdropWeight * 0.35f);
            if (candidates.Count == 0)
            {
                candidates = zones;
            }

            return candidates[random.Next(candidates.Count)];
        }

        private static int GetDropZoneUseCount(Dictionary<string, int> dropZoneUseCount, string zoneId)
        {
            return dropZoneUseCount.TryGetValue(zoneId, out var count) ? count : 0;
        }

        private static BermudaSubZoneData PickTeamAnchorSubZone(List<BermudaSubZoneData> subZones, BermudaZoneData zone, RealtimeTeamStyle style, Random random)
        {
            var candidates = subZones.FindAll(s => s.zoneId == zone.zoneId);
            if (candidates.Count == 0)
            {
                return new BermudaSubZoneData { subZoneId = zone.zoneId + "_core", zoneId = zone.zoneId, displayName = zone.displayName, x = zone.x, y = zone.y, lootDensity = zone.lootDensity, coverDensity = zone.coverDensity, verticalAdvantage = zone.verticalAdvantage };
            }

            if (style == RealtimeTeamStyle.SniperNest)
            {
                candidates.Sort((a, b) => b.verticalAdvantage.CompareTo(a.verticalAdvantage));
                return candidates[0];
            }

            if (style == RealtimeTeamStyle.AggressiveRush)
            {
                candidates.Sort((a, b) => b.lootDensity.CompareTo(a.lootDensity));
                return candidates[0];
            }

            return candidates[random.Next(candidates.Count)];
        }

        private static BermudaSubZoneData PickMemberDropSubZone(List<BermudaSubZoneData> subZones, BermudaZoneData zone, RealtimeTeamStyle style, int slotIndex, Random random)
        {
            var candidates = subZones.FindAll(s => s.zoneId == zone.zoneId);
            if (candidates.Count == 0)
            {
                return PickTeamAnchorSubZone(subZones, zone, style, random);
            }

            if (style == RealtimeTeamStyle.AggressiveRush && slotIndex < 2)
            {
                candidates.Sort((a, b) => b.lootDensity.CompareTo(a.lootDensity));
                return candidates[0];
            }

            if (slotIndex == 1 || style == RealtimeTeamStyle.SniperNest)
            {
                candidates.Sort((a, b) => b.verticalAdvantage.CompareTo(a.verticalAdvantage));
                return candidates[0];
            }

            if (slotIndex == 3)
            {
                candidates.Sort((a, b) => b.coverDensity.CompareTo(a.coverDensity));
                return candidates[0];
            }

            return candidates[random.Next(candidates.Count)];
        }

        private static WeaponType PickAiWeapon(RealtimeTeamStyle style, PlayerRole role, Random random)
        {
            if (style == RealtimeTeamStyle.AggressiveRush)
            {
                if (role == PlayerRole.Assault) return random.NextDouble() < 0.55d ? WeaponType.Smg : WeaponType.Shotgun;
                if (role == PlayerRole.Support) return WeaponType.Lmg;
                return WeaponType.Ar;
            }

            if (style == RealtimeTeamStyle.SniperNest)
            {
                if (role == PlayerRole.Sniper) return random.NextDouble() < 0.65d ? WeaponType.Sniper : WeaponType.Marksman;
                if (role == PlayerRole.Commander) return WeaponType.Marksman;
                return WeaponType.Ar;
            }

            if (style == RealtimeTeamStyle.ZoneControl)
            {
                if (role == PlayerRole.Sniper) return WeaponType.Marksman;
                if (role == PlayerRole.Support) return WeaponType.Lmg;
                return WeaponType.Ar;
            }

            if (style == RealtimeTeamStyle.EdgeLoot)
            {
                if (role == PlayerRole.Assault) return WeaponType.Smg;
                if (role == PlayerRole.Sniper) return WeaponType.Marksman;
                return random.NextDouble() < 0.65d ? WeaponType.Ar : WeaponType.Lmg;
            }

            if (role == PlayerRole.Assault) return WeaponType.Smg;
            if (role == PlayerRole.Sniper) return random.NextDouble() < 0.50d ? WeaponType.Sniper : WeaponType.Marksman;
            if (role == PlayerRole.Support) return WeaponType.Lmg;
            return WeaponType.Ar;
        }

        private static void AddDetachedMember(
            List<RealtimeMemberState> members,
            RealtimeTeamState team,
            int slotIndex,
            string playerId,
            string displayName,
            PlayerRole role,
            WeaponType weaponType,
            int health,
            int shield,
            Random random,
            float shootingSkill = 60f,
            float awarenessSkill = 60f,
            float brMastery = 60f,
            float movementSkill = 60f,
            float rescueSkill = 50f,
            float weaponMastery = 50f,
            float personalResourceScore = 25f,
            BermudaSubZoneData subZone = null)
        {
            var angle = (float)(Math.PI * 2d * slotIndex / TeamSize);
            var radius = 0.008f + (float)random.NextDouble() * 0.010f;
            var baseX = subZone == null ? team.x : subZone.x;
            var baseY = subZone == null ? team.y : subZone.y;
            var x = Clamp01(baseX + (float)Math.Cos(angle) * radius);
            var y = Clamp01(baseY + (float)Math.Sin(angle) * radius);
            members.Add(new RealtimeMemberState
            {
                playerId = playerId,
                displayName = displayName,
                teamId = team.teamId,
                slotIndex = slotIndex,
                role = role,
                health = health,
                shield = shield,
                weaponType = weaponType,
                inventory = CreateStartingInventory(weaponType, shield),
                shootingSkill = ClampScore(shootingSkill),
                awarenessSkill = ClampScore(awarenessSkill),
                brMastery = ClampScore(brMastery),
                movementSkill = ClampScore(movementSkill),
                rescueSkill = ClampScore(rescueSkill),
                weaponMastery = ClampScore(weaponMastery),
                personalResourceScore = ClampScore(personalResourceScore),
                x = x,
                y = y,
                targetX = x,
                targetY = y,
                currentSubZoneId = subZone == null ? team.currentSubZoneId : subZone.subZoneId,
                groupId = slotIndex < 2 ? 0 : 1,
                localIntent = RealtimeMemberIntent.Loot,
                sightRange = 0.030f + ClampScore(awarenessSkill) * 0.00025f,
                hearingRange = 0.045f + ClampScore(awarenessSkill) * 0.00030f,
                coverScore = subZone == null ? 35f : ClampScore(subZone.coverDensity * 100f),
                alive = true
            });
        }

        private static RealtimeInventoryState CreateStartingInventory(WeaponType weaponType, int shield)
        {
            return new RealtimeInventoryState
            {
                primaryWeapon = weaponType,
                secondaryWeapon = weaponType == WeaponType.Sniper ? WeaponType.Ar : WeaponType.Smg,
                ammoScore = weaponType == WeaponType.Shotgun ? 24f : 38f,
                armorLevel = shield >= 70 ? 2 : 1,
                helmetLevel = 1,
                medkitCount = 1,
                repairScore = 18f,
                throwableScore = 8f,
                glooWallCount = shield >= 60 ? 1 : 0
            };
        }

        private static float AiSkill(RealtimeTeamStyle style, PlayerRole role, float baseline, Random random)
        {
            var value = baseline + RandomRange(random, -8f, 10f);
            if (style == RealtimeTeamStyle.AggressiveRush && role == PlayerRole.Assault) value += 10f;
            if (style == RealtimeTeamStyle.SniperNest && role == PlayerRole.Sniper) value += 12f;
            if (style == RealtimeTeamStyle.VeteranBalanced) value += 5f;
            return ClampScore(value);
        }

        private static float AiAwareness(RealtimeTeamStyle style, PlayerRole role, Random random)
        {
            var value = 56f + RandomRange(random, -6f, 12f);
            if (role == PlayerRole.Commander) value += 12f;
            if (style == RealtimeTeamStyle.ZoneControl || style == RealtimeTeamStyle.SniperNest) value += 8f;
            return ClampScore(value);
        }

        private static float AiBrMastery(RealtimeTeamStyle style, Random random)
        {
            var value = 54f + RandomRange(random, -6f, 14f);
            if (style == RealtimeTeamStyle.VeteranBalanced || style == RealtimeTeamStyle.ZoneControl) value += 8f;
            return ClampScore(value);
        }

        private static float AiMovement(RealtimeTeamStyle style, PlayerRole role, Random random)
        {
            var value = 56f + RandomRange(random, -8f, 12f);
            if (style == RealtimeTeamStyle.EdgeLoot || role == PlayerRole.Assault) value += 7f;
            return ClampScore(value);
        }

        private static float AiRescue(PlayerRole role, Random random)
        {
            var value = 48f + RandomRange(random, -8f, 12f);
            if (role == PlayerRole.Support || role == PlayerRole.Commander) value += 14f;
            return ClampScore(value);
        }

        private static float AiWeaponMastery(RealtimeTeamStyle style, PlayerRole role, WeaponType weapon, Random random)
        {
            var value = 48f + RandomRange(random, -8f, 14f);
            if (role == PlayerRole.Assault && (weapon == WeaponType.Smg || weapon == WeaponType.Shotgun)) value += 12f;
            if (role == PlayerRole.Sniper && (weapon == WeaponType.Sniper || weapon == WeaponType.Marksman)) value += 14f;
            if (style == RealtimeTeamStyle.VeteranBalanced) value += 5f;
            return ClampScore(value);
        }

        private static float StyleFirepower(RealtimeTeamStyle style, int slot)
        {
            if (style == RealtimeTeamStyle.AggressiveRush) return slot == 0 ? 78f : slot == 1 ? 56f : 38f;
            if (style == RealtimeTeamStyle.SniperNest) return slot == 2 ? 82f : slot == 1 ? 58f : 42f;
            if (style == RealtimeTeamStyle.ZoneControl) return slot == 1 ? 72f : 58f;
            if (style == RealtimeTeamStyle.EdgeLoot) return 50f + slot * 6f;
            return 62f;
        }

        private static WeaponType PreferredWeaponForRoleAndLoot(PlayerRole role, LootPreferenceType loot)
        {
            if (loot == LootPreferenceType.LongRange || role == PlayerRole.Sniper) return WeaponType.Sniper;
            if (loot == LootPreferenceType.CloseRange || role == PlayerRole.Assault) return WeaponType.Smg;
            if (role == PlayerRole.Support) return WeaponType.Lmg;
            return WeaponType.Ar;
        }

        private static float RandomRange(Random random, float min, float max)
        {
            return min + (float)random.NextDouble() * (max - min);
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
            if (value > 100f) return 100f;
            return value;
        }
    }
}
