using UnityEngine;

namespace IdleDemo.UI
{
    public sealed partial class RuntimeGameController
    {
        private void BuildUguiContent()
        {
            EnsureRuntimeUiRouting();
            uguiPageRouter.Build(currentPage);
        }

        private void EnsureRuntimeUiRouting()
        {
            if (uguiPageRouter != null)
            {
                return;
            }

            uguiPageRouter = new RuntimeUiPageRouter();
            uguiPageRouter.Register(Page.Home, AddUguiHomeDashboard);
            uguiPageRouter.Register(Page.Players, BuildPlayersPageContent);
            uguiPageRouter.Register(Page.Teams, BuildTeamsPageContent);
            uguiPageRouter.Register(Page.Training, BuildTrainingPageContent);
            uguiPageRouter.Register(Page.Match, AddUguiMatchConfig);
            uguiPageRouter.Register(Page.Recruit, AddUguiRecruitPanel);
            uguiPageRouter.Register(Page.Showcase, AddUguiShowcasePanel);
            uguiPageRouter.Register(Page.Questions, AddUguiQuestionsPanel);
        }

        private void BuildPlayersPageContent()
        {
            var page = AddUguiPageLayout(Page.Players, ArtBackgroundKey.ClubLobby, "ROSTER", "选手培养", "先判断谁值得练，再给核心选手安排少量训练动作。", "完整属性收进详情，不默认铺表。");
            ConfigureUguiPageSections(page, "当前培养对象", "定位 / 推荐训练 / 执行", "选手卡库", "默认只看核心成长");
            AddUguiSelectedPlayerPanel(page.primaryRoot);
            AddUguiIconTile(page.primaryRoot, ArtIconKey.TacticReview, "培养原则", "定位清晰、状态稳定、能补战报短板。", RuntimeUiTheme.TonePanel(2));
            AddUguiPlayerCards(page.secondaryRoot);
        }

        private void BuildTrainingPageContent()
        {
            var page = AddUguiPageLayout(Page.Training, ArtBackgroundKey.TrainingFacility, "TRAINING BASE", "训练设施", "每个设施对应一个成长方向，优先补战报点名的短板。", "推荐：先练最新战报暴露的问题。");
            ConfigureUguiPageSections(page, "训练对象", "先确认人，再选设施", "设施矩阵", "按战报短板选择成长方向", "可切换选手", "点击卡片后左侧训练对象更新");
            AddUguiSelectedPlayerPanel(page.primaryRoot);
            AddUguiTrainingFacilityCards(page.secondaryRoot);
            AddUguiPlayerCards(page.tertiaryRoot);
        }

        private void BuildTeamsPageContent()
        {
            var page = AddUguiPageLayout(Page.Teams, ArtBackgroundKey.ClubLobby, "SQUAD", "队伍编成", "固定 4 人小队，分配训练或商业赛挂机，准备下一场大赛。", "满编队伍才能稳定参赛。");
            ConfigureUguiPageSections(page, "队伍槽位", "评级决定可管理队伍数", "编成工作台", "首发四人 / 候选池 / 最近动态");
            AddUguiTeamCards(page.primaryRoot);
            AddUguiTeamEditor(page.secondaryRoot);
        }

        private void AddUguiHeader(bool showTraining)
        {
            AddUguiText(BuildHeader(), 18, RuntimeUiTheme.TextPrimary, FontStyle.Bold);
            AddUguiText(showTraining
                ? "训练设施：选择选手、定位和训练方向后执行专项训练。"
                : "选手管理：卡片分区展示属性，可选择后分配定位和训练方向。", 17, RuntimeUiTheme.TextSecondary);
        }

        private void AddUguiShowcasePanel()
        {
            var page = AddUguiPageLayout(Page.Showcase, ArtBackgroundKey.ReportVictory, "SHARE", "展示中心", "把冠军、阵容、MVP 和赛季结果做成可晒的战绩卡。", "开发验收入口：保留完整分享入口，方便快速验收不同卡面。");
            ConfigureUguiPageSections(page, "分享摘要", "荣誉墙 / 阵容 / 最近卡面", "分享操作", "开发验收入口");
            var row = AddUguiActionRow(page.primaryRoot, "ShowcaseSummary", 84f, 8f).rectTransform;
            AddUguiIconTile(row, ArtIconKey.Airdrop, "荣誉墙", "奖杯 " + club.trophies + " / 历史最佳 #" + club.bestRank, RuntimeUiTheme.TonePanel(4));
            AddUguiIconTile(row, ArtIconKey.Teamwork, "当前阵容", players.Count + " 名选手 / 主队 " + (GetSelectedTeam() == null ? "待编成" : GetSelectedTeam().teamName), RuntimeUiTheme.TonePanel(1));
            AddUguiIconTile(row, ArtIconKey.ReplayReview, "最近分享卡", currentShareCard == null ? "暂无，先生成一张荣誉卡。" : currentShareCard.title + " / " + DescribeShareCardType(currentShareCard.cardType), RuntimeUiTheme.TonePanel(3));

            var actionPanel = AddUguiShareActionPanelPrefab(page.secondaryRoot, "分享操作");
            AddUguiButtonRow(actionPanel.actionRoot,
                new ButtonSpec("俱乐部名片", ShareClubProfile),
                new ButtonSpec("当前阵容", ShareClubLineup),
                new ButtonSpec("最强选手", ShareStrongestPlayer));
            AddUguiButtonRow(actionPanel.actionRoot,
                new ButtonSpec("荣誉墙", ShareTrophyWall),
                new ButtonSpec("赛季总结", ShareSeasonSummary),
                new ButtonSpec("分享战报", ShareReport));
        }

        private void AddUguiQuestionsPanel()
        {
            AddUguiArtHero(ArtBackgroundKey.ClubLobby, "NEXT STEPS", "待确认事项", "本地 Demo 已可运行，软测或正式版本需要补齐产品、配置和终端验收边界。", "详细列表见 Docs/project_docs/28_open_questions.md。");
            var row = AddUguiActionRow(uguiContentRoot, "QuestionSummary", 84f, 8f).rectTransform;
            AddUguiIconTile(row, ArtIconKey.TacticReview, "版本目标", "确认是否升级为内部软测或上线版本。", RuntimeUiTheme.TonePanel(0));
            AddUguiIconTile(row, ArtIconKey.MapTraining, "配置方案", "确认正式配置使用 CSV、JSON、ScriptableObject 或混合。", RuntimeUiTheme.TonePanel(1));
            AddUguiIconTile(row, ArtIconKey.MentalFocus, "上线边界", "确认服务端、真实好友、奖励概率、移动端适配和本地化。", RuntimeUiTheme.TonePanel(4));

            var actionPanel = AddUguiVisualPanel(uguiContentRoot, VisualPanelStrong, 58f);
            AddUguiButtonRow(actionPanel, new ButtonSpec("返回俱乐部", delegate { currentPage = Page.Home; MarkUguiDirty(); }));
        }
    }
}
