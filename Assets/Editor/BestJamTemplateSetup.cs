using System.IO;
using BestJam.Game;
using BestJam.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace BestJam.EditorTools
{
    /// <summary>
    /// One-time project scaffolding. Safe to run again: existing scenes are not overwritten.
    /// </summary>
    public static class BestJamTemplateSetup
    {
        private const string PanelSettingsPath = "Assets/UI/PanelSettings.asset";
        private const string ThemePath = "Assets/UI/Styles/DefaultTheme.tss";
        private const string AppUxmlPath = "Assets/UI/App.uxml";
        private const string MainMenuUxmlPath = "Assets/UI/Screens/MainMenu.uxml";
        private const string PauseUxmlPath = "Assets/UI/Screens/Pause.uxml";
        private const string SettingsUxmlPath = "Assets/UI/Screens/Settings.uxml";
        private const string HudUxmlPath = "Assets/UI/Screens/Hud.uxml";
        private const string LoadingUxmlPath = "Assets/UI/Screens/Loading.uxml";
        private const string FontPath = "Assets/UI/Fonts/PTMono-Regular.ttf";
        private const string TitleFontPath = "Assets/UI/Fonts/PTSerif-Bold.ttf";

        private const string GameAssetsPath = "Assets/Game/Resources/GameAssets.asset";
        private const string GameAudioPath = "Assets/Game/Resources/GameAudioLibrary.asset";
        private const string GameUxmlPath = "Assets/UI/Screens/Game.uxml";

        private const string BootstrapScenePath = "Assets/Scenes/Bootstrap.unity";
        private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string GameplayScenePath = "Assets/Scenes/Gameplay.unity";

        [MenuItem("BestJam/Template/Create Scenes and UI")]
        public static void Setup()
        {
            EnsureFolders();
            GeneratePixelTextures();
            EnsureGameAssets();
            EnsureGameAudio();
            PanelSettings panelSettings = EnsurePanelSettings();

            if (!File.Exists(BootstrapScenePath))
            {
                CreateBootstrapScene(panelSettings);
            }

            if (!File.Exists(MainMenuScenePath))
            {
                CreateEmptyCameraScene(MainMenuScenePath, "MainMenu");
            }

            if (!File.Exists(GameplayScenePath))
            {
                CreateGameplayScene();
            }

            UpdateBootstrapScene();
            ConfigureBuildSettings();
            OptimizeMobileRendering();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // The style sheet is imported before the generated textures exist.
            // Reimport it so 9-slice references resolve.
            AssetDatabase.ImportAsset("Assets/UI/Styles/Theme.uss", ImportAssetOptions.ForceUpdate);
            Debug.Log("[BestJam] Template scenes and UI are ready. Open Assets/Scenes/Bootstrap.unity and press Play.");
        }

        private static void EnsureFolders()
        {
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "UI/Textures"));
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Scenes"));
            Directory.CreateDirectory(Path.Combine(Application.dataPath, "Game/Resources"));
        }

        private static void EnsureGameAssets()
        {
            GameArtPipeline.ProcessAll();
            AssetDatabase.Refresh();

            GameAssets gameAssets = AssetDatabase.LoadAssetAtPath<GameAssets>(GameAssetsPath);
            if (gameAssets == null)
            {
                gameAssets = ScriptableObject.CreateInstance<GameAssets>();
                AssetDatabase.CreateAsset(gameAssets, GameAssetsPath);
            }

            string[] clueIds = new string[GameContent.Clues.Length];
            for (int i = 0; i < GameContent.Clues.Length; i++)
            {
                clueIds[i] = GameContent.Clues[i].Id;
            }

            gameAssets.EnsureEntries(
                GameContent.AllBackgroundIds,
                GameContent.AllPortraitIds,
                clueIds,
                GameContent.AllUiIds);

            AssignGameArt(gameAssets);
            EditorUtility.SetDirty(gameAssets);
        }

        private static void AssignGameArt(GameAssets assets)
        {
            AssignBackground(assets, "BG_01", "BG_01_exterior.jpeg");
            AssignBackground(assets, "BG_02", "BG_02_hall.jpeg");
            AssignBackground(assets, "BG_03", "BG_03_study.jpeg");
            AssignBackground(assets, "BG_03_R", "BG_03_R_set.jpeg");
            AssignBackground(assets, "BG_04", "BG_04_living.jpeg");
            AssignBackground(assets, "BG_05", "BG_05_kitchen.jpeg");
            AssignBackground(assets, "BG_06_A", "BG_06_A_storage.jpeg");
            AssignBackground(assets, "BG_06_B", "BG_06_B_storage_body.jpeg");
            AssignBackground(assets, "BG_07", "BG_07_library.jpeg");
            AssignBackground(assets, "BG_08", "BG_08_winter_garden.jpeg");

            AssignPortrait(assets, "gleb", "neutral", "CH_01_gleb_neutral.png");
            AssignPortrait(assets, "gleb", "angry", "CH_01_gleb_angry.png");
            AssignPortrait(assets, "gleb", "scared", "CH_01_gleb_scared.png");
            AssignPortrait(assets, "gleb", "broken", "CH_01_gleb_broken.png");
            AssignPortrait(assets, "gleb", "worried", "CH_01_gleb_scared.png");
            AssignPortrait(assets, "gleb", "nervous", "CH_01_gleb_scared.png");
            AssignPortrait(assets, "gleb", "confused", "CH_01_gleb_broken.png");
            AssignPortrait(assets, "gleb", "smiling", "CH_01_gleb_neutral.png");
            AssignPortrait(assets, "gleb", "serious", "CH_01_gleb_angry.png");

            AssignPortrait(assets, "elena", "neutral", "CH_02_elena_neutral.png");
            AssignPortrait(assets, "elena", "angry", "CH_02_elena_angry.png");
            AssignPortrait(assets, "elena", "cold", "CH_02_elena_angry.png");
            AssignPortrait(assets, "elena", "shaken", "CH_02_elena_sad.png");
            AssignPortrait(assets, "elena", "sad", "CH_02_elena_sad.png");
            AssignPortrait(assets, "elena", "triumphant", "CH_02_elena_triumphant.png");
            AssignPortrait(assets, "elena", "worried", "CH_02_elena_sad.png");
            AssignPortrait(assets, "elena", "scared", "CH_02_elena_sad.png");
            AssignPortrait(assets, "elena", "smiling", "CH_02_elena_triumphant.png");
            AssignPortrait(assets, "elena", "serious", "CH_02_elena_angry.png");

            AssignPortrait(assets, "pavel", "neutral", "CH_03_pavel_neutral.png");
            AssignPortrait(assets, "pavel", "panic", "CH_03_pavel_panic.png");
            AssignPortrait(assets, "pavel", "desperate", "CH_03_pavel_desperate.png");
            AssignPortrait(assets, "pavel", "angry", "CH_03_pavel_angry.png");
            AssignPortrait(assets, "pavel", "worried", "CH_03_pavel_panic.png");
            AssignPortrait(assets, "pavel", "nervous", "CH_03_pavel_panic.png");
            AssignPortrait(assets, "pavel", "confused", "CH_03_pavel_desperate.png");
            AssignPortrait(assets, "pavel", "scared", "CH_03_pavel_panic.png");
            AssignPortrait(assets, "pavel", "smiling", "CH_03_pavel_neutral.png");
            AssignPortrait(assets, "pavel", "serious", "CH_03_pavel_angry.png");

            AssignPortrait(assets, "nina", "neutral", "CH_04_nina_neutral.png");
            AssignPortrait(assets, "nina", "cold", "CH_04_nina_cold.png");
            AssignPortrait(assets, "nina", "tearful", "CH_04_nina_tearful.png");
            AssignPortrait(assets, "nina", "scared", "CH_04_nina_scared.png");
            AssignPortrait(assets, "nina", "worried", "CH_04_nina_tearful.png");
            AssignPortrait(assets, "nina", "nervous", "CH_04_nina_cold.png");
            AssignPortrait(assets, "nina", "confused", "CH_04_nina_cold.png");
            AssignPortrait(assets, "nina", "angry", "CH_04_nina_cold.png");
            AssignPortrait(assets, "nina", "smiling", "CH_04_nina_neutral.png");
            AssignPortrait(assets, "nina", "serious", "CH_04_nina_cold.png");

            AssignPortrait(assets, "andrei", "neutral", "CH_05_andrei_neutral.png");
            AssignPortrait(assets, "andrei", "angry", "CH_05_andrei_angry.png");
            AssignPortrait(assets, "andrei", "smiling", "CH_05_andrei_smiling.png");
            AssignPortrait(assets, "andrei", "serious", "CH_05_andrei_neutral.png");

            AssignPortrait(assets, "director", "neutral", "CH_06_mark_neutral.png");
            AssignPortrait(assets, "director", "serious", "CH_06_mark_neutral.png");
            AssignPortrait(assets, "director", "smiling", "CH_06_mark_neutral.png");
            AssignPortrait(assets, "director", "angry", "CH_06_mark_angry.png");
            AssignPortrait(assets, "director", "scared", "CH_06_mark_scared.png");

            AssignPortrait(assets, "assistant", "neutral", "CH_07_assistant_neutral.png");
            AssignPortrait(assets, "assistant", "worried", "CH_07_assistant_worried.png");

            AssignPortrait(assets, "detective", "neutral", "CH_08_detective_neutral.png");
            AssignPortrait(assets, "detective", "thoughtful", "CH_08_detective_thoughtful.png");
            AssignPortrait(assets, "detective", "surprised", "CH_08_detective_surprised.png");

            AssignClue(assets, "CL_01", "CL_01_blood_trace.png");
            AssignClue(assets, "CL_02", "CL_02_body.jpeg");
            AssignClue(assets, "CL_03", "CL_03_tea_cup.jpeg");
            AssignClue(assets, "CL_04", "CL_04_empty_mark.jpeg");
            AssignClue(assets, "CL_05", "CL_05_note.png");
            AssignClue(assets, "CL_06", "CL_06_finances.png");
            AssignClue(assets, "CL_07", "CL_07_camera_log.png");
            AssignClue(assets, "CL_08", "CL_08_keys.jpeg");
            AssignClue(assets, "CL_09", "CL_09_statue.jpeg");
            AssignClue(assets, "CL_10", "CL_10_phone.jpeg");
            AssignClue(assets, "CL_11", "CL_11_debt.jpeg");
            AssignClue(assets, "CL_12", "CL_12_mannequin.jpeg");
            AssignClue(assets, "CL_13", "CL_13_script.jpeg");
            AssignClue(assets, "CL_14", "CL_14_call_log.jpeg");
        }

        private static void AssignBackground(GameAssets assets, string id, string fileName)
        {
            assets.SetBackground(id, LoadSprite("Assets/Game/Art/Backgrounds/" + fileName));
        }

        private static void AssignPortrait(GameAssets assets, string characterId, string expression, string fileName)
        {
            Sprite sprite = LoadSprite("Assets/Game/Art/Characters/" + fileName);
            assets.SetPortrait(characterId + "." + expression, sprite);
        }

        private static void AssignClue(GameAssets assets, string id, string fileName)
        {
            assets.SetClueIcon(id, LoadSprite("Assets/Game/Art/Clues/" + fileName));
        }

        private static Sprite LoadSprite(string path)
        {
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                Debug.LogWarning("[BestJam] Missing sprite: " + path);
            }

            return sprite;
        }

        private static void EnsureGameAudio()
        {
            GameAudioLibrary library = AssetDatabase.LoadAssetAtPath<GameAudioLibrary>(GameAudioPath);
            if (library == null)
            {
                library = ScriptableObject.CreateInstance<GameAudioLibrary>();
                AssetDatabase.CreateAsset(library, GameAudioPath);
            }

            library.EnsureEntries(
                GameContent.AllMusicIds,
                GameContent.AllAmbienceIds,
                GameContent.AllSfxIds,
                GameContent.AllVoiceIds);

            for (int i = 0; i < GameContent.AllMusicIds.Length; i++)
            {
                string id = GameContent.AllMusicIds[i];
                library.SetMusic(id, LoadClip("Assets/Game/Audio/Music", id));
            }

            for (int i = 0; i < GameContent.AllAmbienceIds.Length; i++)
            {
                string id = GameContent.AllAmbienceIds[i];
                library.SetAmbience(id, LoadClip("Assets/Game/Audio/Ambience", id));
            }

            for (int i = 0; i < GameContent.AllSfxIds.Length; i++)
            {
                string id = GameContent.AllSfxIds[i];
                library.SetSfx(id, LoadClip("Assets/Game/Audio/Sfx", id));
            }

            for (int i = 0; i < GameContent.AllVoiceIds.Length; i++)
            {
                string id = GameContent.AllVoiceIds[i];
                library.SetVoice(id, LoadClip("Assets/Game/Audio/Voice", id));
            }

            EditorUtility.SetDirty(library);
        }

        private static AudioClip LoadClip(string folder, string id)
        {
            string[] extensions = { ".mp3", ".wav", ".MP3", ".WAV", ".ogg" };
            for (int i = 0; i < extensions.Length; i++)
            {
                AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(folder + "/" + id + extensions[i]);
                if (clip != null)
                {
                    return clip;
                }
            }

            Debug.LogWarning("[BestJam] Missing audio clip: " + folder + "/" + id);
            return null;
        }

        private static void UpdateBootstrapScene()
        {
            if (!File.Exists(BootstrapScenePath))
            {
                return;
            }

            Scene scene = EditorSceneManager.OpenScene(BootstrapScenePath, OpenSceneMode.Single);
            AppUI appUi = Object.FindAnyObjectByType<AppUI>();
            if (appUi != null)
            {
                var serialized = new SerializedObject(appUi);
                SerializedProperty gameTemplate = serialized.FindProperty("gameTemplate");
                if (gameTemplate != null)
                {
                    gameTemplate.objectReferenceValue = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(GameUxmlPath);
                }

                SerializedProperty bodyFont = serialized.FindProperty("pixelFont");
                if (bodyFont != null)
                {
                    bodyFont.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
                }

                SerializedProperty titleFont = serialized.FindProperty("titleFont");
                if (titleFont != null)
                {
                    titleFont.objectReferenceValue = AssetDatabase.LoadAssetAtPath<Font>(TitleFontPath);
                }

                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static PanelSettings EnsurePanelSettings()
        {
            PanelSettings panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (panelSettings != null)
            {
                return panelSettings;
            }

            panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
            panelSettings.name = "Pixel Panel Settings";
            panelSettings.scaleMode = PanelScaleMode.ConstantPixelSize;
            panelSettings.scale = 1f;
            panelSettings.referenceResolution = new Vector2Int(640, 360);
            panelSettings.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panelSettings.match = 0.5f;
            panelSettings.sortingOrder = 0;
            panelSettings.clearColor = false;
            panelSettings.clearDepthStencil = false;
            panelSettings.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);

            AssetDatabase.CreateAsset(panelSettings, PanelSettingsPath);
            EditorUtility.SetDirty(panelSettings);
            return panelSettings;
        }

        private static void CreateBootstrapScene(PanelSettings panelSettings)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateCamera("UI Camera", new Color(0.024f, 0.035f, 0.055f, 1f), new Vector3(0f, 0f, -10f));

            var appObject = new GameObject("App Root");
            var document = appObject.AddComponent<UIDocument>();
            document.panelSettings = panelSettings;
            document.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(AppUxmlPath);
            document.sortingOrder = 100;

            var appUi = appObject.AddComponent<AppUI>();
            var appSettings = appObject.AddComponent<AppSettings>();
            var audioService = appObject.AddComponent<AudioService>();
            var appRoot = appObject.AddComponent<AppRoot>();

            var uiSerialized = new SerializedObject(appUi);
            uiSerialized.FindProperty("mainMenuTemplate").objectReferenceValue = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(MainMenuUxmlPath);
            uiSerialized.FindProperty("pauseTemplate").objectReferenceValue = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(PauseUxmlPath);
            uiSerialized.FindProperty("settingsTemplate").objectReferenceValue = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(SettingsUxmlPath);
            uiSerialized.FindProperty("hudTemplate").objectReferenceValue = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(HudUxmlPath);
            uiSerialized.FindProperty("loadingTemplate").objectReferenceValue = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(LoadingUxmlPath);
            uiSerialized.FindProperty("pixelFont").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
            uiSerialized.FindProperty("titleFont").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Font>(TitleFontPath);
            uiSerialized.FindProperty("referenceHeight").intValue = 1080;
            uiSerialized.FindProperty("maxPixelScale").intValue = 8;
            uiSerialized.ApplyModifiedPropertiesWithoutUndo();

            var rootSerialized = new SerializedObject(appRoot);
            rootSerialized.FindProperty("ui").objectReferenceValue = appUi;
            rootSerialized.FindProperty("settings").objectReferenceValue = appSettings;
            rootSerialized.FindProperty("audioService").objectReferenceValue = audioService;
            rootSerialized.FindProperty("mainMenuSceneName").stringValue = "MainMenu";
            rootSerialized.FindProperty("gameplaySceneName").stringValue = "Gameplay";
            rootSerialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, BootstrapScenePath);
        }

        private static void CreateEmptyCameraScene(string path, string sceneName)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera("Main Camera", new Color(0.024f, 0.035f, 0.055f, 1f), new Vector3(0f, 1f, -10f));
            scene.name = sceneName;
            EditorSceneManager.SaveScene(scene, path);
        }

        private static void CreateGameplayScene()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Camera camera = CreateCamera("Main Camera", new Color(0.024f, 0.035f, 0.055f, 1f), new Vector3(0f, 1f, -10f));
            camera.orthographic = true;
            camera.orthographicSize = 5f;

            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = Color.white;
            light.intensity = 1.2f;
            light.shadows = LightShadows.None;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            EditorSceneManager.SaveScene(scene, GameplayScenePath);
        }

        private static Camera CreateCamera(string name, Color background, Vector3 position)
        {
            var cameraObject = new GameObject(name);
            cameraObject.tag = "MainCamera";

            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = background;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 100f;
            camera.allowHDR = false;
            camera.allowMSAA = false;
            camera.transform.position = position;

            cameraObject.AddComponent<AudioListener>();

            var cameraData = camera.GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing = false;
            cameraData.antialiasing = AntialiasingMode.None;
            cameraData.renderShadows = false;
            cameraData.requiresDepthOption = CameraOverrideOption.Off;
            cameraData.requiresColorOption = CameraOverrideOption.Off;

            return camera;
        }

        private static void ConfigureBuildSettings()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootstrapScenePath, true),
                new EditorBuildSettingsScene(MainMenuScenePath, true),
                new EditorBuildSettingsScene(GameplayScenePath, true)
            };
        }

        private static void OptimizeMobileRendering()
        {
            var mobileAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/Mobile_RPAsset.asset");
            if (mobileAsset != null)
            {
                var serialized = new SerializedObject(mobileAsset);
                SetBool(serialized, "m_SupportsHDR", false);
                SetInt(serialized, "m_MSAA", 1);
                SetFloat(serialized, "m_RenderScale", 0.8f);
                SetInt(serialized, "m_UpscalingFilter", 2); // Nearest-Neighbor
                SetBool(serialized, "m_MainLightShadowsSupported", false);
                SetBool(serialized, "m_AdditionalLightShadowsSupported", false);
                SetBool(serialized, "m_SoftShadowsSupported", false);
                SetInt(serialized, "m_AdditionalLightsRenderingMode", 0); // Disabled
                SetInt(serialized, "m_AdditionalLightsPerObjectLimit", 0);
                SetFloat(serialized, "m_ShadowDistance", 0f);
                SetBool(serialized, "m_UseSRPBatcher", true);

                SerializedProperty volumeProfile = serialized.FindProperty("m_VolumeProfile");
                if (volumeProfile != null)
                {
                    volumeProfile.objectReferenceValue = null;
                }

                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(mobileAsset);
            }

            int previousQuality = QualitySettings.GetQualityLevel();
            QualitySettings.SetQualityLevel(0, false);
            QualitySettings.shadows = UnityEngine.ShadowQuality.Disable;
            QualitySettings.shadowDistance = 0f;
            QualitySettings.antiAliasing = 0;
            QualitySettings.pixelLightCount = 0;
            QualitySettings.vSyncCount = 0;
            QualitySettings.SetQualityLevel(previousQuality, false);
        }

        private static void SetBool(SerializedObject serialized, string name, bool value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null)
            {
                property.boolValue = value;
            }
        }

        private static void SetInt(SerializedObject serialized, string name, int value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null)
            {
                property.intValue = value;
            }
        }

        private static void SetFloat(SerializedObject serialized, string name, float value)
        {
            SerializedProperty property = serialized.FindProperty(name);
            if (property != null)
            {
                property.floatValue = value;
            }
        }

        private static void GeneratePixelTextures()
        {
            CreateNineSlice("Panel.png", new Color32(27, 21, 16, 255), new Color32(107, 88, 68, 255), new Color32(36, 28, 21, 255));
            CreateNineSlice("ButtonNormal.png", new Color32(36, 28, 21, 255), new Color32(107, 88, 68, 255), new Color32(51, 38, 26, 255));
            CreateNineSlice("ButtonHover.png", new Color32(51, 38, 26, 255), new Color32(201, 164, 92, 255), new Color32(74, 56, 37, 255));
            CreateNineSlice("ButtonPressed.png", new Color32(18, 14, 11, 255), new Color32(90, 70, 52, 255), new Color32(31, 24, 18, 255));
            CreateNineSlice("ButtonPrimary.png", new Color32(176, 141, 87, 255), new Color32(227, 192, 122, 255), new Color32(138, 106, 63, 255));
            CreateNineSlice("ButtonPrimaryHover.png", new Color32(201, 164, 92, 255), new Color32(240, 217, 168, 255), new Color32(164, 124, 69, 255));
        }

        private static void CreateNineSlice(string fileName, Color32 fill, Color32 border, Color32 inner)
        {
            const int size = 16;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Color32[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool isBorder = x < 2 || y < 2 || x >= size - 2 || y >= size - 2;
                    bool isInner = !isBorder && (x < 4 || y < 4 || x >= size - 4 || y >= size - 4);
                    pixels[y * size + x] = isBorder ? border : (isInner ? inner : fill);
                }
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, false);

            string assetPath = "Assets/UI/Textures/" + fileName;
            string absolutePath = Path.Combine(Application.dataPath, "UI/Textures", fileName);
            File.WriteAllBytes(absolutePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
            {
                return;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = new Vector4(4f, 4f, 4f, 4f);
            importer.spritePixelsPerUnit = 100f;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }
    }
}
