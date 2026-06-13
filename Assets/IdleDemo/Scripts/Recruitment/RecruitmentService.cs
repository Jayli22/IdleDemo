using System.Collections.Generic;
using IdleDemo.Club;
using IdleDemo.Data;

namespace IdleDemo.Recruitment
{
    public sealed class RecruitmentResult
    {
        public PlayerData player;
        public int fragmentsGained;
        public string message;
    }

    public sealed class RecruitmentOffer
    {
        public PlayerData candidate;
        public int signCost;
        public bool alreadyOwned;
        public bool resolved;
        public bool detailedScouted;
    }

    public sealed class RecruitmentService
    {
        private readonly List<PlayerData> candidates;

        public RecruitmentService()
        {
            candidates = new List<PlayerData>
            {
                CreateCandidate("P013", "Leo", PlayerRole.Assault, LearningAbility.C, WeaponType.Smg, 52, 50, PlayerRarity.Common),
                CreateCandidate("P014", "Vera", PlayerRole.Support, LearningAbility.C, WeaponType.Ar, 50, 54, PlayerRarity.Common),
                CreateCandidate("P015", "Omar", PlayerRole.Commander, LearningAbility.B, WeaponType.Ar, 54, 56, PlayerRarity.Common),
                CreateCandidate("P016", "Rina", PlayerRole.Sniper, LearningAbility.C, WeaponType.Marksman, 55, 52, PlayerRarity.Common),
                CreateCandidate("P005", "Nora", PlayerRole.Sniper, LearningAbility.S, WeaponType.Marksman, 74, 64, PlayerRarity.Elite),
                CreateCandidate("P006", "Kai", PlayerRole.Assault, LearningAbility.B, WeaponType.Shotgun, 70, 70, PlayerRarity.Rare),
                CreateCandidate("P007", "Iris", PlayerRole.Support, LearningAbility.A, WeaponType.Lmg, 62, 76, PlayerRarity.Rare),
                CreateCandidate("P008", "Tao", PlayerRole.Commander, LearningAbility.B, WeaponType.Ar, 66, 72, PlayerRarity.Rare),
                CreateCandidate("P009", "Sofia", PlayerRole.Sniper, LearningAbility.A, WeaponType.Sniper, 78, 70, PlayerRarity.Elite),
                CreateCandidate("P010", "Bruno", PlayerRole.Assault, LearningAbility.C, WeaponType.Smg, 80, 74, PlayerRarity.Rare),
                CreateCandidate("P011", "Mei", PlayerRole.Support, LearningAbility.S, WeaponType.Ar, 64, 78, PlayerRarity.Elite),
                CreateCandidate("P012", "Arun", PlayerRole.Commander, LearningAbility.A, WeaponType.Ar, 72, 82, PlayerRarity.Star),
                CreateCandidate("P017", "Nova", PlayerRole.Assault, LearningAbility.S, WeaponType.Smg, 88, 88, PlayerRarity.SuperStar)
            };
        }

        public List<RecruitmentOffer> RefreshOffers(ClubState club, List<PlayerData> ownedPlayers)
        {
            if (club.tryoutTickets <= 0)
            {
                return new List<RecruitmentOffer>();
            }

            club.tryoutTickets--;
            club.recruitCount++;

            var offers = new List<RecruitmentOffer>();
            var pool = GetReputationCandidatePool(club.reputation);
            var startIndex = (club.recruitCount - 1) * 3;
            for (var i = 0; i < 3; i++)
            {
                var candidate = ClonePlayer(pool[(startIndex + i) % pool.Count]);
                offers.Add(new RecruitmentOffer
                {
                    candidate = candidate,
                    signCost = GetSignCost(candidate.rarity),
                    alreadyOwned = ownedPlayers.Exists(p => p.playerId == candidate.playerId)
                });
            }

            return offers;
        }

        public string DescribeReputationTier(int reputation)
        {
            if (reputation >= 520)
            {
                return "超级巨星邀约";
            }

            if (reputation >= 360)
            {
                return "明星邀约";
            }

            if (reputation >= 220)
            {
                return "精英试训";
            }

            if (reputation >= 120)
            {
                return "职业新秀";
            }

            return "青训海选";
        }

        public RecruitmentResult TrySignOffer(ClubState club, List<PlayerData> ownedPlayers, RecruitmentOffer offer)
        {
            if (offer == null || offer.candidate == null)
            {
                return new RecruitmentResult { message = "当前没有可签约候选。" };
            }

            if (offer.resolved)
            {
                return new RecruitmentResult { message = "该候选已经处理过。" };
            }

            if (club.funds < offer.signCost)
            {
                return new RecruitmentResult { message = "资金不足，需要 " + offer.signCost + " 资金。" };
            }

            club.funds -= offer.signCost;
            offer.resolved = true;

            if (ownedPlayers.Exists(p => p.playerId == offer.candidate.playerId))
            {
                club.playerFragments += 10;
                return new RecruitmentResult
                {
                    fragmentsGained = 10,
                    message = "重复签约转为 10 个 Demo 碎片：" + offer.candidate.displayName
                };
            }

            var player = ClonePlayer(offer.candidate);
            ownedPlayers.Add(player);
            return new RecruitmentResult
            {
                player = player,
                message = "签约新选手：" + player.displayName + " / " + player.assignedRole + "，花费 " + offer.signCost + " 资金。"
            };
        }

        private static int GetSignCost(PlayerRarity rarity)
        {
            switch (rarity)
            {
                case PlayerRarity.SuperStar:
                    return 1400;
                case PlayerRarity.Star:
                    return 900;
                case PlayerRarity.Elite:
                    return 650;
                case PlayerRarity.Rare:
                    return 420;
                default:
                    return 260;
            }
        }

        private List<PlayerData> GetReputationCandidatePool(int reputation)
        {
            var pool = new List<PlayerData>();
            foreach (var candidate in candidates)
            {
                if (IsCandidateAvailableByReputation(candidate.rarity, reputation))
                {
                    pool.Add(candidate);
                }
            }

            return pool.Count > 0 ? pool : candidates;
        }

        private static bool IsCandidateAvailableByReputation(PlayerRarity rarity, int reputation)
        {
            if (reputation >= 520)
            {
                return rarity == PlayerRarity.Elite || rarity == PlayerRarity.Star || rarity == PlayerRarity.SuperStar;
            }

            if (reputation >= 360)
            {
                return rarity == PlayerRarity.Elite || rarity == PlayerRarity.Star;
            }

            if (reputation >= 220)
            {
                return rarity == PlayerRarity.Rare || rarity == PlayerRarity.Elite || rarity == PlayerRarity.Star;
            }

            if (reputation >= 120)
            {
                return rarity == PlayerRarity.Common || rarity == PlayerRarity.Rare || rarity == PlayerRarity.Elite;
            }

            return rarity == PlayerRarity.Common || rarity == PlayerRarity.Rare;
        }

        private static PlayerData CreateCandidate(
            string id,
            string name,
            PlayerRole role,
            LearningAbility learning,
            WeaponType weapon,
            int weaponMastery,
            int roleMastery,
            PlayerRarity rarity)
        {
            var player = new PlayerData
            {
                playerId = id,
                displayName = name,
                preferredRole = role,
                assignedRole = role,
                trainingFocus = TrainingFocusType.Shooting,
                rarity = rarity,
                learningAbility = learning,
                styleTag = CreateStyleTag(role, learning, rarity),
                natural =
                {
                    awareness = role == PlayerRole.Commander ? 76 : 64,
                    reaction = role == PlayerRole.Assault ? 76 : 62,
                    communication = role == PlayerRole.Support || role == PlayerRole.Commander ? 76 : 58,
                    pressureResistance = rarity == PlayerRarity.SuperStar || rarity == PlayerRarity.Star || rarity == PlayerRarity.Elite ? 74 : 64
                },
                growth =
                {
                    brMastery = 42,
                    mapMastery = 48,
                    shooting = role == PlayerRole.Assault || role == PlayerRole.Sniper ? 68 : 58,
                    matchExperience = 28,
                    staminaBase = 62,
                    teamChemistry = 40
                },
                state =
                {
                    morale = 70,
                    currentStamina = 90,
                    mindset = 65
                }
            };
            player.SetWeaponMastery(weapon, weaponMastery);
            SetRoleData(player, role, roleMastery);
            player.SetTacticUnderstanding(TacticType.Aggressive, 52);
            player.SetTacticUnderstanding(TacticType.Stable, 58);
            player.SetTacticUnderstanding(TacticType.Balanced, 60);
            return player;
        }

        private static PlayerData ClonePlayer(PlayerData source)
        {
            var clone = new PlayerData
            {
                playerId = source.playerId,
                displayName = source.displayName,
                preferredRole = source.preferredRole,
                assignedRole = source.assignedRole,
                trainingFocus = source.trainingFocus,
                rarity = source.rarity,
                learningAbility = source.learningAbility,
                styleTag = source.styleTag,
                natural =
                {
                    awareness = source.natural.awareness,
                    reaction = source.natural.reaction,
                    communication = source.natural.communication,
                    pressureResistance = source.natural.pressureResistance
                },
                growth =
                {
                    brMastery = source.growth.brMastery,
                    mapMastery = source.growth.mapMastery,
                    shooting = source.growth.shooting,
                    matchExperience = source.growth.matchExperience,
                    staminaBase = source.growth.staminaBase,
                    teamChemistry = source.growth.teamChemistry
                },
                state =
                {
                    morale = source.state.morale,
                    currentStamina = source.state.currentStamina,
                    mindset = source.state.mindset
                }
            };

            foreach (var item in source.weaponMastery)
            {
                clone.SetWeaponMastery(item.Key, item.Value);
            }

            foreach (var item in source.roleMastery)
            {
                clone.SetRoleMastery(item.Key, item.Value);
            }

            foreach (var item in source.roleAptitude)
            {
                clone.SetRoleAptitude(item.Key, item.Value);
            }

            foreach (var item in source.tacticUnderstanding)
            {
                clone.SetTacticUnderstanding(item.Key, item.Value);
            }

            return clone;
        }

        private static string CreateStyleTag(PlayerRole role, LearningAbility learning, PlayerRarity rarity)
        {
            if (rarity == PlayerRarity.SuperStar)
            {
                return "超级大心脏";
            }

            if (role == PlayerRole.Assault)
            {
                return learning == LearningAbility.S || learning == LearningAbility.A ? "残局收割" : "近战快枪";
            }

            if (role == PlayerRole.Sniper)
            {
                return "远点压制";
            }

            if (role == PlayerRole.Commander)
            {
                return "节奏发动机";
            }

            return "团队胶水";
        }

        private static void SetRoleData(PlayerData player, PlayerRole preferredRole, int preferredMastery)
        {
            var playerSeed = GetPlayerSeed(player.playerId);
            foreach (PlayerRole role in System.Enum.GetValues(typeof(PlayerRole)))
            {
                var roleOffset = (int)role * 9;
                player.SetRoleMastery(role, role == preferredRole ? preferredMastery : 40 + roleOffset / 2);
                player.SetRoleAptitude(role, role == preferredRole ? 80 : 48 + ((playerSeed + roleOffset) % 18));
            }
        }

        private static int GetPlayerSeed(string playerId)
        {
            var seed = 0;
            for (var i = 0; i < playerId.Length; i++)
            {
                seed += playerId[i];
            }

            return seed;
        }
    }
}
