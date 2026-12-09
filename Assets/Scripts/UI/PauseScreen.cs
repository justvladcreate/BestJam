using System;
using UnityEngine.UIElements;

namespace BestJam.UI
{
    public sealed class PauseScreen : UIScreen
    {
        public event Action ResumeRequested;
        public event Action SettingsRequested;
        public event Action MainMenuRequested;
        public event Action QuitRequested;

        private readonly Button resumeButton;

        public PauseScreen(VisualTreeAsset template) : base(template)
        {
            resumeButton = Root.Q<Button>("resume-button");
            Bind(Root, "resume-button", () => ResumeRequested?.Invoke());
            Bind(Root, "pause-settings-button", () => SettingsRequested?.Invoke());
            Bind(Root, "main-menu-button", () => MainMenuRequested?.Invoke());
            Bind(Root, "pause-quit-button", () => QuitRequested?.Invoke());
        }

        public override VisualElement DefaultFocus => resumeButton;
    }
}
