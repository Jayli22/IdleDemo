using System.Collections.Generic;
using IdleDemo.Club;
using IdleDemo.Data;
using IdleDemo.Gameplay;
using IdleDemo.MatchReport;
using IdleDemo.Ranked;
using IdleDemo.Recruitment;
using IdleDemo.Save;
using IdleDemo.Share;
using IdleDemo.Simulation;
using IdleDemo.Tests;
using IdleDemo.Training;
using UnityEngine;
using UnityEngine.UI;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController : MonoBehaviour
    {
        private const int SingleTrainingCost = TrainingActionService.SingleTrainingCost;
        private const int TeamTrainingCost = TrainingActionService.TeamTrainingCost;
        private const int RecoveryCost = TrainingActionService.RecoveryCost;
        private const int TeamSize = TeamRosterService.RequiredTeamSize;
        private const float IdleTickIntervalSeconds = 10f;
        private const float MajorTournamentIntervalSeconds = 90f;
        private const float MatchPlaybackFrameSeconds = 1.15f;
        private const float RealtimeBattlePlaybackSpeed = 4f;
        private const float RealtimeBattleUiRefreshInterval = 0.12f;
        private const float RealtimeEliminatedFadeSeconds = 4.5f;
        private const bool ShowDeveloperUiByDefault = true;

        internal enum Page
        {
            Home,
            Players,
            Teams,
            Training,
            Match,
            Recruit,
            Showcase,
            Questions
        }

        private enum ReportTab
        {
            Overview,
            Battlefield,
            Realtime,
            Timeline,
            Actions,
            Review
        }

        private enum ShareModalSource
        {
            MatchReport,
            ClubProfile,
            ClubLineup,
            TrophyHonor,
            StrongestPlayer,
            TrophyWall,
            SeasonSummary,
            RecruitLuck,
            RankPromotion,
            TierBreakthrough
        }

        private readonly struct ButtonSpec
        {
            public readonly string label;
            public readonly System.Action action;

            public ButtonSpec(string label, System.Action action)
            {
                this.label = label;
                this.action = action;
            }
        }

        private sealed class ToastItem
        {
            public RectTransform rect;
            public CanvasGroup group;
            public float age;
            public float duration;
        }

        private sealed class PendingMajorTournamentMatch
        {
            public string teamName;
            public List<PlayerData> lineup;
            public List<PlayerData> simulationLineup;
            public int season;
            public int matchesPlayed;
            public bool firstBooyahEligible;
            public TacticType tactic;
            public LootPreferenceType lootPreference;
            public MidMatchDecisionType midMatchDecision;
            public OpponentStyleType opponentStyle;
            public float startedAt;
            public bool isFirstMatch;
            public List<WeaknessTag> previousWeaknessTags;
        }

        private readonly ClubState club = new ClubState();
        private readonly MajorTournamentPlayService majorTournamentPlayService = new MajorTournamentPlayService();
        private readonly TrainingActionService trainingActionService = new TrainingActionService();
        private readonly IdleTeamActionService idleTeamActionService = new IdleTeamActionService();
        private readonly RecruitmentService recruitmentService = new RecruitmentService();
        private readonly DemoSaveService saveService = new DemoSaveService();
        private readonly ShareCardService shareCardService = new ShareCardService();
        private readonly ClubProgressionService clubProgressionService = new ClubProgressionService();
        private readonly ClubHomeObjectivePresenter homeObjectivePresenter = new ClubHomeObjectivePresenter();
        private readonly IdleBaseActivityPresenter idleBasePresenter = new IdleBaseActivityPresenter();
        private readonly ArtAssetCatalog artAssets = new ArtAssetCatalog();
        private readonly SeasonContentService seasonContentService = new SeasonContentService();
        private readonly TeamRosterService teamRosterService = new TeamRosterService();
        private readonly RankedProgressionService rankedProgressionService = new RankedProgressionService();
        private readonly RankedSimulationService rankedSimulationService = new RankedSimulationService();
        private readonly List<string> activityLog = new List<string>();
        private readonly List<ManagedTeam> teams = new List<ManagedTeam>();
        private RankedState rankedState;

        private List<PlayerData> players;
        private Page currentPage = Page.Home;
        private int selectedPlayerIndex;
        private int selectedTeamIndex;
        private TacticType selectedTactic = TacticType.Stable;
        private LootPreferenceType selectedLoot = LootPreferenceType.Balanced;
        private OpponentStyleType selectedOpponentStyle = OpponentStyleType.VeteranBalanced;
        private MidMatchDecisionType selectedMidMatchDecision = MidMatchDecisionType.HoldEdge;
        private List<RecruitmentOffer> currentRecruitOffers = new List<RecruitmentOffer>();
        private MatchSimulationResult lastResult;
        private MatchReportData lastReport;
        private TeamSetup lastShareTeam;
        private RealtimeBattleResult lastRealtimeBattle;
        private bool matchPlaybackActive;
        private float matchPlaybackTimer;
        private int matchPlaybackFrameIndex;
        private bool realtimeBattleActive;
        private float realtimeBattlePlaybackTime;
        private int realtimeBattleSnapshotIndex;
        private float realtimeBattleSpeed = RealtimeBattlePlaybackSpeed;
        private float realtimeBattleNextUiRefreshTime;
        private PlayerData lastRecruitedPlayer;
        private int lastRecruitSignCost;
        private ShareTriggerData currentShareTrigger;
        private ShareCardData currentShareCard;
        private ShareAspectRatio selectedShareAspect = ShareAspectRatio.Vertical9x16;
        private ShareThemeType selectedShareTheme = ShareThemeType.Default;
        private ShareModalSource currentShareSource = ShareModalSource.MatchReport;
        private string lastRankedPreviousTier;
        private bool shareModalOpen;
        private bool reportModeOpen;
        private ReportTab selectedReportTab = ReportTab.Overview;
        private int objectiveCommercialTicks;
        private bool objectiveTeamClaimed;
        private bool objectiveRecruitClaimed;
        private bool objectiveCommercialClaimed;
        private bool objectiveTournamentClaimed;
        private float idleTickTimer;
        private float majorTournamentTimer;
        private bool majorTournamentAvailable = true;
        private int majorTournamentSeason = 1;
        private Vector2 scrollPosition;
        private GUIStyle titleStyle;
        private GUIStyle bodyStyle;
        private GUIStyle cardTitleStyle;
        private GUIStyle cardMetaStyle;
        private GUIStyle statStyle;
        private GUIStyle timeStyle;
        private GUIStyle buttonStyle;
        private GUIStyle panelStyle;
        private Canvas uguiCanvas;
        private RectTransform uguiContentRoot;
        private RectTransform uguiActionRoot;
        private RectTransform uguiModalRoot;
        private Text uguiTopClubText;
        private Text uguiTopResourceText;
        private Text uguiTimeTitle;
        private Text uguiIdleText;
        private Text uguiTournamentText;
        private Button uguiDebugButton;
        private Button uguiHomeButton;
        private Button uguiRecruitButton;
        private Button uguiPlayersButton;
        private Button uguiTeamsButton;
        private Button uguiTrainingButton;
        private Button uguiMatchButton;
        private Button uguiShowcaseButton;
        private Button uguiQuestionsButton;
        private Image uguiIdleFill;
        private Image uguiTournamentFill;
        private RectTransform uguiDebugMenu;
        private RectTransform uguiToastRoot;
        private RectTransform realtimeBattleDynamicRoot;
        private Font uguiFont;
        private RuntimeUiPageRouter uguiPageRouter;
        private bool uguiDirty = true;
        private bool uguiRebuildDeferredForPointer;
        private bool debugMenuOpen;
        private bool majorTournamentGenerationActive;
        private System.Threading.Tasks.Task<MajorTournamentPlayResult> pendingMajorTournamentTask;
        private PendingMajorTournamentMatch pendingMajorTournamentMatch;
        private readonly List<ToastItem> toastItems = new List<ToastItem>();

        private void Awake()
        {
            if (RuntimeSmokeTestRunner.IsRequested())
            {
                RuntimeSmokeTestRunner.RunAndQuit();
                enabled = false;
                return;
            }

            players = DemoScenarioFactory.CreateInitialPlayers();
            rankedState = rankedProgressionService.CreateDefault();
            TryLoad();
            EnsureTeams();
            BuildUgui();
        }

        private void Update()
        {
            if (players == null || players.Count == 0)
            {
                return;
            }

            RefreshClubLevel();
            UpdateUguiToasts();
            UpdateStationFloats();
            UpdateMajorTournamentGeneration();
            AdvanceMatchPlayback();
            AdvanceRealtimeBattlePlayback();
            idleTickTimer += Time.unscaledDeltaTime;
            while (idleTickTimer >= IdleTickIntervalSeconds)
            {
                idleTickTimer -= IdleTickIntervalSeconds;
                ProcessIdleActionTick();
            }

            if (!majorTournamentAvailable)
            {
                majorTournamentTimer += Time.unscaledDeltaTime;
                if (majorTournamentTimer >= MajorTournamentIntervalSeconds)
                {
                    majorTournamentTimer = 0f;
                    majorTournamentSeason++;
                    majorTournamentAvailable = true;
                    AddLog("大型比赛已开放：赛季杯 S" + majorTournamentSeason + "，请选择一支 4 人队伍参赛。");
                }
            }

            RefreshUguiTimeFlow();
            if (uguiDirty)
            {
                if (IsPrimaryPointerHeld())
                {
                    uguiRebuildDeferredForPointer = true;
                }
                else
                {
                    RebuildUguiPage();
                    uguiRebuildDeferredForPointer = false;
                }
            }
            else if (uguiRebuildDeferredForPointer && !IsPrimaryPointerHeld())
            {
                MarkUguiDirty();
            }
        }

    }
}
