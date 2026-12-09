using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace BestJam.UI
{
    public sealed class SettingsScreen : UIScreen
    {
        public event Action BackRequested;

        private readonly AppSettings settings;
        private readonly Button backButton;
        private readonly SliderInt masterSlider;
        private readonly SliderInt musicSlider;
        private readonly SliderInt sfxSlider;
        private readonly SliderInt renderScaleSlider;
        private readonly Toggle fullscreenToggle;
        private readonly Toggle vsyncToggle;
        private bool refreshing;

        public SettingsScreen(VisualTreeAsset template, AppSettings appSettings) : base(template)
        {
            settings = appSettings;

            backButton = Root.Q<Button>("settings-back-button");
            masterSlider = Root.Q<SliderInt>("master-volume");
            musicSlider = Root.Q<SliderInt>("music-volume");
            sfxSlider = Root.Q<SliderInt>("sfx-volume");
            renderScaleSlider = Root.Q<SliderInt>("render-scale");
            fullscreenToggle = Root.Q<Toggle>("fullscreen-toggle");
            vsyncToggle = Root.Q<Toggle>("vsync-toggle");

            Bind(Root, "settings-back-button", () => BackRequested?.Invoke());

            if (masterSlider != null)
            {
                masterSlider.RegisterValueChangedCallback(evt =>
                {
                    if (!refreshing)
                    {
                        settings.SetMasterVolume(evt.newValue / 100f);
                    }
                });
            }

            if (musicSlider != null)
            {
                musicSlider.RegisterValueChangedCallback(evt =>
                {
                    if (!refreshing)
                    {
                        settings.SetMusicVolume(evt.newValue / 100f);
                    }
                });
            }

            if (sfxSlider != null)
            {
                sfxSlider.RegisterValueChangedCallback(evt =>
                {
                    if (!refreshing)
                    {
                        settings.SetSfxVolume(evt.newValue / 100f);
                        AudioService.Instance?.PlayUiClick();
                    }
                });
            }

            if (renderScaleSlider != null)
            {
                renderScaleSlider.RegisterValueChangedCallback(evt =>
                {
                    if (!refreshing)
                    {
                        settings.SetRenderScale(evt.newValue / 100f);
                    }
                });
            }

            if (fullscreenToggle != null)
            {
                fullscreenToggle.RegisterValueChangedCallback(evt =>
                {
                    if (!refreshing)
                    {
                        settings.SetFullscreen(evt.newValue);
                    }
                });
            }

            if (vsyncToggle != null)
            {
                vsyncToggle.RegisterValueChangedCallback(evt =>
                {
                    if (!refreshing)
                    {
                        settings.SetVSync(evt.newValue);
                    }
                });
            }
        }

        public override VisualElement DefaultFocus => backButton;

        public override void Show()
        {
            Refresh();
            base.Show();
        }

        private void Refresh()
        {
            refreshing = true;

            masterSlider?.SetValueWithoutNotify(Mathf.RoundToInt(settings.MasterVolume * 100f));
            musicSlider?.SetValueWithoutNotify(Mathf.RoundToInt(settings.MusicVolume * 100f));
            sfxSlider?.SetValueWithoutNotify(Mathf.RoundToInt(settings.SfxVolume * 100f));
            renderScaleSlider?.SetValueWithoutNotify(Mathf.RoundToInt(settings.RenderScale * 100f));
            fullscreenToggle?.SetValueWithoutNotify(settings.Fullscreen);
            vsyncToggle?.SetValueWithoutNotify(settings.VSync);

            if (fullscreenToggle != null)
            {
                fullscreenToggle.SetEnabled(!Application.isMobilePlatform &&
                                            Application.platform != RuntimePlatform.WebGLPlayer);
            }

            refreshing = false;
        }
    }
}
