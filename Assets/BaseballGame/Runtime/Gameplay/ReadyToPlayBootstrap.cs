using System;
using PortfolioBaseball.Data;
using PortfolioBaseball.Presentation;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PortfolioBaseball.Gameplay
{
    public static class ReadyToPlayBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InstallSceneListener()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(
            Scene scene,
            LoadSceneMode mode)
        {
            if (!scene.IsValid() ||
                scene.name != "GameScene")
                return;

            if (!GameSessionResult.GameSceneEntryAuthorized)
            {
                SceneManager.LoadScene("MainMenuScene");
                return;
            }

            GameSessionResult.ConsumeGameSceneAuthorization();

            if (GameObject.Find("RuntimeBaseballGame") != null)
                return;

            Build();
        }

        private static void Build()
        {
            Material grass = MakeMaterial("Grass", new Color(.08f, .38f, .12f));
            Material grassDark = MakeMaterial("GrassDark", new Color(.055f, .28f, .09f));
            Material dirt = MakeMaterial("Dirt", new Color(.48f, .25f, .10f));
            Material wall = MakeMaterial("Wall", new Color(.03f, .16f, .09f));
            Material concrete = MakeMaterial("Concrete", new Color(.48f, .50f, .52f));
            Material white = MakeMaterial("White", new Color(.95f, .95f, .92f));
            Material blue = MakeMaterial("Blue", new Color(.04f, .22f, .68f));
            Material red = MakeMaterial("Red", new Color(.72f, .08f, .08f));
            Material skin = MakeMaterial("Skin", new Color(.82f, .63f, .46f));
            Material wood = MakeMaterial("Wood", new Color(.55f, .31f, .12f));
            Material seatBlue = MakeMaterial("SeatBlue", new Color(.10f, .34f, .68f));
            Material seatRed = MakeMaterial("SeatRed", new Color(.72f, .18f, .14f));
            Material runnerNeutral = MakeMaterial("RunnerNeutral", new Color(.92f, .72f, .10f));

            GameObject root = new GameObject("RuntimeBaseballGame");

            BuildLighting(root.transform);
            BuildProceduralSky();
            Transform homePlate = BuildStadium(
                root.transform,
                grass,
                grassDark,
                dirt,
                wall,
                concrete,
                white,
                seatBlue,
                seatRed,
                out Transform releasePoint,
                out Transform firstBase,
                out Transform secondBase,
                out Transform thirdBase);

            GameObject runnerHomeObject =
                new GameObject("RunnerHome");
            runnerHomeObject.transform.SetParent(root.transform);
            runnerHomeObject.transform.position =
                new Vector3(0f, 0f, 0f);
            Transform runnerHome = runnerHomeObject.transform;

            GameObject strikeZoneObject = new GameObject("StrikeZoneCenter");
            strikeZoneObject.transform.SetParent(root.transform);
            // Center of the actual hittable zone, not the ground-level home plate.
            strikeZoneObject.transform.position = new Vector3(0f, 1.28f, .05f);
            Transform strikeZoneCenter = strikeZoneObject.transform;

            Camera camera = BuildCamera(
                root.transform,
                out PlayerViewCameraController viewCamera);

            // Gameplay systems.
            GameObject systems = new GameObject("GameplaySystems");
            systems.transform.SetParent(root.transform);

            PitchController pitcher = systems.AddComponent<PitchController>();
            SetPrivateField(pitcher, "releasePoint", releasePoint);
            SetPrivateField(pitcher, "plateCenter", strikeZoneCenter);

            BatterDefinition playerBatterData = ScriptableObject.CreateInstance<BatterDefinition>();
            playerBatterData.Configure(76f, 72f, 68f);

            BatterDefinition opponentBatterData = ScriptableObject.CreateInstance<BatterDefinition>();
            opponentBatterData.Configure(69f, 64f, 62f);

            PitchDefinition pitchData = ScriptableObject.CreateInstance<PitchDefinition>();
            pitchData.Configure(PitchType.FourSeam, 19f, new Vector2(.035f, .012f), .92f);

            BattingController playerBatter = new GameObject("PlayerBattingController")
                .AddComponent<BattingController>();
            playerBatter.transform.SetParent(systems.transform);
            playerBatter.Configure(playerBatterData);

            BattingController opponentBatter = new GameObject("OpponentBattingController")
                .AddComponent<BattingController>();
            opponentBatter.transform.SetParent(systems.transform);
            opponentBatter.Configure(opponentBatterData);

            BattedBallFlightController ballFlight =
                new GameObject("BattedBallFlight").AddComponent<BattedBallFlightController>();
            ballFlight.transform.SetParent(systems.transform);
            SetPrivateField(ballFlight, "homePlate", homePlate);
            SetPrivateField(ballFlight, "firstBase", firstBase);
            SetPrivateField(ballFlight, "secondBase", secondBase);
            SetPrivateField(ballFlight, "thirdBase", thirdBase);

            // Characters only exist after Play starts because this entire method runs at runtime.
            GameObject characters = new GameObject("Players");
            characters.transform.SetParent(root.transform);

            CharacterBuild opponentPitcher = BuildBlockPlayer(
                characters.transform,
                "OpponentPitcher",
                new Vector3(0f, 0f, 18.15f),
                Quaternion.Euler(0f, 180f, 0f),
                red, skin, white, wood,
                withBat: false,
                articulatedPitcher: true);

            CharacterBuild playerPitcher = BuildBlockPlayer(
                characters.transform,
                "PlayerPitcher",
                new Vector3(0f, 0f, 18.15f),
                Quaternion.Euler(0f, 180f, 0f),
                blue, skin, white, wood,
                withBat: false,
                articulatedPitcher: true);

            CharacterBuild playerBatterVisual = BuildBlockPlayer(
                characters.transform,
                "PlayerBatter",
                new Vector3(1.55f, 0f, .05f),
                Quaternion.identity,
                blue, skin, white, wood,
                withBat: true,
                articulatedPitcher: false);

            playerBatterVisual.Root.transform.localScale = Vector3.one;

            CharacterBuild opponentBatterVisual = BuildBlockPlayer(
                characters.transform,
                "OpponentBatter",
                new Vector3(-1.55f, 0f, .05f),
                Quaternion.Euler(0f, 180f, 0f),
                red, skin, white, wood,
                withBat: true,
                articulatedPitcher: false);

            CharacterBuild opponentCatcher = BuildCatcher(
                characters.transform,
                new Vector3(0f, -0.58f, -2.55f),
                red,
                skin);
            opponentCatcher.Root.name =
                "Opponent_Catcher";
            opponentCatcher.Root.AddComponent<
                ViewSelectiveCharacterVisibility>();

            CharacterBuild playerCatcher = BuildCatcher(
                characters.transform,
                new Vector3(0f, -0.58f, -2.55f),
                blue,
                skin);
            playerCatcher.Root.name =
                "Player_Catcher";
            playerCatcher.Root.AddComponent<
                ViewSelectiveCharacterVisibility>();

            GameObject opponentFieldersRoot =
                new GameObject("OpponentFielders");
            opponentFieldersRoot.transform.SetParent(
                characters.transform);

            FielderAgent[] opponentFielders =
                BuildFielders(
                    opponentFieldersRoot.transform,
                    "Opponent",
                    red,
                    skin,
                    white,
                    homePlate,
                    firstBase,
                    secondBase,
                    thirdBase);

            GameObject playerFieldersRoot =
                new GameObject("PlayerFielders");
            playerFieldersRoot.transform.SetParent(
                characters.transform);

            FielderAgent[] playerFielders =
                BuildFielders(
                    playerFieldersRoot.transform,
                    "Player",
                    blue,
                    skin,
                    white,
                    homePlate,
                    firstBase,
                    secondBase,
                    thirdBase);

            FielderAgent opponentPitcherAgent =
                opponentPitcher.Root.AddComponent<FielderAgent>();
            opponentPitcherAgent.Configure(8.8f, 1.25f);
            ConfigureFielderMotion(
                opponentPitcher,
                opponentPitcherAgent,
                true);

            FielderAgent playerPitcherAgent =
                playerPitcher.Root.AddComponent<FielderAgent>();
            playerPitcherAgent.Configure(8.8f, 1.25f);
            ConfigureFielderMotion(
                playerPitcher,
                playerPitcherAgent,
                true);

            FielderAgent opponentCatcherAgent =
                opponentCatcher.Root.AddComponent<FielderAgent>();
            opponentCatcherAgent.Configure(7.8f, 1.15f);
            ConfigureFielderMotion(
                opponentCatcher,
                opponentCatcherAgent,
                true);

            FielderAgent playerCatcherAgent =
                playerCatcher.Root.AddComponent<FielderAgent>();
            playerCatcherAgent.Configure(7.8f, 1.15f);
            ConfigureFielderMotion(
                playerCatcher,
                playerCatcherAgent,
                true);

            FielderAgent[] opponentDefense =
                BuildFullNineDefense(
                    opponentFielders,
                    opponentPitcherAgent,
                    opponentCatcherAgent);

            FielderAgent[] playerDefense =
                BuildFullNineDefense(
                    playerFielders,
                    playerPitcherAgent,
                    playerCatcherAgent);

            // The batter itself becomes the runner after a fair ball.
            GameObject playerBatterBoxObject =
                new GameObject("PlayerBatterBox");
            playerBatterBoxObject.transform.SetParent(
                characters.transform);
            playerBatterBoxObject.transform.SetPositionAndRotation(
                playerBatterVisual.Root.transform.position,
                playerBatterVisual.Root.transform.rotation);

            BaseRunner playerBaseRunner =
                playerBatterVisual.Root.AddComponent<BaseRunner>();

            // Ball-in-play runs at 1.4x presentation speed, so keep the
            // underlying runner speed deliberately lower to avoid arcade-like
            // base-to-base movement.
            playerBaseRunner.ConfigureRunSpeed(3.2f);

            GameObject opponentBatterBoxObject =
                new GameObject("OpponentBatterBox");
            opponentBatterBoxObject.transform.SetParent(
                characters.transform);
            opponentBatterBoxObject.transform.SetPositionAndRotation(
                opponentBatterVisual.Root.transform.position,
                opponentBatterVisual.Root.transform.rotation);

            BaseRunner opponentBaseRunner =
                opponentBatterVisual.Root.AddComponent<BaseRunner>();
            opponentBaseRunner.ConfigureRunSpeed(3.2f);

            BattingLineupController playerLineup =
                playerBatterVisual.Root.AddComponent<BattingLineupController>();

            playerLineup.Configure(
                playerBatterVisual.Root,
                playerBatterBoxObject.transform,
                playerBatterVisual.Bat,
                new Vector3(1.55f, 0f, .05f),
                new Vector3(-1.55f, 0f, .05f),
                Quaternion.Euler(0f, -90f, 0f),
                Quaternion.Euler(0f, 90f, 0f));

            BattingLineupController opponentLineup =
                opponentBatterVisual.Root.AddComponent<BattingLineupController>();

            opponentLineup.Configure(
                opponentBatterVisual.Root,
                opponentBatterBoxObject.transform,
                opponentBatterVisual.Bat,
                new Vector3(1.55f, 0f, .05f),
                new Vector3(-1.55f, 0f, .05f),
                Quaternion.Euler(0f, -90f, 0f),
                Quaternion.Euler(0f, 90f, 0f));

            // Static occupancy runners are recolored to the batting team.
            CharacterBuild firstOccupied =
                BuildBlockPlayer(
                    characters.transform,
                    "RunnerOnFirst",
                    firstBase.position +
                        new Vector3(.70f, -.08f, .45f),
                    Quaternion.identity,
                    blue,
                    skin,
                    white,
                    wood,
                    false,
                    false);

            CharacterBuild secondOccupied =
                BuildBlockPlayer(
                    characters.transform,
                    "RunnerOnSecond",
                    secondBase.position +
                        new Vector3(.55f, -.08f, .55f),
                    Quaternion.identity,
                    blue,
                    skin,
                    white,
                    wood,
                    false,
                    false);

            CharacterBuild thirdOccupied =
                BuildBlockPlayer(
                    characters.transform,
                    "RunnerOnThird",
                    thirdBase.position +
                        new Vector3(-.70f, -.08f, .45f),
                    Quaternion.identity,
                    blue,
                    skin,
                    white,
                    wood,
                    false,
                    false);

            firstOccupied.Root.transform.localScale =
                Vector3.one * .70f;
            secondOccupied.Root.transform.localScale =
                Vector3.one * .70f;
            thirdOccupied.Root.transform.localScale =
                Vector3.one * .70f;

            BaseOccupancyVisualizer baseOccupancy =
                systems.AddComponent<BaseOccupancyVisualizer>();
            baseOccupancy.Configure(
                firstOccupied.Root,
                secondOccupied.Root,
                thirdOccupied.Root,
                runnerHome,
                firstBase,
                secondBase,
                thirdBase,
                blue,
                red);

            FieldingCoordinator fielding =
                systems.AddComponent<FieldingCoordinator>();
            fielding.Configure(
                opponentDefense,
                runnerHome,
                firstBase,
                secondBase,
                thirdBase,
                28f);

            GameObject playerRunnerSystem =
                new GameObject("PlayerRunnerCoordinator");
            playerRunnerSystem.transform.SetParent(
                systems.transform);
            RunnerCoordinator playerRunner =
                playerRunnerSystem.AddComponent<RunnerCoordinator>();
            playerRunner.Configure(
                playerBaseRunner,
                playerBatterBoxObject.transform,
                firstBase,
                secondBase,
                thirdBase,
                playerBatterVisual.Bat);

            GameObject opponentRunnerSystem =
                new GameObject("OpponentRunnerCoordinator");
            opponentRunnerSystem.transform.SetParent(
                systems.transform);
            RunnerCoordinator opponentRunner =
                opponentRunnerSystem.AddComponent<RunnerCoordinator>();
            opponentRunner.Configure(
                opponentBaseRunner,
                opponentBatterBoxObject.transform,
                firstBase,
                secondBase,
                thirdBase,
                opponentBatterVisual.Bat);

            // UI and interaction.
            Canvas canvas = BuildCanvas(root.transform);
            EnsureEventSystem(root.transform);

            // Compact broadcast HUD. Keep the panel flush against the
            // left edge and reserve only enough width for a two-digit score
            // plus the base diamond.
            RectTransform scoreboard =
                CreateTopLeftBroadcastPanel(
                    canvas.transform,
                    new Vector2(350f, 124f));

            // Current inning sits on the left, vertically centered between
            // the Blue / Red team rows.
            Text inning =
                CreatePanelText(
                    scoreboard,
                    "Inning",
                    new Vector2(12f, -44f),
                    new Vector2(70f, 34f),
                    18,
                    TextAnchor.MiddleLeft);

            Text score =
                CreatePanelText(
                    scoreboard,
                    "Score",
                    new Vector2(82f, -16f),
                    new Vector2(110f, 62f),
                    19,
                    TextAnchor.MiddleLeft);

            Text turn =
                CreatePanelText(
                    scoreboard,
                    "Turn",
                    new Vector2(12f, -84f),
                    new Vector2(170f, 28f),
                    17,
                    TextAnchor.MiddleLeft);

            Text bases =
                CreatePanelText(
                    scoreboard,
                    "Bases",
                    new Vector2(212f, -8f),
                    new Vector2(122f, 66f),
                    1,
                    TextAnchor.MiddleCenter);

            bases.text =
                string.Empty;

            BaseDiamondHUD baseDiamondHud =
                bases.gameObject.AddComponent<BaseDiamondHUD>();

            Text firstBaseHud =
                CreatePanelText(
                    bases.rectTransform,
                    "FirstBaseMarker",
                    new Vector2(76f, -34f),
                    new Vector2(34f, 34f),
                    23,
                    TextAnchor.MiddleCenter);

            Text secondBaseHud =
                CreatePanelText(
                    bases.rectTransform,
                    "SecondBaseMarker",
                    new Vector2(44f, -4f),
                    new Vector2(34f, 34f),
                    23,
                    TextAnchor.MiddleCenter);

            Text thirdBaseHud =
                CreatePanelText(
                    bases.rectTransform,
                    "ThirdBaseMarker",
                    new Vector2(12f, -34f),
                    new Vector2(34f, 34f),
                    23,
                    TextAnchor.MiddleCenter);

            baseDiamondHud.Configure(
                firstBaseHud,
                secondBaseHud,
                thirdBaseHud);

            Text count =
                CreatePanelText(
                    scoreboard,
                    "Count",
                    new Vector2(190f, -82f),
                    new Vector2(150f, 28f),
                    17,
                    TextAnchor.MiddleLeft);

            Text result = CreateHudText(
                canvas.transform, "Result",
                new Vector2(0f, -300f), 34, 780f);

            Text status = CreateHudText(
                canvas.transform, "Status",
                new Vector2(0f, -368f), 24, 900f);

            BattingFeedbackPresenter battingFeedback =
                CreateBattingFeedback(
                    canvas.transform);

            GameObject offenseOverlay = BuildOffenseOverlay(
                canvas.transform,
                playerBatter,
                camera,
                canvas.transform as RectTransform,
                strikeZoneCenter);

            GameObject defenseOverlay = BuildDefenseOverlay(
                canvas.transform,
                camera,
                canvas.transform as RectTransform,
                strikeZoneCenter,
                out DefensePitchAimPad defenseAimPad,
                out PitchTargetingSystem pitchTargeting);

            ReadyToPlayGameController game =
                systems.gameObject.AddComponent<ReadyToPlayGameController>();

            defenseAimPad.Configure(
                defenseOverlay.transform.Find("PitchAimArea") as RectTransform,
                defenseOverlay.transform.Find("PitchAimArea/Cursor") as RectTransform,
                game,
                pitchTargeting);

            PitcherMotionController opponentPitchMotion =
                opponentPitcher.Root.AddComponent<PitcherMotionController>();
            opponentPitchMotion.Configure(
                opponentPitcher.VisualRoot,
                opponentPitcher.ThrowingArm,
                opponentPitcher.GloveArm,
                opponentPitcher.LeadLeg,
                opponentPitcher.Body);

            PitcherMotionController playerPitchMotion =
                playerPitcher.Root.AddComponent<PitcherMotionController>();
            playerPitchMotion.Configure(
                playerPitcher.VisualRoot,
                playerPitcher.ThrowingArm,
                playerPitcher.GloveArm,
                playerPitcher.LeadLeg,
                playerPitcher.Body);

            BatterSwingMotion playerSwing =
                playerBatterVisual.Root.AddComponent<BatterSwingMotion>();
            playerSwing.Configure(playerBatterVisual.Bat);

            BatterSwingMotion opponentSwing =
                opponentBatterVisual.Root.AddComponent<BatterSwingMotion>();
            opponentSwing.Configure(opponentBatterVisual.Bat);

            game.Configure(
                pitcher,
                playerBatter,
                opponentBatter,
                ballFlight,
                pitchData,
                viewCamera,
                opponentPitchMotion,
                playerPitchMotion,
                playerSwing,
                opponentSwing,
                fielding,
                playerRunner,
                opponentRunner,
                playerLineup,
                opponentLineup,
                playerDefense,
                opponentDefense,
                baseOccupancy,
                playerBatterVisual.Root,
                opponentBatterVisual.Root,
                opponentPitcher.Root,
                playerPitcher.Root,
                opponentCatcher.Root,
                playerCatcher.Root,
                offenseOverlay,
                defenseOverlay,
                score,
                inning,
                count,
                bases,
                turn,
                status,
                result);

            CreatePitchBallIndicator(
                canvas.transform,
                pitcher,
                camera,
                canvas.transform as RectTransform);

            // Controls live inside the device safe-area and use anchors
            // instead of canvas-center pixel coordinates.
            RectTransform controlsSafeArea =
                CreateSafeAreaRoot(
                    canvas.transform,
                    "ControlsSafeArea");

            Button readyButton =
                CreateReadyTouchSurface(
                    controlsSafeArea);

            Button swingButton =
                CreateAnchoredButton(
                    controlsSafeArea,
                    "스윙",
                    new Vector2(1f, 0f),
                    new Vector2(-180f, 92f),
                    new Vector2(270f, 100f),
                    new Color(.02f, .40f, .58f, .96f));

            Button demoOutButton =
                CreateAnchoredButton(
                    controlsSafeArea,
                    "아웃",
                    new Vector2(0f, 0f),
                    new Vector2(180f, 92f),
                    new Vector2(220f, 100f),
                    new Color(.70f, .12f, .10f, .96f));

            readyButton.onClick.AddListener(game.Ready);
            swingButton.onClick.AddListener(
                game.ActionButtonPressed);
            demoOutButton.onClick.AddListener(
                game.DemoImmediateOut);

            GamePauseMenu pauseMenu =
                CreatePauseMenu(canvas.transform);

            game.SetReadyButton(readyButton);
            game.SetActionButton(swingButton);
            game.SetDemoOutButton(demoOutButton);
            game.SetBattingFeedback(
                battingFeedback);
            game.SetPauseMenu(pauseMenu);

            // Make the configured release/plate references discoverable by PitchController.
            releasePoint.name = "ReleasePoint";
            homePlate.name = "HomePlate";

            // Ensure the Main Camera starts at offense view immediately.
            viewCamera.SetOffenseView();

            Debug.Log(
                "[Portfolio Baseball] Ready-to-play scene initialized. " +
                "가상 팀: Blue vs Red");
        }

        private static Transform BuildStadium(
            Transform parent,
            Material grass,
            Material grassDark,
            Material dirt,
            Material wall,
            Material concrete,
            Material white,
            Material seatBlue,
            Material seatRed,
            out Transform releasePoint,
            out Transform firstBase,
            out Transform secondBase,
            out Transform thirdBase)
        {
            GameObject stadium = new GameObject("Stadium");
            stadium.transform.SetParent(parent);

            GameObject ground = Cube(
                stadium.transform, "GrassField",
                new Vector3(0f, -.10f, 52f),
                new Vector3(150f, .20f, 150f), grass);

            MarkGroundSurface(
                ground,
                BaseballGroundSurfaceKind.Grass);

            for (int i = 0; i < 7; i++)
            {
                Cube(
                    stadium.transform,
                    $"MowingStripe_{i}",
                    new Vector3(0f, .015f, 18f + i * 17f),
                    new Vector3(125f, .02f, 8.5f),
                    i % 2 == 0 ? grassDark : grass,
                    collider: false);
            }

            GameObject infield = Cylinder(
                stadium.transform, "InfieldDirt",
                new Vector3(0f, .03f, 14.2f),
                new Vector3(44f, .025f, 44f), dirt);

            MarkGroundSurface(
                infield,
                BaseballGroundSurfaceKind.Dirt);

            Cube(
                stadium.transform, "InfieldGrassDiamond",
                new Vector3(0f, .065f, 14.2f),
                new Vector3(19f, .03f, 19f),
                grass,
                Quaternion.Euler(0f, 45f, 0f),
                collider: false);

            GameObject home = new GameObject("HomePlate");
            home.transform.SetParent(stadium.transform);
            home.transform.position = new Vector3(0f, .82f, 0f);

            GameObject homeVisual =
                Cube(
                    stadium.transform, "HomePlateVisual",
                    new Vector3(0f, .08f, 0f),
                    new Vector3(.58f, .08f, .58f),
                    white,
                    Quaternion.Euler(0f, 45f, 0f));

            MarkGroundSurface(
                homeVisual,
                BaseballGroundSurfaceKind.HomePlate);

            GameObject mound =
                Cylinder(
                    stadium.transform, "PitchersMound",
                    new Vector3(0f, .10f, 18.44f),
                    new Vector3(2.5f, .11f, 2.5f), dirt);

            MarkGroundSurface(
                mound,
                BaseballGroundSurfaceKind.Mound);

            GameObject rubber =
                Cube(
                    stadium.transform, "PitchingRubber",
                    new Vector3(0f, .22f, 18.44f),
                    new Vector3(.70f, .05f, .18f), white);

            MarkGroundSurface(
                rubber,
                BaseballGroundSurfaceKind.Mound);

            GameObject release = new GameObject("ReleasePoint");
            release.transform.SetParent(stadium.transform);
            release.transform.position = new Vector3(.28f, 1.78f, 17.65f);
            releasePoint = release.transform;

            firstBase =
                CreateBase(
                    stadium.transform,
                    "FirstBase",
                    new Vector3(19.4f, .08f, 19.4f),
                    white);

            secondBase =
                CreateBase(
                    stadium.transform,
                    "SecondBase",
                    new Vector3(0f, .08f, 27.4f),
                    white);

            thirdBase =
                CreateBase(
                    stadium.transform,
                    "ThirdBase",
                    new Vector3(-19.4f, .08f, 19.4f),
                    white);

            CreateLine(stadium.transform, "FirstFoulLine",
                new Vector3(42f, .09f, 42f), 118f, 45f, white);
            CreateLine(stadium.transform, "ThirdFoulLine",
                new Vector3(-42f, .09f, 42f), 118f, -45f, white);

            const int wallSegments = 30;
            const float radius = 102f;
            for (int i = 0; i < wallSegments; i++)
            {
                float t = i / (wallSegments - 1f);
                float angle = Mathf.Lerp(-45f, 45f, t);
                float rad = angle * Mathf.Deg2Rad;

                Vector3 pos = new(
                    Mathf.Sin(rad) * radius,
                    2.4f,
                    Mathf.Cos(rad) * radius);

                GameObject outfieldWall =
                    Cube(
                        stadium.transform,
                        $"OutfieldWall_{i:00}",
                        pos,
                        new Vector3(7.8f, 4.8f, .7f),
                        wall,
                        Quaternion.Euler(0f, angle, 0f));

                outfieldWall.AddComponent<
                    BaseballOutfieldWall>();
            }

            // Physical backstop/foul-territory wall. The stands are visual
            // seating; this continuous wall closes the gap behind home so a
            // foul ball cannot leave the playable stadium and fall forever.
            Cube(
                stadium.transform,
                "BackstopWall",
                new Vector3(0f, 3.0f, -11.5f),
                new Vector3(42f, 6.0f, .8f),
                wall);

            Cube(
                stadium.transform,
                "BackstopWallLeft",
                new Vector3(-23f, 3.0f, -5.5f),
                new Vector3(18f, 6.0f, .8f),
                wall,
                Quaternion.Euler(0f, 45f, 0f));

            Cube(
                stadium.transform,
                "BackstopWallRight",
                new Vector3(23f, 3.0f, -5.5f),
                new Vector3(18f, 6.0f, .8f),
                wall,
                Quaternion.Euler(0f, -45f, 0f));

            // Stadium seating faces the field; higher rows recede away from the grass.
            CreateStandFacingField(stadium.transform, "BackstopStand",
                new Vector3(0f, 0f, -27f), new Vector3(0f, 0f, 8f),
                50f, 7, 1.65f, 3.0f, concrete, seatBlue);

            CreateStandFacingField(stadium.transform, "BackstopWingLeft",
                new Vector3(-31f, 0f, -18f), new Vector3(-8f, 0f, 8f),
                24f, 6, 1.65f, 2.8f, concrete, seatRed);

            CreateStandFacingField(stadium.transform, "BackstopWingRight",
                new Vector3(31f, 0f, -18f), new Vector3(8f, 0f, 8f),
                24f, 6, 1.65f, 2.8f, concrete, seatRed);

            CreateStandFacingField(stadium.transform, "FirstBaseStandA",
                new Vector3(31f, 0f, 3f), new Vector3(8f, 0f, 12f),
                32f, 6, 1.65f, 3f, concrete, seatBlue);

            CreateStandFacingField(stadium.transform, "FirstBaseStandB",
                new Vector3(50f, 0f, 24f), new Vector3(19f, 0f, 25f),
                38f, 6, 1.65f, 3f, concrete, seatRed);

            CreateStandFacingField(stadium.transform, "ThirdBaseStandA",
                new Vector3(-31f, 0f, 3f), new Vector3(-8f, 0f, 12f),
                32f, 6, 1.65f, 3f, concrete, seatBlue);

            CreateStandFacingField(stadium.transform, "ThirdBaseStandB",
                new Vector3(-50f, 0f, 24f), new Vector3(-19f, 0f, 25f),
                38f, 6, 1.65f, 3f, concrete, seatRed);

            CreateStandFacingField(stadium.transform, "LeftFieldStand",
                new Vector3(-73f, 0f, 62f), new Vector3(-32f, 0f, 50f),
                43f, 5, 2f, 3f, concrete, seatBlue);

            CreateStandFacingField(stadium.transform, "RightFieldStand",
                new Vector3(73f, 0f, 62f), new Vector3(32f, 0f, 50f),
                43f, 5, 2f, 3f, concrete, seatBlue);

            CreateStandFacingField(stadium.transform, "FirstLowerBowl",
                new Vector3(59f, 0f, 43f), new Vector3(26f, 0f, 39f),
                30f, 4, 1.85f, 2.7f, concrete, seatBlue);

            CreateStandFacingField(stadium.transform, "ThirdLowerBowl",
                new Vector3(-59f, 0f, 43f), new Vector3(-26f, 0f, 39f),
                30f, 4, 1.85f, 2.7f, concrete, seatBlue);

            Cube(
                stadium.transform, "CenterFieldScoreboard",
                new Vector3(0f, 11f, 112f),
                new Vector3(36f, 16f, 2f), seatBlue);

            return home.transform;
        }

        private static Camera BuildCamera(
            Transform parent,
            out PlayerViewCameraController controller)
        {
            GameObject offense = new GameObject("OffenseView");
            offense.transform.SetParent(parent);
            offense.transform.position = new Vector3(.18f, 2.24f, -3.55f);
            offense.transform.rotation = LookAtRotation(
                offense.transform.position,
                new Vector3(0f, 1.48f, 18.15f));

            GameObject defense = new GameObject("DefenseView");
            defense.transform.SetParent(parent);
            defense.transform.position = new Vector3(.95f, 2.45f, 21.0f);
            defense.transform.rotation = LookAtRotation(
                defense.transform.position,
                new Vector3(0f, 1.10f, 0f));

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(parent);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 54f;
            camera.nearClipPlane = .05f;
            camera.farClipPlane = 450f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.30f, .62f, .90f);
            // Audio is intentionally optional in this portfolio build.
            // Do not reference UnityEngine.AudioListener here because projects
            // with the built-in Audio module disabled would fail compilation.
            controller = cameraObject.AddComponent<PlayerViewCameraController>();
            controller.Configure(
                cameraObject.transform,
                offense.transform,
                defense.transform);

            return camera;
        }

        private static void BuildProceduralSky()
        {
            Shader skyShader =
                Shader.Find("Skybox/Procedural");

            if (skyShader == null)
            {
                RenderSettings.skybox = null;
                RenderSettings.ambientMode =
                    UnityEngine.Rendering.AmbientMode.Trilight;
                RenderSettings.ambientSkyColor =
                    new Color(.48f, .67f, .90f);
                RenderSettings.ambientEquatorColor =
                    new Color(.68f, .72f, .74f);
                RenderSettings.ambientGroundColor =
                    new Color(.28f, .30f, .27f);
                return;
            }

            Material sky =
                new Material(skyShader)
                {
                    name = "RuntimeBallparkSky"
                };

            sky.SetFloat("_SunSize", .035f);
            sky.SetFloat("_SunSizeConvergence", 5f);
            sky.SetFloat("_AtmosphereThickness", .85f);
            sky.SetColor("_SkyTint", new Color(.42f, .62f, .88f));
            sky.SetColor("_GroundColor", new Color(.48f, .50f, .46f));
            sky.SetFloat("_Exposure", 1.15f);

            RenderSettings.skybox = sky;
            RenderSettings.ambientMode =
                UnityEngine.Rendering.AmbientMode.Skybox;
            DynamicGI.UpdateEnvironment();
        }

        private static void BuildLighting(Transform parent)
        {
            RenderSettings.ambientLight = new Color(.55f, .61f, .68f);

            GameObject sun = new GameObject("Directional Light");
            sun.transform.SetParent(parent);
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            light.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(48f, -28f, 0f);
        }

        private static Canvas BuildCanvas(Transform parent)
        {
            GameObject canvasObject = new GameObject(
                "HUD",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            canvasObject.transform.SetParent(parent);

            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = .5f;

            canvasObject.AddComponent<KoreanUiFontBootstrap>();
            return canvas;
        }

        private static void EnsureEventSystem(Transform parent)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.transform.SetParent(parent);
            eventSystem.AddComponent<EventSystem>();

            InputSystemUIInputModule module =
                eventSystem.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        private static void CreatePitchBallIndicator(
            Transform parent,
            PitchController pitcher,
            Camera camera,
            RectTransform canvasRect)
        {
            GameObject indicatorObject = new GameObject(
                "PitchBallIndicator",
                typeof(RectTransform),
                typeof(Image),
                typeof(PitchBallIndicator));

            indicatorObject.transform.SetParent(parent, false);

            RectTransform rect = indicatorObject.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.sizeDelta = new Vector2(22f, 22f);

            Image image = indicatorObject.GetComponent<Image>();
            image.color = new Color(1f, 1f, 1f, .92f);
            image.raycastTarget = false;

            Outline outline = indicatorObject.AddComponent<Outline>();
            outline.effectColor = new Color(.05f, .05f, .05f, .90f);
            outline.effectDistance = new Vector2(2f, -2f);

            indicatorObject.GetComponent<PitchBallIndicator>()
                .Configure(pitcher, camera, canvasRect, rect);
        }

        private static GameObject BuildOffenseOverlay(
            Transform parent,
            BattingController batter,
            Camera camera,
            RectTransform canvasRect,
            Transform strikeZoneCenter)
        {
            GameObject overlay = FullscreenRect(parent, "OffenseOverlay");

            GameObject areaObject = new GameObject(
                "BattingAimArea",
                typeof(RectTransform),
                typeof(Image),
                typeof(BattingAimPad));

            areaObject.transform.SetParent(overlay.transform, false);
            RectTransform area = areaObject.GetComponent<RectTransform>();
            area.anchorMin = area.anchorMax = new Vector2(.5f, .5f);
            area.anchoredPosition = new Vector2(0f, -5f);
            area.sizeDelta = new Vector2(320f, 410f);

            Image areaImage = areaObject.GetComponent<Image>();
            areaImage.color = new Color(.82f, .04f, .03f, .12f);

            AddBorder(area, new Color(1f, 1f, 1f, .90f), 5f);

            GameObject cursorObject = new GameObject(
                "Cursor",
                typeof(RectTransform),
                typeof(Image));

            cursorObject.transform.SetParent(area, false);
            RectTransform cursor = cursorObject.GetComponent<RectTransform>();
            cursor.anchorMin = cursor.anchorMax = new Vector2(.5f, .5f);
            cursor.sizeDelta = new Vector2(98f, 125f);

            Image cursorImage = cursorObject.GetComponent<Image>();
            cursorImage.color = new Color(1f, .12f, .05f, .24f);
            cursorImage.raycastTarget = false;

            AddBorder(cursor, new Color(1f, .22f, .12f, .85f), 3f);

            areaObject.GetComponent<BattingAimPad>()
                .Configure(area, cursor, batter);

            StrikeZoneScreenProjector projector =
                areaObject.AddComponent<StrikeZoneScreenProjector>();
            projector.Configure(
                camera,
                canvasRect,
                area,
                strikeZoneCenter,
                PitchController.StrikeHalfWidth,
                PitchController.StrikeHalfHeight);

            return overlay;
        }

        private static GameObject BuildDefenseOverlay(
            Transform parent,
            Camera camera,
            RectTransform canvasRect,
            Transform strikeZoneCenter,
            out DefensePitchAimPad aimPad,
            out PitchTargetingSystem targeting)
        {
            GameObject overlay =
                FullscreenRect(parent, "DefenseOverlay");

            // Larger invisible interaction region allows deliberate chase pitches.
            GameObject areaObject = new GameObject(
                "PitchAimArea",
                typeof(RectTransform),
                typeof(Image),
                typeof(DefensePitchAimPad));

            areaObject.transform.SetParent(
                overlay.transform,
                false);

            RectTransform area =
                areaObject.GetComponent<RectTransform>();

            area.anchorMin =
                area.anchorMax =
                    new Vector2(.5f, .5f);

            area.anchoredPosition =
                new Vector2(0f, -5f);

            Image areaImage =
                areaObject.GetComponent<Image>();

            areaImage.color =
                new Color(0f, 0f, 0f, 0f);

            // Small cursor = exact intended pitch destination.
            GameObject cursorObject = new GameObject(
                "Cursor",
                typeof(RectTransform),
                typeof(Image));

            cursorObject.transform.SetParent(
                area,
                false);

            RectTransform cursor =
                cursorObject.GetComponent<RectTransform>();

            cursor.anchorMin =
                cursor.anchorMax =
                    new Vector2(.5f, .5f);

            cursor.sizeDelta =
                new Vector2(30f, 30f);

            Image cursorImage =
                cursorObject.GetComponent<Image>();

            cursorImage.color =
                new Color(.02f, .75f, 1f, .16f);

            cursorImage.raycastTarget = false;

            AddBorder(
                cursor,
                new Color(.10f, .88f, 1f, .98f),
                2f);

            aimPad =
                areaObject.GetComponent<DefensePitchAimPad>();

            // Project the full selectable region. It is intentionally larger
            // than the strike zone and has no visible box.
            StrikeZoneScreenProjector selectionProjector =
                areaObject.AddComponent<StrikeZoneScreenProjector>();

            selectionProjector.Configure(
                camera,
                canvasRect,
                area,
                strikeZoneCenter,
                PitchController.StrikeHalfWidth *
                    BaseballRuleGeometry.PitchSelectionWidthScale,
                PitchController.StrikeHalfHeight *
                    BaseballRuleGeometry.PitchSelectionHeightScale);

            // Separate visible WHITE strike zone guide.
            GameObject strikeGuideObject = new GameObject(
                "StrikeZoneGuide",
                typeof(RectTransform),
                typeof(Image));

            strikeGuideObject.transform.SetParent(
                overlay.transform,
                false);

            RectTransform strikeGuide =
                strikeGuideObject.GetComponent<RectTransform>();

            strikeGuide.anchorMin =
                strikeGuide.anchorMax =
                    new Vector2(.5f, .5f);

            Image strikeImage =
                strikeGuideObject.GetComponent<Image>();

            strikeImage.color =
                new Color(1f, 1f, 1f, .02f);

            strikeImage.raycastTarget = false;

            AddBorder(
                strikeGuide,
                new Color(1f, 1f, 1f, .94f),
                4f);

            StrikeZoneScreenProjector strikeProjector =
                strikeGuideObject.AddComponent<StrikeZoneScreenProjector>();

            strikeProjector.Configure(
                camera,
                canvasRect,
                strikeGuide,
                strikeZoneCenter,
                PitchController.StrikeHalfWidth,
                PitchController.StrikeHalfHeight);

            GameObject targetingObject =
                new GameObject("PitchTargetingSystem");

            targetingObject.transform.SetParent(
                overlay.transform,
                false);

            targeting =
                targetingObject.AddComponent<PitchTargetingSystem>();

            targeting.Configure(
                camera,
                strikeZoneCenter,
                PitchController.StrikeHalfWidth *
                    BaseballRuleGeometry.PitchSelectionWidthScale,
                PitchController.StrikeHalfHeight *
                    BaseballRuleGeometry.PitchSelectionHeightScale);

            return overlay;
        }

        private static CharacterBuild BuildBlockPlayer(
            Transform parent,
            string name,
            Vector3 position,
            Quaternion rotation,
            Material uniform,
            Material skin,
            Material pants,
            Material wood,
            bool withBat,
            bool articulatedPitcher)
        {
            GameObject root = new GameObject(name);
            root.transform.SetParent(parent);
            root.transform.SetPositionAndRotation(position, rotation);

            GameObject visualRootObject = new GameObject("VisualRoot");
            visualRootObject.transform.SetParent(root.transform, false);

            Transform body = Cube(
                visualRootObject.transform, "Body",
                new Vector3(0f, 1.35f, 0f),
                new Vector3(.72f, .95f, .42f), uniform).transform;

            Cube(
                visualRootObject.transform, "Head",
                new Vector3(0f, 2.22f, 0f),
                new Vector3(.62f, .62f, .62f), skin);

            Transform gloveArm = Cube(
                visualRootObject.transform, "LeftArm",
                new Vector3(-.50f, 1.40f, 0f),
                new Vector3(.22f, .80f, .22f), uniform).transform;

            Transform throwingArm = Cube(
                visualRootObject.transform, "RightArm",
                new Vector3(.50f, 1.40f, 0f),
                new Vector3(.22f, .80f, .22f), uniform).transform;

            Transform leadLeg = Cube(
                visualRootObject.transform, "LeftLeg",
                new Vector3(-.20f, .45f, 0f),
                new Vector3(.26f, .85f, .26f), pants).transform;

            Cube(
                visualRootObject.transform, "RightLeg",
                new Vector3(.20f, .45f, 0f),
                new Vector3(.26f, .85f, .26f), pants);

            Cube(
                visualRootObject.transform, "Cap",
                new Vector3(0f, 2.57f, 0f),
                new Vector3(.68f, .14f, .68f), uniform);

            Transform bat = null;
            if (withBat)
            {
                GameObject batPivot = new GameObject("Bat");
                batPivot.transform.SetParent(
                    visualRootObject.transform,
                    false);
                batPivot.transform.localPosition =
                    new Vector3(-.72f, 1.65f, .08f);
                batPivot.transform.localRotation =
                    Quaternion.Euler(0f, 0f, 28f);
                bat = batPivot.transform;

                GameObject handle =
                    GameObject.CreatePrimitive(
                        PrimitiveType.Cylinder);
                handle.name = "Handle";
                handle.transform.SetParent(bat, false);
                handle.transform.localPosition =
                    new Vector3(0f, .20f, 0f);
                handle.transform.localScale =
                    new Vector3(.045f, .32f, .045f);
                handle.GetComponent<Renderer>().sharedMaterial = wood;
                UnityEngine.Object.Destroy(handle.GetComponent<Collider>());

                GameObject barrel =
                    GameObject.CreatePrimitive(
                        PrimitiveType.Cylinder);
                barrel.name = "Barrel";
                barrel.transform.SetParent(bat, false);
                barrel.transform.localPosition =
                    new Vector3(0f, .78f, 0f);
                barrel.transform.localScale =
                    new Vector3(.095f, .36f, .095f);
                barrel.GetComponent<Renderer>().sharedMaterial = wood;
                UnityEngine.Object.Destroy(barrel.GetComponent<Collider>());

                GameObject knob =
                    GameObject.CreatePrimitive(
                        PrimitiveType.Sphere);
                knob.name = "Knob";
                knob.transform.SetParent(bat, false);
                knob.transform.localPosition =
                    new Vector3(0f, -.14f, 0f);
                knob.transform.localScale =
                    Vector3.one * .12f;
                knob.GetComponent<Renderer>().sharedMaterial = wood;
                UnityEngine.Object.Destroy(knob.GetComponent<Collider>());
            }

            return new CharacterBuild(
                root,
                visualRootObject.transform,
                body,
                throwingArm,
                gloveArm,
                leadLeg,
                bat);
        }

        private static CharacterBuild BuildCatcher(
            Transform parent,
            Vector3 position,
            Material uniform,
            Material skin)
        {
            CharacterBuild catcher = BuildBlockPlayer(
                parent,
                "Catcher",
                position,
                Quaternion.identity,
                uniform,
                skin,
                uniform,
                uniform,
                withBat: false,
                articulatedPitcher: false);

            catcher.Root.transform.localScale =
                new Vector3(.96f, .56f, .96f);
            return catcher;
        }

        private static void ConfigureFielderMotion(
            CharacterBuild character,
            FielderAgent agent,
            bool addGlove)
        {
            if (agent == null)
                return;

            // Character cubes are presentation meshes, not physics obstacles.
            // Keeping their primitive colliders caused comebackers to ricochet
            // off the pitcher's body and later be misread as foul balls.
            Collider[] visualColliders =
                character.Root.GetComponentsInChildren<Collider>(
                    true);

            for (int i = 0;
                 i < visualColliders.Length;
                 i++)
            {
                if (visualColliders[i] != null)
                {
                    UnityEngine.Object.Destroy(
                        visualColliders[i]);
                }
            }

            FielderMotionController motion =
                character.Root.AddComponent<FielderMotionController>();

            motion.Configure(
                character.VisualRoot,
                character.Body,
                character.ThrowingArm,
                character.GloveArm);

            agent.SetMotionController(
                motion);

            if (addGlove &&
                character.GloveArm != null)
            {
                AddFieldingGlove(
                    character.GloveArm);
            }
        }

        private static void AddFieldingGlove(
            Transform gloveArm)
        {
            Material gloveMaterial =
                MakeMaterial(
                    "FieldingGlove",
                    new Color(.34f, .16f, .055f));

            GameObject glove =
                GameObject.CreatePrimitive(
                    PrimitiveType.Sphere);

            glove.name = "FieldingGlove";
            glove.transform.SetParent(
                gloveArm,
                false);

            glove.transform.localPosition =
                new Vector3(
                    0f,
                    -.47f,
                    .08f);

            glove.transform.localScale =
                new Vector3(
                    .36f,
                    .25f,
                    .16f);

            Renderer renderer =
                glove.GetComponent<Renderer>();

            if (renderer != null)
                renderer.sharedMaterial =
                    gloveMaterial;

            Collider collider =
                glove.GetComponent<Collider>();

            if (collider != null)
            {
                UnityEngine.Object.Destroy(
                    collider);
            }
        }

        private static FielderAgent[] BuildFullNineDefense(
            FielderAgent[] sevenFielders,
            FielderAgent pitcher,
            FielderAgent catcher)
        {
            FielderAgent[] nine =
                new FielderAgent[
                    DefensiveCoveragePlanner.DefenderCount];

            int copyCount =
                Mathf.Min(
                    7,
                    sevenFielders != null
                        ? sevenFielders.Length
                        : 0);

            for (int i = 0;
                 i < copyCount;
                 i++)
            {
                nine[i] =
                    sevenFielders[i];
            }

            nine[(int)DefensiveRole.Pitcher] =
                pitcher;

            nine[(int)DefensiveRole.Catcher] =
                catcher;

            return nine;
        }

        private static FielderAgent[] BuildFielders(
            Transform parent,
            string prefix,
            Material uniform,
            Material skin,
            Material pants,
            Transform homeBase,
            Transform firstBase,
            Transform secondBase,
            Transform thirdBase)
        {
            BaseballFieldFrame frame =
                new BaseballFieldFrame(
                    homeBase.position,
                    firstBase.position,
                    secondBase.position,
                    thirdBase.position);

            Vector3[] positions =
            {
                frame.ToWorld(-13.5f, 16.5f, 0f), // 3B
                frame.ToWorld(-7.5f, 24f, 0f),   // SS
                frame.ToWorld(7.5f, 24f, 0f),    // 2B
                frame.ToWorld(13.5f, 16.5f, 0f), // 1B
                frame.ToWorld(-24f, 48f, 0f),    // LF
                frame.ToWorld(0f, 58f, 0f),      // CF
                frame.ToWorld(24f, 48f, 0f)      // RF
            };

            string[] roleNames =
            {
                "3B",
                "SS",
                "2B",
                "1B",
                "LF",
                "CF",
                "RF"
            };

            FielderAgent[] agents =
                new FielderAgent[positions.Length];

            for (int i = 0; i < positions.Length; i++)
            {
                CharacterBuild fielder =
                    BuildBlockPlayer(
                        parent,
                        $"{prefix}_{roleNames[i]}",
                        positions[i],
                        LookAtRotation(
                            positions[i],
                            homeBase.position),
                        uniform,
                        skin,
                        pants,
                        uniform,
                        false,
                        false);

                // Keep fielders and batter-runners at the same human scale.
                fielder.Root.transform.localScale =
                    Vector3.one;

                FielderAgent agent =
                    fielder.Root.AddComponent<FielderAgent>();

                float speed =
                    i >= 4
                        ? 9.45f
                        : 8.85f;

                agent.Configure(
                    speed,
                    1.35f);

                ConfigureFielderMotion(
                    fielder,
                    agent,
                    true);

                agents[i] = agent;
            }

            return agents;
        }

        private static GamePauseMenu CreatePauseMenu(
            Transform parent)
        {
            Button pauseButton = CreateButton(
                parent,
                "Ⅱ",
                new Vector2(845f, 470f),
                new Color(.03f, .08f, .14f, .88f));

            RectTransform pauseRect =
                pauseButton.GetComponent<RectTransform>();
            pauseRect.sizeDelta =
                new Vector2(92f, 72f);

            Text pauseLabel =
                pauseButton.GetComponentInChildren<Text>(true);
            if (pauseLabel != null)
                pauseLabel.fontSize = 31;

            GameObject panel =
                FullscreenRect(parent, "PausePanel");

            Image dim = panel.AddComponent<Image>();
            dim.color =
                new Color(0f, 0f, 0f, .70f);
            dim.raycastTarget = true;

            GameObject menuBox = new GameObject(
                "PauseMenuBox",
                typeof(RectTransform),
                typeof(Image));

            menuBox.transform.SetParent(
                panel.transform,
                false);

            RectTransform menuRect =
                menuBox.GetComponent<RectTransform>();
            menuRect.anchorMin =
                menuRect.anchorMax =
                    new Vector2(.5f, .5f);
            menuRect.sizeDelta =
                new Vector2(650f, 470f);

            menuBox.GetComponent<Image>().color =
                new Color(.025f, .065f, .115f, .98f);

            Text title = CreateHudText(
                menuBox.transform,
                "일시정지",
                new Vector2(0f, 135f),
                42,
                500f);

            Button mainButton = CreateButton(
                menuBox.transform,
                "메인화면으로",
                new Vector2(0f, 20f),
                new Color(.18f, .35f, .92f, 1f));

            Button closeButton = CreateButton(
                menuBox.transform,
                "닫기",
                new Vector2(0f, -105f),
                new Color(.12f, .18f, .26f, 1f));

            GameObject owner =
                new GameObject("GamePauseMenu");
            owner.transform.SetParent(parent, false);

            GamePauseMenu pauseMenu =
                owner.AddComponent<GamePauseMenu>();

            pauseMenu.Configure(
                pauseButton,
                panel,
                mainButton,
                closeButton);

            return pauseMenu;
        }

        private static BattingFeedbackPresenter CreateBattingFeedback(
            Transform parent)
        {
            GameObject panel = new GameObject(
                "BattingFeedback",
                typeof(RectTransform),
                typeof(Image),
                typeof(CanvasGroup));

            panel.transform.SetParent(
                parent,
                false);

            RectTransform rect =
                panel.GetComponent<RectTransform>();

            rect.anchorMin =
                rect.anchorMax =
                    new Vector2(.5f, .5f);

            rect.anchoredPosition =
                new Vector2(0f, 285f);

            rect.sizeDelta =
                new Vector2(760f, 150f);

            Image image =
                panel.GetComponent<Image>();

            image.color =
                new Color(
                    .015f,
                    .035f,
                    .065f,
                    .86f);

            image.raycastTarget = false;

            GameObject accent =
                new GameObject(
                    "Accent",
                    typeof(RectTransform),
                    typeof(Image));

            accent.transform.SetParent(
                panel.transform,
                false);

            RectTransform accentRect =
                accent.GetComponent<RectTransform>();

            accentRect.anchorMin =
                new Vector2(0f, 0f);

            accentRect.anchorMax =
                new Vector2(0f, 1f);

            accentRect.pivot =
                new Vector2(0f, .5f);

            accentRect.anchoredPosition =
                Vector2.zero;

            accentRect.sizeDelta =
                new Vector2(7f, 0f);

            accent.GetComponent<Image>().color =
                new Color(
                    .12f,
                    .72f,
                    1f,
                    .95f);

            Text quality =
                CreateHudText(
                    panel.transform,
                    "Quality",
                    new Vector2(0f, 34f),
                    38,
                    700f);

            quality.fontStyle =
                FontStyle.Bold;

            Text detail =
                CreateHudText(
                    panel.transform,
                    "Detail",
                    new Vector2(0f, -22f),
                    22,
                    700f);

            Text play =
                CreateHudText(
                    panel.transform,
                    "Play",
                    new Vector2(0f, -60f),
                    18,
                    700f);

            quality.rectTransform
                .anchoredPosition =
                    new Vector2(0f, 34f);

            detail.rectTransform
                .anchoredPosition =
                    new Vector2(0f, -18f);

            play.rectTransform
                .anchoredPosition =
                    new Vector2(0f, -52f);

            BattingFeedbackPresenter presenter =
                panel.AddComponent<
                    BattingFeedbackPresenter>();

            presenter.Configure(
                panel.GetComponent<CanvasGroup>(),
                quality,
                detail,
                play);

            return presenter;
        }

        private static RectTransform CreateTopLeftBroadcastPanel(
            Transform parent,
            Vector2 size)
        {
            GameObject panel =
                new GameObject(
                    "BroadcastScoreboard",
                    typeof(RectTransform),
                    typeof(Image));

            panel.transform.SetParent(
                parent,
                false);

            RectTransform rect =
                panel.GetComponent<RectTransform>();

            rect.anchorMin =
                new Vector2(0f, 1f);
            rect.anchorMax =
                new Vector2(0f, 1f);
            rect.pivot =
                new Vector2(0f, 1f);
            rect.anchoredPosition =
                Vector2.zero;
            rect.sizeDelta =
                size;

            Image image =
                panel.GetComponent<Image>();

            image.color =
                new Color(.015f, .045f, .085f, .90f);
            image.raycastTarget =
                false;

            return rect;
        }

        private static Text CreatePanelText(
            Transform parent,
            string name,
            Vector2 topLeftPosition,
            Vector2 size,
            int fontSize,
            TextAnchor alignment)
        {
            GameObject go =
                new GameObject(
                    name,
                    typeof(RectTransform),
                    typeof(Text));

            go.transform.SetParent(
                parent,
                false);

            RectTransform rect =
                go.GetComponent<RectTransform>();

            rect.anchorMin =
                new Vector2(0f, 1f);
            rect.anchorMax =
                new Vector2(0f, 1f);
            rect.pivot =
                new Vector2(0f, 1f);
            rect.anchoredPosition =
                topLeftPosition;
            rect.sizeDelta =
                size;

            Text text =
                go.GetComponent<Text>();

            text.font =
                GetFont();
            text.fontSize =
                fontSize;
            text.alignment =
                alignment;
            text.color =
                Color.white;
            text.horizontalOverflow =
                HorizontalWrapMode.Overflow;
            text.verticalOverflow =
                VerticalWrapMode.Truncate;

            Outline outline =
                go.AddComponent<Outline>();

            outline.effectColor =
                new Color(0f, 0f, 0f, .92f);
            outline.effectDistance =
                new Vector2(2f, -2f);

            return text;
        }

        private static void CreateBroadcastPanel(
            Transform parent,
            Vector2 position,
            Vector2 size)
        {
            GameObject panel = new GameObject(
                "BroadcastScoreboard",
                typeof(RectTransform),
                typeof(Image));

            panel.transform.SetParent(parent, false);

            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Image image = panel.GetComponent<Image>();
            image.color = new Color(.015f, .045f, .085f, .90f);
            image.raycastTarget = false;

            GameObject accent = new GameObject(
                "Accent",
                typeof(RectTransform),
                typeof(Image));

            accent.transform.SetParent(panel.transform, false);
            RectTransform accentRect =
                accent.GetComponent<RectTransform>();
            accentRect.anchorMin = new Vector2(0f, 0f);
            accentRect.anchorMax = new Vector2(0f, 1f);
            accentRect.pivot = new Vector2(0f, .5f);
            accentRect.anchoredPosition = Vector2.zero;
            accentRect.sizeDelta = new Vector2(8f, 0f);

            accent.GetComponent<Image>().color =
                new Color(.10f, .55f, .95f, .95f);
        }

        private static Text CreateHudText(
            Transform parent,
            string name,
            Vector2 position,
            int fontSize,
            float width)
        {
            GameObject go = new GameObject(
                name,
                typeof(RectTransform),
                typeof(Text));

            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(width, 58f);

            Text text = go.GetComponent<Text>();
            text.font = GetFont();
            text.fontSize = fontSize;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;

            Outline outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, .92f);
            outline.effectDistance = new Vector2(2f, -2f);

            return text;
        }

        private static RectTransform CreateSafeAreaRoot(
            Transform parent,
            string name)
        {
            GameObject go =
                new GameObject(
                    name,
                    typeof(RectTransform),
                    typeof(SafeAreaRect));

            go.transform.SetParent(
                parent,
                false);

            RectTransform rect =
                go.GetComponent<RectTransform>();

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            return rect;
        }

        private static Button CreateReadyTouchSurface(
            Transform parent)
        {
            GameObject go =
                new GameObject(
                    "TapToReadySurface",
                    typeof(RectTransform),
                    typeof(Image),
                    typeof(Button));

            go.transform.SetParent(
                parent,
                false);

            // Keep this as the first sibling so pause/demo controls created
            // afterwards remain clickable above it.
            go.transform.SetAsFirstSibling();

            RectTransform rect =
                go.GetComponent<RectTransform>();

            rect.anchorMin =
                Vector2.zero;
            rect.anchorMax =
                Vector2.one;
            rect.offsetMin =
                Vector2.zero;
            rect.offsetMax =
                Vector2.zero;

            Image image =
                go.GetComponent<Image>();

            // Nearly invisible, but still raycastable.
            image.color =
                new Color(
                    0f,
                    0f,
                    0f,
                    .001f);

            Button button =
                go.GetComponent<Button>();

            Navigation navigation =
                button.navigation;
            navigation.mode =
                Navigation.Mode.None;
            button.navigation =
                navigation;

            return button;
        }

        private static Button CreateAnchoredButton(
            Transform parent,
            string label,
            Vector2 anchor,
            Vector2 anchoredPosition,
            Vector2 size,
            Color color)
        {
            Button button =
                CreateButton(
                    parent,
                    label,
                    Vector2.zero,
                    color);

            RectTransform rect =
                button.GetComponent<RectTransform>();

            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot =
                new Vector2(.5f, .5f);

            rect.anchoredPosition =
                anchoredPosition;

            rect.sizeDelta = size;

            return button;
        }

        private static Button CreateButton(
            Transform parent,
            string label,
            Vector2 position,
            Color color)
        {
            GameObject go = new GameObject(
                label + "_Button",
                typeof(RectTransform),
                typeof(Image),
                typeof(Button));

            go.transform.SetParent(parent, false);

            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(270f, 100f);

            go.GetComponent<Image>().color = color;

            GameObject labelObject = new GameObject(
                "Label",
                typeof(RectTransform),
                typeof(Text));

            labelObject.transform.SetParent(go.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            Text text = labelObject.GetComponent<Text>();
            text.font = GetFont();
            text.fontSize = 36;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = label;

            return go.GetComponent<Button>();
        }

        private static GameObject FullscreenRect(Transform parent, string name)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return go;
        }

        private static void AddPanelBehind(
            Text text,
            Color color,
            Vector2 padding)
        {
            GameObject panel = new GameObject(
                text.name + "_Panel",
                typeof(RectTransform),
                typeof(Image));

            panel.transform.SetParent(text.transform.parent, false);
            panel.transform.SetSiblingIndex(text.transform.GetSiblingIndex());

            RectTransform textRect = text.rectTransform;
            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = textRect.anchorMin;
            rect.anchorMax = textRect.anchorMax;
            rect.anchoredPosition = textRect.anchoredPosition;
            rect.sizeDelta = textRect.sizeDelta + padding;

            panel.GetComponent<Image>().color = color;
        }

        private static void AddBorder(
            RectTransform parent,
            Color color,
            float thickness)
        {
            CreateBorder(parent, "Top", new Vector2(0f, parent.rect.height * .5f),
                new Vector2(parent.rect.width + thickness, thickness), color);
            CreateBorder(parent, "Bottom", new Vector2(0f, -parent.rect.height * .5f),
                new Vector2(parent.rect.width + thickness, thickness), color);
            CreateBorder(parent, "Left", new Vector2(-parent.rect.width * .5f, 0f),
                new Vector2(thickness, parent.rect.height), color);
            CreateBorder(parent, "Right", new Vector2(parent.rect.width * .5f, 0f),
                new Vector2(thickness, parent.rect.height), color);
        }

        private static void CreateBorder(
            RectTransform parent,
            string name,
            Vector2 position,
            Vector2 size,
            Color color)
        {
            GameObject go = new GameObject(
                name,
                typeof(RectTransform),
                typeof(Image));

            go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Image image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        private static void CreateStandFacingField(
            Transform parent,
            string name,
            Vector3 origin,
            Vector3 fieldLookPoint,
            float width,
            int tiers,
            float tierHeight,
            float tierDepth,
            Material structure,
            Material seat)
        {
            GameObject stand = new GameObject(name);
            stand.transform.SetParent(parent);
            stand.transform.position = origin;

            Vector3 towardField = fieldLookPoint - origin;
            towardField.y = 0f;
            stand.transform.rotation = Quaternion.LookRotation(
                towardField.normalized,
                Vector3.up);

            for (int i = 0; i < tiers; i++)
            {
                float back = -i * tierDepth;

                Cube(
                    stand.transform,
                    $"Tier_{i + 1}",
                    new Vector3(
                        0f,
                        .60f + i * tierHeight,
                        back),
                    new Vector3(
                        width,
                        tierHeight + .25f,
                        tierDepth + .70f),
                    structure);

                Cube(
                    stand.transform,
                    $"Seats_{i + 1}",
                    new Vector3(
                        0f,
                        1.28f + i * tierHeight,
                        back + tierDepth * .12f),
                    new Vector3(
                        width * .95f,
                        .34f,
                        tierDepth * .78f),
                    seat,
                    collider: false);
            }

            float totalDepth = Mathf.Max(1f, (tiers - 1) * tierDepth + tierDepth);
            float totalHeight = Mathf.Max(2f, tiers * tierHeight + 1.2f);

            Cube(
                stand.transform,
                "RearStructure",
                new Vector3(
                    0f,
                    totalHeight * .5f,
                    -totalDepth + tierDepth * .35f),
                new Vector3(
                    width + 1.5f,
                    totalHeight,
                    1.2f),
                structure);
        }

        private static Transform CreateBase(
            Transform parent,
            string name,
            Vector3 position,
            Material material)
        {
            GameObject go =
                Cube(
                    parent,
                    name,
                    position,
                    new Vector3(.75f, .08f, .75f),
                    material,
                    Quaternion.Euler(0f, 45f, 0f));

            MarkGroundSurface(
                go,
                BaseballGroundSurfaceKind.Base);

            return go.transform;
        }

        private static void MarkGroundSurface(
            GameObject go,
            BaseballGroundSurfaceKind kind)
        {
            if (go == null)
                return;

            BaseballGroundSurface marker =
                go.GetComponent<BaseballGroundSurface>();

            if (marker == null)
            {
                marker =
                    go.AddComponent<
                        BaseballGroundSurface>();
            }

            marker.Configure(kind);
        }

        private static void CreateLine(
            Transform parent,
            string name,
            Vector3 position,
            float length,
            float rotationY,
            Material material)
        {
            Cube(
                parent,
                name,
                position,
                new Vector3(.10f, .025f, length),
                material,
                Quaternion.Euler(0f, rotationY, 0f),
                collider: false);
        }

        private static GameObject Cube(
            Transform parent,
            string name,
            Vector3 position,
            Vector3 scale,
            Material material,
            Quaternion? rotation = null,
            bool collider = true)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.transform.localRotation = rotation ?? Quaternion.identity;

            Renderer renderer = go.GetComponent<Renderer>();
            renderer.sharedMaterial = material;

            if (!collider)
            {
                Collider c = go.GetComponent<Collider>();
                if (c != null)
                    UnityEngine.Object.Destroy(c);
            }

            return go;
        }

        private static GameObject Cylinder(
            Transform parent,
            string name,
            Vector3 position,
            Vector3 scale,
            Material material)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        private static Material MakeMaterial(string name, Color color)
        {
            Shader shader =
                Shader.Find("Universal Render Pipeline/Lit") ??
                Shader.Find("Standard") ??
                Shader.Find("Sprites/Default");

            Material material = new(shader);
            material.name = name;

            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);

            return material;
        }

        private static Font GetFont()
        {
            Font korean = Font.CreateDynamicFontFromOSFont(
                new[]
                {
                    "Malgun Gothic",
                    "Noto Sans CJK KR",
                    "Noto Sans KR",
                    "Apple SD Gothic Neo",
                    "Arial Unicode MS"
                },
                32);

            if (korean != null)
                return korean;

            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static Quaternion LookAtRotation(Vector3 from, Vector3 to)
        {
            return Quaternion.LookRotation(
                (to - from).normalized,
                Vector3.up);
        }

        private static void SetPrivateField(
            object target,
            string fieldName,
            object value)
        {
            var field = target.GetType().GetField(
                fieldName,
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);

            if (field == null)
                throw new MissingFieldException(
                    target.GetType().Name,
                    fieldName);

            field.SetValue(target, value);
        }

        private readonly struct CharacterBuild
        {
            public readonly GameObject Root;
            public readonly Transform VisualRoot;
            public readonly Transform Body;
            public readonly Transform ThrowingArm;
            public readonly Transform GloveArm;
            public readonly Transform LeadLeg;
            public readonly Transform Bat;

            public CharacterBuild(
                GameObject root,
                Transform visualRoot,
                Transform body,
                Transform throwingArm,
                Transform gloveArm,
                Transform leadLeg,
                Transform bat)
            {
                Root = root;
                VisualRoot = visualRoot;
                Body = body;
                ThrowingArm = throwingArm;
                GloveArm = gloveArm;
                LeadLeg = leadLeg;
                Bat = bat;
            }
        }
    }
}
