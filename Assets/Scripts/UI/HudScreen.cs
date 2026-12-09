using System;
using UnityEngine.UIElements;

namespace BestJam.UI
{
    public sealed class HudScreen : UIScreen
    {
        public event Action PauseRequested;

        public HudScreen(VisualTreeAsset template) : base(template)
        {
            Bind(Root, "hud-pause-button", () => PauseRequested?.Invoke());
        }

        // The HUD must never steal gamepad focus from the gameplay.
        public override VisualElement DefaultFocus => null;
    }
}
