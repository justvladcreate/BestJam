using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace BestJam
{
    /// <summary>
    /// Small, PlayerPrefs-backed settings container.
    /// Keep it free of UI references so it can be used from any scene.
    /// </summary>
    public sealed class AppSettings : MonoBehaviour
    {
        private const string Prefix = "bestjam.settings.";

        private const string MasterKey = Prefix + "master";
        private const string MusicKey = Prefix + "music";
        private const string SfxKey = Prefix + "sfx";
        private const string FullscreenKey = Prefix + "fullscreen";
        private const string VSyncKey = Prefix + "vsync";
        private const string RenderScaleKey = Prefix + "renderScale";

        [Header("Defaults")]
        [SerializeField, Range(0f, 1f)] private float defaultMasterVolume = 0.8f;
        [SerializeField, Range(0f, 1f)] private float defaultMusicVolume = 0.7f;
        [SerializeField, Range(0f, 1f)] private float defaultSfxVolume = 0.9f;
        [SerializeField] private bool defaultFullscreen = false;
        [SerializeField] private bool defaultVSync = true;
        [SerializeField, Range(0.5f, 1f)] private float defaultDesktopRenderScale = 1f;
        [SerializeField, Range(0.5f, 1f)] private float defaultMobileRenderScale = 0.8f;

        public event Action Changed;

        public float MasterVolume { get; private set; }
        public float MusicVolume { get; private set; }
        public float SfxVolume { get; private set; }
        public bool Fullscreen { get; private set; }
        public bool VSync { get; private set; }
        public float RenderScale { get; private set; }
        public bool IsLoaded { get; private set; }

        private UniversalRenderPipelineAsset urpAsset;

        public void Load()
        {
            if (IsLoaded)
            {
                return;
            }

            MasterVolume = PlayerPrefs.GetFloat(MasterKey, defaultMasterVolume);
            MusicVolume = PlayerPrefs.GetFloat(MusicKey, defaultMusicVolume);
            SfxVolume = PlayerPrefs.GetFloat(SfxKey, defaultSfxVolume);
            Fullscreen = PlayerPrefs.GetInt(FullscreenKey, defaultFullscreen ? 1 : 0) == 1;
            VSync = PlayerPrefs.GetInt(VSyncKey, defaultVSync ? 1 : 0) == 1;

            float defaultScale = Application.isMobilePlatform
                ? defaultMobileRenderScale
                : defaultDesktopRenderScale;
            RenderScale = PlayerPrefs.GetFloat(RenderScaleKey, defaultScale);

            urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            IsLoaded = true;
            Apply();
        }

        public void Save()
        {
            PlayerPrefs.SetFloat(MasterKey, MasterVolume);
            PlayerPrefs.SetFloat(MusicKey, MusicVolume);
            PlayerPrefs.SetFloat(SfxKey, SfxVolume);
            PlayerPrefs.SetInt(FullscreenKey, Fullscreen ? 1 : 0);
            PlayerPrefs.SetInt(VSyncKey, VSync ? 1 : 0);
            PlayerPrefs.SetFloat(RenderScaleKey, RenderScale);
            PlayerPrefs.Save();
        }

        public void SetMasterVolume(float value)
        {
            MasterVolume = Mathf.Clamp01(value);
            AudioListener.volume = MasterVolume;
            PlayerPrefs.SetFloat(MasterKey, MasterVolume);
            Changed?.Invoke();
        }

        public void SetMusicVolume(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(MusicKey, MusicVolume);
            Changed?.Invoke();
        }

        public void SetSfxVolume(float value)
        {
            SfxVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(SfxKey, SfxVolume);
            Changed?.Invoke();
        }

        public void SetFullscreen(bool value)
        {
            Fullscreen = value;
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            ApplyDisplay();
            Changed?.Invoke();
        }

        public void SetVSync(bool value)
        {
            VSync = value;
            PlayerPrefs.SetInt(VSyncKey, value ? 1 : 0);
            ApplyVSync();
            Changed?.Invoke();
        }

        public void SetRenderScale(float value)
        {
            RenderScale = Mathf.Clamp(value, 0.5f, 1f);
            PlayerPrefs.SetFloat(RenderScaleKey, RenderScale);
            ApplyRenderScale();
            Changed?.Invoke();
        }

        private void Apply()
        {
            AudioListener.volume = MasterVolume;
            ApplyDisplay();
            ApplyVSync();
            ApplyRenderScale();

            if (Application.isMobilePlatform)
            {
                // A stable 60 is usually smoother than an uncapped, thermally throttled frame rate.
                Application.targetFrameRate = 60;
                Screen.sleepTimeout = SleepTimeout.NeverSleep;
            }
        }

        private void ApplyDisplay()
        {
            if (Application.isMobilePlatform || Application.platform == RuntimePlatform.WebGLPlayer)
            {
                // Mobile fullscreen is controlled by Player Settings / the OS.
                // WebGL fullscreen is controlled by the browser.
                return;
            }

            Screen.fullScreenMode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            Screen.fullScreen = Fullscreen;
        }

        private void ApplyVSync()
        {
            QualitySettings.vSyncCount = VSync ? 1 : 0;
        }

        private void ApplyRenderScale()
        {
            if (urpAsset == null)
            {
                urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            }

            if (urpAsset != null)
            {
                urpAsset.renderScale = RenderScale;
            }
        }
    }
}
