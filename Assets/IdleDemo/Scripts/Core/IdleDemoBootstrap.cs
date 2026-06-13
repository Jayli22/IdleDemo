using IdleDemo.Data;
using IdleDemo.MatchReport;
using IdleDemo.Simulation;
using IdleDemo.Training;
using UnityEngine;

namespace IdleDemo.Core
{
    public sealed class IdleDemoBootstrap : MonoBehaviour
    {
        private void Start()
        {
            var setup = DemoScenarioFactory.CreateRookieCupScenario();
            var simulation = new MatchSimulationService();
            var result = simulation.Simulate(setup);

            var reportService = new MatchReportService();
            var report = reportService.BuildReport(result);
            Debug.Log(report.headline);
            Debug.Log(report.summary);

            if (setup.team.players.Count > 0)
            {
                var training = new TrainingService();
                var trainingResult = training.Calculate(new TrainingSession
                {
                    player = setup.team.players[0],
                    trainingType = TrainingType.WeaponMastery,
                    baseGainPerHour = 1f,
                    facilityLevel = 1,
                    hours = 2f
                });
                Debug.Log(trainingResult.summary);
            }
        }
    }
}

