using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace BestJam.UI
{
    /// <summary>
    /// A screen is a plain C# wrapper around an instantiated UXML template.
    /// No GameObject, no MonoBehaviour, no per-frame Update.
    /// </summary>
    public abstract class UIScreen
    {
        public VisualElement Root { get; }
        public bool IsVisible { get; private set; }

        protected UIScreen(VisualTreeAsset template)
        {
            if (template == null)
            {
                Debug.LogError($"[UI] Missing UXML template for {GetType().Name}.");
                Root = new VisualElement();
            }
            else
            {
                Root = template.Instantiate();
            }

            Root.style.display = DisplayStyle.None;
            Root.style.position = Position.Absolute;
            Root.style.left = 0;
            Root.style.top = 0;
            Root.style.width = Length.Percent(100);
            Root.style.height = Length.Percent(100);
        }

        public virtual void Show()
        {
            Root.style.display = DisplayStyle.Flex;
            IsVisible = true;
            FocusDefault();
        }

        public virtual void Hide()
        {
            Root.style.display = DisplayStyle.None;
            IsVisible = false;
        }

        public virtual VisualElement DefaultFocus => null;

        public void FocusDefault()
        {
            var target = DefaultFocus;
            if (target != null && target.panel != null)
            {
                target.Focus();
            }
        }

        protected static void Bind(VisualElement root, string elementName, Action action)
        {
            var button = root.Q<Button>(elementName);
            if (button != null && action != null)
            {
                button.clicked += action;
            }
        }
    }
}
