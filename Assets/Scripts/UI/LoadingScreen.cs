using UnityEngine;
using UnityEngine.UIElements;

namespace BestJam.UI
{
    public sealed class LoadingScreen : UIScreen
    {
        private readonly VisualElement fill;
        private readonly Label percent;

        public LoadingScreen(VisualTreeAsset template) : base(template)
        {
            fill = Root.Q<VisualElement>("loading-fill");
            percent = Root.Q<Label>("loading-percent");
        }

        public void SetProgress(float value)
        {
            float progress = Mathf.Clamp01(value);
            if (fill != null)
            {
                fill.style.width = Length.Percent(progress * 100f);
            }

            if (percent != null)
            {
                percent.text = Mathf.RoundToInt(progress * 100f) + "%";
            }
        }

        public override VisualElement DefaultFocus => null;
    }
}
