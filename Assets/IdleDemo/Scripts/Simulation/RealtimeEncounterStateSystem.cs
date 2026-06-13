using System;
using System.Collections.Generic;
using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal sealed class RealtimeEncounterState
    {
        public float firstContactTime;
        public float lastContactTime;
        public float lastPressureLogTime = -20f;
        public RealtimeCombatState phase = RealtimeCombatState.Contact;
        public bool loggedContact;
    }

    internal static class RealtimeEncounterStateSystem
    {
        public static RealtimeEncounterState GetState(Dictionary<int, RealtimeEncounterState> encounters, int aTeamId, int bTeamId, float time)
        {
            var key = GetEncounterKey(aTeamId, bTeamId);
            RealtimeEncounterState state;
            if (encounters.TryGetValue(key, out state))
            {
                return state;
            }

            state = new RealtimeEncounterState
            {
                firstContactTime = time,
                lastContactTime = time
            };
            encounters[key] = state;
            return state;
        }

        public static void Touch(RealtimeEncounterState state, float time)
        {
            if (state != null)
            {
                state.lastContactTime = time;
            }
        }

        public static double CommitModifier(RealtimeEncounterState state, float time)
        {
            if (state == null)
            {
                return 1.0d;
            }

            var age = time - state.firstContactTime;
            if (age < 1.5f) return 0.35d;
            if (age < 4.0f) return 0.62d;
            if (state.phase == RealtimeCombatState.Disengage) return 0.45d;
            return 1.0d;
        }

        public static void MarkProbeFire(RealtimeEncounterState state)
        {
            if (state != null)
            {
                state.phase = RealtimeCombatState.ProbeFire;
            }
        }

        public static bool MarkPressure(RealtimeTeamState a, RealtimeTeamState b, RealtimeMemberState aMember, RealtimeMemberState bMember, RealtimeEncounterState state, float time)
        {
            if (state == null || aMember == null || bMember == null)
            {
                return false;
            }

            state.phase = RealtimeCombatState.Suppression;
            aMember.combatState = RealtimeCombatState.Suppression;
            bMember.combatState = RealtimeCombatState.Suppression;
            aMember.knownEnemyTeamId = b.teamId;
            bMember.knownEnemyTeamId = a.teamId;
            if (state.loggedContact && time - state.lastPressureLogTime < 10f)
            {
                return false;
            }

            state.loggedContact = true;
            state.lastPressureLogTime = time;
            return true;
        }

        private static int GetEncounterKey(int aTeamId, int bTeamId)
        {
            var min = Math.Min(aTeamId, bTeamId);
            var max = Math.Max(aTeamId, bTeamId);
            return min * 100 + max;
        }
    }
}
