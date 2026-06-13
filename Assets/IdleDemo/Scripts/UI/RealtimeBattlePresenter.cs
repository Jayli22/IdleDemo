using System.Collections.Generic;
using System.Text;
using IdleDemo.Data;
using UnityEngine;

namespace IdleDemo.UI
{
    internal static class RealtimeBattlePresenter
    {
        public static string BuildMemberName(RealtimeTeamState team, RealtimeMemberState member)
        {
            var prefix = team.isPlayerTeam ? "ALLY" : "T" + member.teamId.ToString("00");
            var role = GetMemberRoleLabel(member);
            if (team.isPlayerTeam && !string.IsNullOrEmpty(member.displayName))
            {
                return prefix + " " + role + " " + member.displayName;
            }

            return prefix + "-" + (member.slotIndex + 1) + " " + role;
        }

        public static Color GetTeamBaseColor(int teamId)
        {
            switch ((teamId - 1) % 16)
            {
                case 0: return new Color(0.10f, 0.82f, 0.58f, 0.96f);
                case 1: return new Color(0.94f, 0.24f, 0.24f, 0.94f);
                case 2: return new Color(0.24f, 0.56f, 1.00f, 0.94f);
                case 3: return new Color(1.00f, 0.70f, 0.18f, 0.94f);
                case 4: return new Color(0.74f, 0.40f, 1.00f, 0.94f);
                case 5: return new Color(0.20f, 0.86f, 0.92f, 0.94f);
                case 6: return new Color(1.00f, 0.42f, 0.76f, 0.94f);
                case 7: return new Color(0.62f, 0.90f, 0.30f, 0.94f);
                case 8: return new Color(1.00f, 0.52f, 0.18f, 0.94f);
                case 9: return new Color(0.50f, 0.68f, 1.00f, 0.94f);
                case 10: return new Color(0.95f, 0.90f, 0.28f, 0.94f);
                case 11: return new Color(0.95f, 0.34f, 0.42f, 0.94f);
                case 12: return new Color(0.34f, 0.95f, 0.48f, 0.94f);
                case 13: return new Color(0.70f, 0.78f, 0.92f, 0.94f);
                case 14: return new Color(0.86f, 0.58f, 0.28f, 0.94f);
                default: return new Color(0.58f, 0.92f, 0.76f, 0.94f);
            }
        }

        public static string BuildPlayerTeamText(RealtimeTeamState playerTeam)
        {
            if (playerTeam == null)
            {
                return "- None";
            }

            return "- Zone: " + playerTeam.currentZoneId
                   + "\n- Intent: " + DescribeIntent(playerTeam.intent)
                   + "\n- Alive: " + playerTeam.aliveCount + "/4, knocked " + playerTeam.knockedCount
                   + "\n- Resource: " + playerTeam.resourceScore.ToString("0") + ", armor " + playerTeam.armorScore.ToString("0") + ", healing " + playerTeam.healingCount
                   + "\n- Firepower: close " + playerTeam.closeFirepower.ToString("0") + " / mid " + playerTeam.midFirepower.ToString("0") + " / long " + playerTeam.longFirepower.ToString("0");
        }

        public static string BuildEventText(List<RealtimeEventData> events)
        {
            if (events == null || events.Count == 0)
            {
                return "- None";
            }

            var sb = new StringBuilder();
            foreach (var item in events)
            {
                sb.AppendLine("- " + item.text);
            }

            return sb.ToString();
        }

        public static string FormatTime(float time)
        {
            var minutes = Mathf.FloorToInt(time / 60f);
            var seconds = Mathf.FloorToInt(time % 60f);
            return minutes.ToString("00") + ":" + seconds.ToString("00");
        }

        public static string DescribeCircle(RealtimeCircleState circle)
        {
            var phase = circle.phase == RealtimeCirclePhase.Shrinking ? "Shrinking" : circle.phase == RealtimeCirclePhase.Locked ? "Locked" : "Waiting";
            return phase + " / radius " + circle.radius.ToString("0.00") + " / " + circle.timeToNext.ToString("0") + "s";
        }

        public static string DescribeIntent(RealtimeTeamIntent intent)
        {
            switch (intent)
            {
                case RealtimeTeamIntent.Drop:
                    return "Drop";
                case RealtimeTeamIntent.Loot:
                    return "Loot";
                case RealtimeTeamIntent.Rotate:
                    return "Rotate";
                case RealtimeTeamIntent.HoldChoke:
                    return "Hold choke";
                case RealtimeTeamIntent.Fight:
                    return "Fight";
                case RealtimeTeamIntent.ChaseAirdrop:
                    return "Chase airdrop";
                case RealtimeTeamIntent.Heal:
                    return "Heal";
                case RealtimeTeamIntent.Retreat:
                    return "Retreat";
                case RealtimeTeamIntent.Eliminated:
                    return "Eliminated";
                default:
                    return intent.ToString();
            }
        }

        private static string GetMemberRoleLabel(RealtimeMemberState member)
        {
            switch (member.role)
            {
                case PlayerRole.Assault:
                    return "AS";
                case PlayerRole.Sniper:
                    return "SN";
                case PlayerRole.Commander:
                    return "CM";
                case PlayerRole.Support:
                    return "SP";
                default:
                    return "MB";
            }
        }
    }
}
