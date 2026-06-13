using IdleDemo.Data;
using IdleDemo.Gameplay;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void TrainAssault()
        {
            var player = players.Find(p => PlayerAttributeUtility.GetActiveRole(p) == PlayerRole.Assault) ?? players[0];
            selectedPlayerIndex = players.IndexOf(player);
            AddTrainingMessages(trainingActionService.TrainAssault(club, player));
            ProcessRankedTick();
            currentPage = Page.Training;
        }

        private void TrainSniper()
        {
            var player = players.Find(p => PlayerAttributeUtility.GetActiveRole(p) == PlayerRole.Sniper) ?? players[0];
            selectedPlayerIndex = players.IndexOf(player);
            AddTrainingMessages(trainingActionService.TrainSniper(club, player));
            ProcessRankedTick();
            currentPage = Page.Training;
        }

        private void TrainSelectedPlayer()
        {
            var player = GetSelectedPlayer();
            if (player == null)
            {
                AddLog("当前没有可训练选手。");
                return;
            }
            var label = player.displayName + " " + DescribeFocus(player.trainingFocus);
            AddTrainingMessages(trainingActionService.TrainFocusedPlayer(club, player, selectedTactic, label));
            ProcessRankedTick();
            currentPage = Page.Training;
        }

        private void TrainTeam()
        {
            AddTrainingMessages(trainingActionService.TrainTeam(club, players));
            ProcessRankedTick();
            currentPage = Page.Training;
        }

        private void RecoverTeam()
        {
            AddTrainingMessages(trainingActionService.RecoverTeam(club, players));
            ProcessRankedTick();
            currentPage = Page.Training;
        }

        private void AddTrainingMessages(TrainingActionResult result)
        {
            if (result == null)
            {
                return;
            }
            foreach (var message in result.messages)
            {
                AddLog(message);
            }
        }
    }
}
