using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace PortfolioBaseball.Gameplay
{
    public static class AppFlowBootstrap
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
            switch (scene.name)
            {
                case "MainMenuScene":
                    BuildMainMenu();
                    break;

                case "ResultScene":
                    BuildResultScreen();
                    break;

                case "LoadingScene":
                case "DemoScene":
                    // Old/stale entry scenes safely return to the real app entry point.
                    SceneManager.LoadScene("MainMenuScene");
                    break;
            }
        }

        private static void BuildMainMenu()
        {
            if (GameObject.Find("RuntimeMainMenu") != null)
                return;

            Time.timeScale = 1f;
            GameSessionResult.Reset();
            GameSessionSettings.Reset();

            GameObject root = new GameObject("RuntimeMainMenu");
            CreateUiCamera(
                root.transform,
                new Color(.035f, .10f, .18f));

            Canvas canvas = CreateCanvas(root.transform);
            EnsureEventSystem(root.transform);

            GameObject mainPanel = CreateFullScreenContainer(
                canvas.transform,
                "MainPanel");

            CreatePanel(
                mainPanel.transform,
                Vector2.zero,
                new Vector2(950f, 610f),
                new Color(.02f, .055f, .10f, .96f));

            CreateText(
                mainPanel.transform,
                "PORTFOLIO BASEBALL",
                new Vector2(0f, 190f),
                new Vector2(900f, 100f),
                58);

            CreateText(
                mainPanel.transform,
                "Blue  vs  Red",
                new Vector2(0f, 100f),
                new Vector2(760f, 60f),
                29);

            CreateText(
                mainPanel.transform,
                "선수 시점 모바일 야구",
                new Vector2(0f, 35f),
                new Vector2(760f, 50f),
                24);

            Button start = CreateButton(
                mainPanel.transform,
                "게임하기",
                new Vector2(0f, -115f),
                new Vector2(390f, 105f),
                new Color(.18f, .35f, .92f, 1f));

            GameObject inningPanel = CreateFullScreenContainer(
                canvas.transform,
                "InningSelectPanel");

            CreatePanel(
                inningPanel.transform,
                Vector2.zero,
                new Vector2(1040f, 650f),
                new Color(.015f, .045f, .085f, .98f));

            CreateText(
                inningPanel.transform,
                "경기 이닝 선택",
                new Vector2(0f, 215f),
                new Vector2(720f, 80f),
                46);

            CreateText(
                inningPanel.transform,
                "짧은 경기부터 정규 9이닝까지 선택할 수 있습니다",
                new Vector2(0f, 145f),
                new Vector2(860f, 55f),
                23);

            Button one = CreateButton(
                inningPanel.transform,
                "1이닝",
                new Vector2(-300f, 30f),
                new Vector2(250f, 100f),
                new Color(.10f, .32f, .68f, 1f));

            Button three = CreateButton(
                inningPanel.transform,
                "3이닝",
                new Vector2(0f, 30f),
                new Vector2(250f, 100f),
                new Color(.16f, .42f, .78f, 1f));

            Button six = CreateButton(
                inningPanel.transform,
                "6이닝",
                new Vector2(300f, 30f),
                new Vector2(250f, 100f),
                new Color(.22f, .48f, .82f, 1f));

            Button nine = CreateButton(
                inningPanel.transform,
                "9이닝",
                new Vector2(0f, -105f),
                new Vector2(250f, 100f),
                new Color(.46f, .08f, .78f, 1f));

            Button back = CreateButton(
                inningPanel.transform,
                "뒤로",
                new Vector2(0f, -230f),
                new Vector2(230f, 80f),
                new Color(.12f, .16f, .22f, 1f));

            GameObject loadingPanel = CreateFullScreenContainer(
                canvas.transform,
                "LoadingPanel");

            Image loadingBackground = loadingPanel.AddComponent<Image>();
            loadingBackground.color =
                new Color(.015f, .04f, .075f, 1f);

            CreateText(
                loadingPanel.transform,
                "경기 준비 중",
                new Vector2(0f, 80f),
                new Vector2(700f, 80f),
                42);

            Text percent = CreateText(
                loadingPanel.transform,
                "0%",
                new Vector2(0f, -20f),
                new Vector2(300f, 55f),
                28);

            RectTransform barFill =
                CreateLoadingBar(loadingPanel.transform);

            Text loadingStatus = CreateText(
                loadingPanel.transform,
                "",
                new Vector2(0f, -170f),
                new Vector2(850f, 55f),
                22);

            inningPanel.SetActive(false);
            loadingPanel.SetActive(false);

            MainMenuFlowController flow =
                root.AddComponent<MainMenuFlowController>();

            flow.Configure(
                mainPanel,
                inningPanel,
                loadingPanel,
                percent,
                barFill,
                loadingStatus);

            start.onClick.AddListener(
                flow.ShowInningSelection);

            back.onClick.AddListener(
                flow.ShowMainMenu);

            one.onClick.AddListener(
                () => flow.StartGame(1));

            three.onClick.AddListener(
                () => flow.StartGame(3));

            six.onClick.AddListener(
                () => flow.StartGame(6));

            nine.onClick.AddListener(
                () => flow.StartGame(9));
        }

        private static void BuildResultScreen()
        {
            if (GameObject.Find("RuntimeResult") != null)
                return;

            Time.timeScale = 1f;

            GameObject root = new GameObject("RuntimeResult");
            CreateUiCamera(
                root.transform,
                new Color(.03f, .07f, .12f));

            Canvas canvas = CreateCanvas(root.transform);
            EnsureEventSystem(root.transform);

            CreatePanel(
                canvas.transform,
                Vector2.zero,
                new Vector2(950f, 620f),
                new Color(.015f, .045f, .085f, .97f));

            int player = GameSessionResult.PlayerScore;
            int opponent = GameSessionResult.OpponentScore;

            string result =
                player > opponent
                    ? "승리"
                    : player < opponent
                        ? "패배"
                        : "무승부";

            CreateText(
                canvas.transform,
                "FINAL",
                new Vector2(0f, 205f),
                new Vector2(500f, 70f),
                38);

            CreateText(
                canvas.transform,
                result,
                new Vector2(0f, 115f),
                new Vector2(500f, 95f),
                60);

            CreateText(
                canvas.transform,
                $"Blue   {player}  :  {opponent}   Red",
                new Vector2(0f, 15f),
                new Vector2(850f, 75f),
                34);

            CreateText(
                canvas.transform,
                $"{GameSessionSettings.SelectedInnings}이닝 경기 종료",
                new Vector2(0f, -70f),
                new Vector2(650f, 50f),
                24);

            CreateText(
                canvas.transform,
                "잠시 후 메인 화면으로 돌아갑니다",
                new Vector2(0f, -130f),
                new Vector2(800f, 55f),
                24);

            Button main = CreateButton(
                canvas.transform,
                "메인으로",
                new Vector2(0f, -235f),
                new Vector2(320f, 90f),
                new Color(.18f, .35f, .92f, 1f));

            main.onClick.AddListener(
                ReturnToMainMenu);

            ResultReturnRunner runner =
                root.AddComponent<ResultReturnRunner>();
            runner.Begin();
        }

        public static void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenuScene");
        }

        private static GameObject CreateFullScreenContainer(
            Transform parent,
            string name)
        {
            GameObject go = new GameObject(
                name,
                typeof(RectTransform));

            go.transform.SetParent(parent, false);

            RectTransform rect =
                go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            return go;
        }

        private static Camera CreateUiCamera(
            Transform parent,
            Color background)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            go.transform.SetParent(parent);

            Camera camera = go.AddComponent<Camera>();
            camera.clearFlags =
                CameraClearFlags.SolidColor;
            camera.backgroundColor = background;
            return camera;
        }

        private static Canvas CreateCanvas(
            Transform parent)
        {
            GameObject go = new GameObject(
                "Canvas",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));

            go.transform.SetParent(parent);

            Canvas canvas = go.GetComponent<Canvas>();
            canvas.renderMode =
                RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler =
                go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode =
                CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution =
                new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = .5f;

            go.AddComponent<KoreanUiFontBootstrap>();
            return canvas;
        }

        private static void EnsureEventSystem(
            Transform parent)
        {
            EventSystem existing =
                Object.FindFirstObjectByType<EventSystem>();

            if (existing != null)
                return;

            GameObject go = new GameObject("EventSystem");
            go.transform.SetParent(parent);
            go.AddComponent<EventSystem>();

            InputSystemUIInputModule module =
                go.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        private static void CreatePanel(
            Transform parent,
            Vector2 position,
            Vector2 size,
            Color color)
        {
            GameObject go = new GameObject(
                "Panel",
                typeof(RectTransform),
                typeof(Image));

            go.transform.SetParent(parent, false);

            RectTransform rect =
                go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax =
                new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            go.GetComponent<Image>().color = color;
        }

        private static Text CreateText(
            Transform parent,
            string value,
            Vector2 position,
            Vector2 size,
            int fontSize)
        {
            GameObject go = new GameObject(
                string.IsNullOrEmpty(value)
                    ? "Text"
                    : value,
                typeof(RectTransform),
                typeof(Text));

            go.transform.SetParent(parent, false);

            RectTransform rect =
                go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax =
                new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Text text = go.GetComponent<Text>();
            text.font = GetFont();
            text.fontSize = fontSize;
            text.alignment =
                TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.text = value;

            Outline outline =
                go.AddComponent<Outline>();
            outline.effectColor =
                new Color(0f, 0f, 0f, .9f);
            outline.effectDistance =
                new Vector2(2f, -2f);

            return text;
        }

        private static Button CreateButton(
            Transform parent,
            string value,
            Vector2 position,
            Vector2 size,
            Color color)
        {
            GameObject go = new GameObject(
                value + "_Button",
                typeof(RectTransform),
                typeof(Image),
                typeof(Button));

            go.transform.SetParent(parent, false);

            RectTransform rect =
                go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax =
                new Vector2(.5f, .5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            go.GetComponent<Image>().color = color;

            GameObject labelObject = new GameObject(
                "Label",
                typeof(RectTransform),
                typeof(Text));

            labelObject.transform.SetParent(
                go.transform,
                false);

            RectTransform labelRect =
                labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            Text label =
                labelObject.GetComponent<Text>();
            label.font = GetFont();
            label.fontSize = 34;
            label.alignment =
                TextAnchor.MiddleCenter;
            label.color = Color.white;
            label.text = value;

            return go.GetComponent<Button>();
        }

        private static RectTransform CreateLoadingBar(
            Transform parent)
        {
            GameObject back = new GameObject(
                "LoadingBar",
                typeof(RectTransform),
                typeof(Image));

            back.transform.SetParent(parent, false);

            RectTransform backRect =
                back.GetComponent<RectTransform>();
            backRect.anchorMin = backRect.anchorMax =
                new Vector2(.5f, .5f);
            backRect.anchoredPosition =
                new Vector2(0f, -100f);
            backRect.sizeDelta =
                new Vector2(700f, 38f);

            back.GetComponent<Image>().color =
                new Color(.12f, .16f, .22f, 1f);

            GameObject fill = new GameObject(
                "Fill",
                typeof(RectTransform),
                typeof(Image));

            fill.transform.SetParent(
                back.transform,
                false);

            RectTransform rect =
                fill.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, .5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0f, 0f);

            fill.GetComponent<Image>().color =
                new Color(.12f, .55f, .96f, 1f);

            return rect;
        }

        private static Font GetFont()
        {
            Font font =
                Font.CreateDynamicFontFromOSFont(
                    new[]
                    {
                        "Malgun Gothic",
                        "Noto Sans CJK KR",
                        "Noto Sans KR",
                        "Apple SD Gothic Neo",
                        "Arial Unicode MS"
                    },
                    32);

            if (font != null)
                return font;

            return Resources.GetBuiltinResource<Font>(
                "LegacyRuntime.ttf");
        }
    }

    public sealed class MainMenuFlowController :
        MonoBehaviour
    {
        private GameObject _mainPanel;
        private GameObject _inningPanel;
        private GameObject _loadingPanel;
        private Text _percent;
        private RectTransform _fill;
        private Text _loadingStatus;
        private bool _loading;

        public void Configure(
            GameObject mainPanel,
            GameObject inningPanel,
            GameObject loadingPanel,
            Text percent,
            RectTransform fill,
            Text loadingStatus)
        {
            _mainPanel = mainPanel;
            _inningPanel = inningPanel;
            _loadingPanel = loadingPanel;
            _percent = percent;
            _fill = fill;
            _loadingStatus = loadingStatus;
        }

        public void ShowInningSelection()
        {
            if (_loading)
                return;

            _mainPanel.SetActive(false);
            _inningPanel.SetActive(true);
            _loadingPanel.SetActive(false);
        }

        public void ShowMainMenu()
        {
            if (_loading)
                return;

            _mainPanel.SetActive(true);
            _inningPanel.SetActive(false);
            _loadingPanel.SetActive(false);
        }

        public void StartGame(int innings)
        {
            if (_loading)
                return;

            GameSessionSettings.SetInnings(innings);

            _loading = true;
            _mainPanel.SetActive(false);
            _inningPanel.SetActive(false);
            _loadingPanel.SetActive(true);

            if (_loadingStatus != null)
                _loadingStatus.text =
                    $"{GameSessionSettings.SelectedInnings}이닝 경기를 준비합니다";

            StartCoroutine(LoadGameScene());
        }

        private IEnumerator LoadGameScene()
        {
            const string gamePath =
                "Assets/BaseballGame/GameScene.unity";

            int buildIndex =
                SceneUtility.GetBuildIndexByScenePath(gamePath);

            if (buildIndex < 0)
            {
                if (_loadingStatus != null)
                {
                    _loadingStatus.text =
                        "GameScene이 Build Settings에 없습니다.";
                }

                _loading = false;
                yield break;
            }

            // Presentation-only loading sequence.
            // We deliberately avoid allowSceneActivation because some Unity 6
            // configurations can remain parked at 0.9/100% while activation is deferred.
            const float duration = 1.35f;
            const float barWidth = 700f;

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float progress =
                    Mathf.Clamp01(elapsed / duration);

                if (_percent != null)
                {
                    _percent.text =
                        $"{Mathf.RoundToInt(progress * 100f)}%";
                }

                if (_fill != null)
                {
                    _fill.sizeDelta =
                        new Vector2(
                            barWidth * progress,
                            0f);
                }

                yield return null;
            }

            if (_percent != null)
                _percent.text = "100%";

            if (_fill != null)
                _fill.sizeDelta =
                    new Vector2(barWidth, 0f);

            if (_loadingStatus != null)
                _loadingStatus.text = "경기장에 입장합니다";

            // One frame lets the final 100% UI render.
            yield return null;

            GameSessionResult.AuthorizeGameScene();

            // Synchronous scene activation is intentional here:
            // once this call returns, GameScene is the active scene.
            SceneManager.LoadScene(buildIndex, LoadSceneMode.Single);
        }
    }

    public sealed class ResultReturnRunner :
        MonoBehaviour
    {
        public void Begin()
        {
            StartCoroutine(ReturnRoutine());
        }

        private IEnumerator ReturnRoutine()
        {
            yield return new WaitForSecondsRealtime(4.5f);
            AppFlowBootstrap.ReturnToMainMenu();
        }
    }
}
