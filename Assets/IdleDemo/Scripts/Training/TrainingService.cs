using IdleDemo.Data;

namespace IdleDemo.Training
{
    public sealed class TrainingService
    {
        public TrainingResult Calculate(TrainingSession session)
        {
            if (session == null || session.player == null)
            {
                return new TrainingResult
                {
                    playerId = string.Empty,
                    trainingType = TrainingType.BrMastery,
                    gainedValue = 0f,
                    summary = "训练数据缺失。"
                };
            }

            var facilityMultiplier = 1f + (session.facilityLevel - 1) * 0.1f;
            var learningMultiplier = PlayerAttributeUtility.GetLearningMultiplier(session.player.learningAbility);
            var staminaMultiplier = PlayerAttributeUtility.GetTrainingStaminaModifier(session.player.state.currentStamina);
            var mindsetMultiplier = session.player.state.mindset >= 50 ? 1f : 0.95f;
            var gain = session.baseGainPerHour * session.hours * facilityMultiplier * learningMultiplier * staminaMultiplier * mindsetMultiplier;

            return new TrainingResult
            {
                playerId = session.player.playerId,
                trainingType = session.trainingType,
                gainedValue = gain,
                summary = session.player.displayName + " 完成训练，获得 " + gain.ToString("0.0") + " 点成长。"
            };
        }
    }
}

