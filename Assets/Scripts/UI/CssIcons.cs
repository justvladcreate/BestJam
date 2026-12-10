using UnityEngine.UIElements;

namespace BestJam.UI
{
    /// <summary>
    /// Builds pure-CSS UI icons from nested VisualElements.
    /// No PNG/SVG assets are required.
    /// </summary>
    public static class CssIcons
    {
        public static VisualElement Create(string iconId, bool small = false)
        {
            var root = new VisualElement();
            root.AddToClassList("css-icon");
            root.AddToClassList("css-icon--" + iconId);

            if (small)
            {
                root.AddToClassList("css-icon--small");
            }

            switch (iconId)
            {
                case "journal":
                    Add(root, "part-book");
                    Add(root, "part-spine");
                    break;
                case "inspect":
                    Add(root, "part-lens");
                    Add(root, "part-handle");
                    break;
                case "people":
                    Add(root, "part-head");
                    Add(root, "part-body");
                    break;
                case "pause":
                    AddBar(root);
                    AddBar(root);
                    break;
                case "verdict":
                    Add(root, "part-head");
                    Add(root, "part-handle");
                    break;
                case "clue":
                    Add(root, "part-page");
                    Add(root, "part-lens");
                    Add(root, "part-handle");
                    break;
                case "close":
                    Add(root, "part-line-a");
                    Add(root, "part-line-b");
                    break;
                case "sound":
                    Add(root, "part-box");
                    Add(root, "part-wave1");
                    Add(root, "part-wave2");
                    break;
                case "settings":
                    Add(root, "part-ring");
                    Add(root, "part-tooth-top");
                    Add(root, "part-tooth-bottom");
                    Add(root, "part-tooth-left");
                    Add(root, "part-tooth-right");
                    Add(root, "part-tooth-diag-a");
                    Add(root, "part-tooth-diag-b");
                    Add(root, "part-tooth-diag-c");
                    Add(root, "part-tooth-diag-d");
                    break;
                case "script":
                    Add(root, "part-page");
                    Add(root, "part-fold");
                    break;
                case "check":
                    Add(root, "part-check-a");
                    Add(root, "part-check-b");
                    break;
                case "back":
                    Add(root, "part-chevron-a");
                    Add(root, "part-chevron-b");
                    break;
            }

            return root;
        }

        private static void Add(VisualElement root, string partClass)
        {
            var part = new VisualElement();
            part.AddToClassList("part");
            part.AddToClassList(partClass);
            root.Add(part);
        }

        private static void AddBar(VisualElement root)
        {
            var bar = new VisualElement();
            bar.AddToClassList("part-bar");
            root.Add(bar);
        }
    }
}
