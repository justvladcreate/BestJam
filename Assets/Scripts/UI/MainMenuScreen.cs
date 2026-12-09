using System;
using UnityEngine.UIElements;

namespace BestJam.UI
{
    public sealed class MainMenuScreen : UIScreen
    {
        public event Action PlayRequested;
        public event Action SettingsRequested;
        public event Action QuitRequested;

        private readonly Button playButton;
        private readonly Image background;

        public MainMenuScreen(VisualTreeAsset template) : base(template)
        {
            playButton = Root.Q<Button>("play-button");
            background = Root.Q<Image>("menu-background");
            Bind(Root, "play-button", () => PlayRequested?.Invoke());
            Bind(Root, "settings-button", () => SettingsRequested?.Invoke());
            Bind(Root, "quit-button", () => QuitRequested?.Invoke());
        }

        public override VisualElement DefaultFocus => playButton;

        public void SetBackground(UnityEngine.Sprite sprite)
        {
            if (background == null)
            {
                return;
            }

            background.sprite = sprite;
            background.scaleMode = UnityEngine.ScaleMode.ScaleAndCrop;
            background.style.display = sprite != null
                ? DisplayStyle.Flex
                : DisplayStyle.None;
        }
    }
}
