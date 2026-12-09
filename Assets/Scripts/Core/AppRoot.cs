using System;
using System.Collections;
using BestJam.Game;
using BestJam.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace BestJam
{
    /// <summary>
    /// Persistent application entry point: owns the UI, settings, input and scene flow.
    /// Lives in the Bootstrap scene and survives every scene load.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class AppRoot : MonoBehaviour
    {
        public static AppRoot Instance { get; private set; }

        [Header("Services")]
        [SerializeField] private AppUI ui;
        [SerializeField] private AppSettings settings;
        [SerializeField] private AudioService audioService;
        [SerializeField] private GameSession gameSession;

        [Header("Scenes")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private string gameplaySceneName = "Gameplay";

        public bool InGameplay { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsLoading { get; private set; }
        public AppUI UI => ui;
        public AppSettings Settings => settings;

        private InputAction pauseAction;
        private bool createdFallbackPauseAction;
        private bool settingsOpenedFromPause;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (settings == null)
            {
                settings = GetComponent<AppSettings>();
            }

            if (audioService == null)
            {
                audioService = GetComponent<AudioService>();
            }

            settings.Load();
            audioService.Initialize(settings);

            if (gameSession == null)
            {
                gameSession = GetComponent<GameSession>();
            }

            if (gameSession == null)
            {
                gameSession = gameObject.AddComponent<GameSession>();
            }
        }

        private void Start()
        {
            if (ui == null)
            {
                Debug.LogError("[App] AppUI reference is missing.");
                return;
            }

            ui.Initialize(settings);
            gameSession.Initialize(ui);
            BindUI();
            SetupPauseInput();
            SceneManager.sceneLoaded += OnSceneLoaded;

            string activeScene = SceneManager.GetActiveScene().name;
            if (activeScene == mainMenuSceneName)
            {
                EnterMainMenu();
            }
            else if (activeScene == gameplaySceneName)
            {
                EnterGameplay();
            }
            else
            {
                StartCoroutine(LoadAndEnter(mainMenuSceneName, EnterMainMenu));
            }
        }

        public void StartGame()
        {
            if (IsLoading)
            {
                return;
            }

            settings.Save();
            StartCoroutine(LoadAndEnter(gameplaySceneName, EnterGameplay));
        }

        public void RequestMainMenu()
        {
            if (IsLoading)
            {
                return;
            }

            settings.Save();
            IsPaused = false;
            Time.timeScale = 1f;
            gameSession?.End();
            StartCoroutine(LoadAndEnter(mainMenuSceneName, EnterMainMenu));
        }

        public void Pause()
        {
            if (!InGameplay || IsPaused || IsLoading)
            {
                return;
            }

            if (gameSession != null && gameSession.IsEnded)
            {
                return;
            }

            IsPaused = true;
            Time.timeScale = 0f;
            ui.ShowPause();
        }

        public void Resume()
        {
            if (!IsPaused)
            {
                return;
            }

            IsPaused = false;
            Time.timeScale = 1f;
            if (gameSession != null && gameSession.IsRunning && !gameSession.IsEnded)
            {
                ui.ShowGame();
            }
            else
            {
                ui.ShowHud();
            }
        }

        public void TogglePause()
        {
            if (IsLoading || !InGameplay)
            {
                return;
            }

            if (ui.IsSettingsVisible)
            {
                CloseSettings();
                return;
            }

            if (IsPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        public void Quit()
        {
            settings.Save();

            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                // A browser page cannot close itself; the UI hides the quit buttons.
                return;
            }

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void BindUI()
        {
            ui.PlayRequested += StartGame;
            ui.PauseRequested += TogglePause;
            ui.ResumeRequested += Resume;
            ui.SettingsRequested += OpenSettings;
            ui.SettingsBackRequested += CloseSettings;
            ui.MainMenuRequested += RequestMainMenu;
            ui.QuitRequested += Quit;
        }

        public void OpenSettings()
        {
            if (IsLoading)
            {
                return;
            }

            settingsOpenedFromPause = InGameplay && IsPaused;
            ui.ShowSettings();
        }

        public void CloseSettings()
        {
            settings.Save();

            if (settingsOpenedFromPause)
            {
                ui.ShowPause();
            }
            else
            {
                ui.ShowMainMenu();
            }

            settingsOpenedFromPause = false;
        }

        private void SetupPauseInput()
        {
            InputActionAsset actions = InputSystem.actions;
            if (actions != null)
            {
                pauseAction = actions.FindAction("Player/Pause", false);
            }

            if (pauseAction == null)
            {
                pauseAction = new InputAction("Pause", InputActionType.Button);
                pauseAction.AddBinding("<Keyboard>/escape");
                pauseAction.AddBinding("<Gamepad>/start");
                createdFallbackPauseAction = true;
            }

            pauseAction.performed += OnPausePerformed;
            pauseAction.Enable();
        }

        private void OnPausePerformed(InputAction.CallbackContext context)
        {
            HandleBackInput();
        }

        private void HandleBackInput()
        {
            if (IsLoading)
            {
                return;
            }

            if (ui.IsSettingsVisible)
            {
                CloseSettings();
                return;
            }

            if (InGameplay)
            {
                TogglePause();
            }
        }

        private IEnumerator LoadAndEnter(string sceneName, Action onLoaded)
        {
            if (IsLoading)
            {
                yield break;
            }

            IsLoading = true;
            IsPaused = false;
            Time.timeScale = 1f;
            ui.ShowLoading();
            yield return null;

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            if (operation == null)
            {
                Debug.LogError($"[App] Could not load scene '{sceneName}'. Is it added to Build Settings?");
                IsLoading = false;
                ui.HideLoading();
                ui.ShowMainMenu();
                yield break;
            }

            operation.allowSceneActivation = false;

            while (operation.progress < 0.9f)
            {
                ui.SetLoadingProgress(operation.progress / 0.9f);
                yield return null;
            }

            ui.SetLoadingProgress(1f);
            yield return null;

            operation.allowSceneActivation = true;
            while (!operation.isDone)
            {
                yield return null;
            }

            IsLoading = false;
            ui.HideLoading();
            onLoaded?.Invoke();
        }

        private void EnterMainMenu()
        {
            InGameplay = false;
            IsPaused = false;
            Time.timeScale = 1f;
            ui.ShowMainMenu();
        }

        private void EnterGameplay()
        {
            InGameplay = true;
            IsPaused = false;
            Time.timeScale = 1f;

            if (gameSession != null)
            {
                gameSession.Begin();
            }
            else
            {
                ui.ShowHud();
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name == gameplaySceneName)
            {
                InGameplay = true;
                if (!IsLoading)
                {
                    EnterGameplay();
                }
            }
            else if (scene.name == mainMenuSceneName)
            {
                InGameplay = false;
                if (!IsLoading)
                {
                    EnterMainMenu();
                }
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus || !Application.isMobilePlatform)
            {
                return;
            }

            Pause();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && Application.isMobilePlatform)
            {
                Pause();
            }
        }

        private void OnApplicationQuit()
        {
            settings.Save();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Time.timeScale = 1f;

            if (pauseAction != null)
            {
                pauseAction.performed -= OnPausePerformed;

                if (createdFallbackPauseAction)
                {
                    pauseAction.Disable();
                    pauseAction.Dispose();
                }
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
