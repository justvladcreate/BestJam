using System;
using BestJam.Game;
using UnityEngine;
using UnityEngine.TextCore;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace BestJam.UI
{
    /// <summary>
    /// Single UIDocument / single panel for the whole app.
    /// Screens are instantiated once and toggled with display:none.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class AppUI : MonoBehaviour
    {
        [Header("Screens")]
        [SerializeField] private VisualTreeAsset mainMenuTemplate;
        [SerializeField] private VisualTreeAsset pauseTemplate;
        [SerializeField] private VisualTreeAsset settingsTemplate;
        [SerializeField] private VisualTreeAsset hudTemplate;
        [SerializeField] private VisualTreeAsset loadingTemplate;
        [SerializeField] private VisualTreeAsset gameTemplate;

        [Header("UI Fonts")]
        [SerializeField] private Font pixelFont;
        [SerializeField] private Font titleFont;
        [Tooltip("UI is scaled relative to this reference height; fractional scales are allowed for readable text.")]
        [SerializeField] private int referenceHeight = 960;
        [SerializeField] private int maxPixelScale = 8;

        public event Action PlayRequested;
        public event Action PauseRequested;
        public event Action ResumeRequested;
        public event Action SettingsRequested;
        public event Action SettingsBackRequested;
        public event Action MainMenuRequested;
        public event Action QuitRequested;

        public bool IsInitialized { get; private set; }
        public bool IsSettingsVisible { get; private set; }
        public bool IsMainMenuVisible => mainMenu != null && mainMenu.IsVisible;
        public bool IsPauseVisible => pause != null && pause.IsVisible;
        public bool IsHudVisible => hud != null && hud.IsVisible;
        public bool IsLoadingVisible => loading != null && loading.IsVisible;
        public bool IsGameVisible => gameScreen != null && gameScreen.IsVisible;
        public GameScreen Game => gameScreen;
        public bool HasGameFont => runtimeFont != null;
        public FilterMode GameFontFilter => runtimeFont != null && runtimeFont.atlasTexture != null
            ? runtimeFont.atlasTexture.filterMode
            : FilterMode.Bilinear;
        public float PanelScale => panelSettings != null ? panelSettings.scale : 0f;
        public PanelSettings PanelSettingsAsset => panelSettings;

        private UIDocument document;
        private PanelSettings panelSettings;
        private VisualElement root;
        private FontAsset runtimeFont;
        private FontAsset runtimeTitleFont;

        private GameScreen gameScreen;
        private MainMenuScreen mainMenu;
        private PauseScreen pause;
        private SettingsScreen settingsScreen;
        private HudScreen hud;
        private LoadingScreen loading;

        private int lastScreenWidth;
        private int lastScreenHeight;

        public void Initialize(AppSettings appSettings)
        {
            if (IsInitialized)
            {
                return;
            }

            document = GetComponent<UIDocument>();
            panelSettings = document.panelSettings;
            root = document.rootVisualElement;

            if (root == null)
            {
                Debug.LogError("[UI] UIDocument has no root visual element.");
                return;
            }

            root.style.flexGrow = 1f;
            root.style.width = Length.Percent(100);
            root.style.height = Length.Percent(100);

            VisualElement appRoot = root.Q<VisualElement>("app-root") ?? root;
            appRoot.style.flexGrow = 1f;
            appRoot.style.width = Length.Percent(100);
            appRoot.style.height = Length.Percent(100);
            appRoot.Clear();

            ApplyFont(appRoot);

            gameScreen = new GameScreen(gameTemplate);
            mainMenu = new MainMenuScreen(mainMenuTemplate);
            GameAssets gameAssets = Resources.Load<GameAssets>("GameAssets");
            if (gameAssets != null)
            {
                mainMenu.SetBackground(gameAssets.GetBackground("BG_01"));
            }
            pause = new PauseScreen(pauseTemplate);
            settingsScreen = new SettingsScreen(settingsTemplate, appSettings);
            hud = new HudScreen(hudTemplate);
            loading = new LoadingScreen(loadingTemplate);

            mainMenu.PlayRequested += () => PlayRequested?.Invoke();
            mainMenu.SettingsRequested += () => SettingsRequested?.Invoke();
            mainMenu.QuitRequested += () => QuitRequested?.Invoke();

            pause.ResumeRequested += () => ResumeRequested?.Invoke();
            pause.SettingsRequested += () => SettingsRequested?.Invoke();
            pause.MainMenuRequested += () => MainMenuRequested?.Invoke();
            pause.QuitRequested += () => QuitRequested?.Invoke();

            settingsScreen.BackRequested += () => SettingsBackRequested?.Invoke();
            hud.PauseRequested += () => PauseRequested?.Invoke();

            appRoot.Add(gameScreen.Root);
            appRoot.Add(mainMenu.Root);
            appRoot.Add(pause.Root);
            appRoot.Add(settingsScreen.Root);
            appRoot.Add(hud.Root);
            appRoot.Add(loading.Root);

            ApplyTitleFont(appRoot);

            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                HideWebGlQuitButtons();
            }

            HideAll();

            root.RegisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);

            IsInitialized = true;
            ApplyPixelScale();
        }

        public void ShowMainMenu()
        {
            HideAll();
            mainMenu.Show();
        }

        public void ShowHud()
        {
            HideAll();
            hud.Show();
        }

        public void ShowGame()
        {
            HideAll();
            gameScreen.Show();
        }

        public void ShowPause()
        {
            HideAll();
            pause.Show();
        }

        public void ShowSettings()
        {
            HideAll();
            IsSettingsVisible = true;
            settingsScreen.Show();
        }

        public void ShowLoading()
        {
            HideAll();
            loading.SetProgress(0f);
            loading.Show();
        }

        public void SetLoadingProgress(float value)
        {
            loading.SetProgress(value);
        }

        public void HideLoading()
        {
            loading.Hide();
        }

        public void HideHud()
        {
            hud.Hide();
        }

        private void HideWebGlQuitButtons()
        {
            // Browsers do not let a page close its own tab.
            VisualElement menuQuit = mainMenu.Root.Q<Button>("quit-button");
            if (menuQuit != null)
            {
                menuQuit.style.display = DisplayStyle.None;
            }

            VisualElement pauseQuit = pause.Root.Q<Button>("pause-quit-button");
            if (pauseQuit != null)
            {
                pauseQuit.style.display = DisplayStyle.None;
            }
        }

        private void HideAll()
        {
            gameScreen.Hide();
            mainMenu.Hide();
            pause.Hide();
            settingsScreen.Hide();
            hud.Hide();
            loading.Hide();
            IsSettingsVisible = false;
        }

        private void Update()
        {
            if (!IsInitialized)
            {
                return;
            }

            if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
            {
                ApplyPixelScale();
            }
        }

        private void ApplyPixelScale()
        {
            lastScreenWidth = Screen.width;
            lastScreenHeight = Screen.height;

            if (panelSettings == null || referenceHeight <= 0)
            {
                return;
            }

            float scale = Screen.height / (float)referenceHeight;
            scale = Mathf.Clamp(scale, 1f, Mathf.Max(1f, maxPixelScale));

            if (!Mathf.Approximately(panelSettings.scale, scale))
            {
                panelSettings.scale = scale;
            }
        }

        private void ApplyFont(VisualElement appRoot)
        {
            if (pixelFont == null)
            {
                Debug.LogWarning("[UI] Body font is not assigned. Using the default UI font.");
                return;
            }

            try
            {
                runtimeFont = CreateSdfFont(
                    pixelFont,
                    "PTMono SDF",
                    24,
                    4,
                    512,
                    32f,
                    25f,
                    -7f);

                runtimeTitleFont = titleFont != null
                    ? CreateSdfFont(titleFont, "PTSerif Bold SDF", 32, 4, 512, 40f, 32f, -8f)
                    : null;

                var definition = new StyleFontDefinition(runtimeFont);
                root.style.unityFontDefinition = definition;
                appRoot.style.unityFontDefinition = definition;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[UI] Could not create font assets. Falling back to the TTFs. {exception.Message}");
                root.style.unityFont = pixelFont;
                appRoot.style.unityFont = pixelFont;
            }
        }

        private void ApplyTitleFont(VisualElement appRoot)
        {
            if (runtimeTitleFont == null)
            {
                return;
            }

            var definition = new StyleFontDefinition(runtimeTitleFont);
            appRoot.Query<Label>().Where(label => label.ClassListContains("title")).ForEach(label =>
            {
                label.style.unityFontDefinition = definition;
            });
        }

        private static FontAsset CreateSdfFont(
            Font source,
            string assetName,
            int samplingPointSize,
            int padding,
            int atlasSize,
            float lineHeight,
            float ascentLine,
            float descentLine)
        {
            FontAsset asset = FontAsset.CreateFontAsset(
                source,
                samplingPointSize,
                padding,
                GlyphRenderMode.SDFAA,
                atlasSize,
                atlasSize,
                AtlasPopulationMode.Dynamic);

            if (asset == null)
            {
                throw new InvalidOperationException("FontAsset.CreateFontAsset returned null.");
            }

            asset.name = assetName;
            asset.hideFlags = HideFlags.DontSave;
            asset.atlasPopulationMode = AtlasPopulationMode.Dynamic;

            FaceInfo face = asset.faceInfo;
            face.lineHeight = lineHeight;
            face.ascentLine = ascentLine;
            face.descentLine = descentLine;
            asset.faceInfo = face;

            Texture2D atlas = asset.atlasTexture;
            if (atlas != null)
            {
                atlas.filterMode = FilterMode.Bilinear;
            }

            if (asset.material != null && asset.material.mainTexture != null)
            {
                asset.material.mainTexture.filterMode = FilterMode.Bilinear;
            }

            return asset;
        }

        private void OnPointerDown(PointerDownEvent evt)
        {
            if (evt.target is VisualElement element && (element is Button || element.GetFirstAncestorOfType<Button>() != null))
            {
                AudioService.Instance?.PlayUiClick();
            }
        }

        private void OnDestroy()
        {
            if (root != null)
            {
                root.UnregisterCallback<PointerDownEvent>(OnPointerDown, TrickleDown.TrickleDown);
            }

            if (runtimeFont != null)
            {
                Destroy(runtimeFont);
                runtimeFont = null;
            }

            if (runtimeTitleFont != null)
            {
                Destroy(runtimeTitleFont);
                runtimeTitleFont = null;
            }
        }
    }
}
