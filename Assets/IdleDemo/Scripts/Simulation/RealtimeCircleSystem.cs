using IdleDemo.Data;

namespace IdleDemo.Simulation
{
    internal static class RealtimeCircleSystem
    {
        public static RealtimeCircleState BuildState(float time, float matchDuration)
        {
            if (time < 185f)
            {
                return State(1, 0.50f, 0.48f, 0.78f, 0.56f, 0.48f, 0.52f, RealtimeCirclePhase.Waiting, 185f - time, 0);
            }

            if (time < 395f)
            {
                var t = (time - 185f) / 210f;
                return State(1, Lerp(0.50f, 0.56f, t), 0.48f, Lerp(0.78f, 0.52f, t), 0.62f, 0.52f, 0.38f, RealtimeCirclePhase.Shrinking, 395f - time, 1);
            }

            if (time < 485f)
            {
                return State(2, 0.56f, 0.48f, 0.52f, 0.62f, 0.52f, 0.38f, RealtimeCirclePhase.Waiting, 485f - time, 1);
            }

            if (time < 585f)
            {
                var t = (time - 485f) / 100f;
                return State(2, Lerp(0.56f, 0.62f, t), Lerp(0.48f, 0.52f, t), Lerp(0.52f, 0.38f, t), 0.59f, 0.58f, 0.26f, RealtimeCirclePhase.Shrinking, 585f - time, 2);
            }

            if (time < 660f)
            {
                return State(3, 0.62f, 0.52f, 0.38f, 0.59f, 0.58f, 0.26f, RealtimeCirclePhase.Waiting, 660f - time, 2);
            }

            if (time < 735f)
            {
                var t = (time - 660f) / 75f;
                return State(3, Lerp(0.62f, 0.59f, t), Lerp(0.52f, 0.58f, t), Lerp(0.38f, 0.26f, t), 0.54f, 0.56f, 0.18f, RealtimeCirclePhase.Shrinking, 735f - time, 3);
            }

            if (time < 825f)
            {
                return State(4, 0.59f, 0.58f, 0.26f, 0.54f, 0.56f, 0.18f, RealtimeCirclePhase.Waiting, 825f - time, 3);
            }

            if (time < 885f)
            {
                var t = (time - 825f) / 60f;
                return State(4, Lerp(0.59f, 0.54f, t), Lerp(0.58f, 0.56f, t), Lerp(0.26f, 0.18f, t), 0.57f, 0.60f, 0.11f, RealtimeCirclePhase.Shrinking, 885f - time, 4);
            }

            if (time < 935f)
            {
                return State(5, 0.54f, 0.56f, 0.18f, 0.57f, 0.60f, 0.11f, RealtimeCirclePhase.Waiting, 935f - time, 4);
            }

            if (time < 985f)
            {
                var t = (time - 935f) / 50f;
                return State(5, Lerp(0.54f, 0.57f, t), Lerp(0.56f, 0.60f, t), Lerp(0.18f, 0.11f, t), 0.56f, 0.59f, 0.055f, RealtimeCirclePhase.Shrinking, 985f - time, 5);
            }

            var finalT = System.Math.Min(1f, (time - 985f) / 45f);
            var centerX = Lerp(0.57f, 0.56f, finalT);
            var centerY = Lerp(0.60f, 0.59f, finalT);
            return State(6, centerX, centerY, Lerp(0.11f, 0.055f, finalT), centerX, centerY, 0.055f, RealtimeCirclePhase.Shrinking, System.Math.Max(0f, matchDuration - time), 6);
        }

        private static RealtimeCircleState State(int index, float centerX, float centerY, float radius, float nextCenterX, float nextCenterY, float nextRadius, RealtimeCirclePhase phase, float timeToNext, int damageLevel)
        {
            return new RealtimeCircleState
            {
                circleIndex = index,
                centerX = centerX,
                centerY = centerY,
                radius = radius,
                nextCenterX = nextCenterX,
                nextCenterY = nextCenterY,
                nextRadius = nextRadius,
                phase = phase,
                timeToNext = timeToNext,
                damageLevel = damageLevel
            };
        }

        private static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }
    }
}
