using System;
using System.Collections.Generic;
using UnityEngine;

namespace BestJam.Game
{
    [CreateAssetMenu(menuName = "BestJam/Game Assets", fileName = "GameAssets")]
    public sealed class GameAssets : ScriptableObject
    {
        [Serializable]
        public sealed class SpriteEntry
        {
            public string Id;
            public Sprite Sprite;
        }

        [Header("Backgrounds (BG_01 ... BG_09)")]
        [SerializeField] private List<SpriteEntry> backgrounds = new List<SpriteEntry>();

        [Header("Portraits (character.expression, e.g. nina.neutral)")]
        [SerializeField] private List<SpriteEntry> portraits = new List<SpriteEntry>();

        [Header("Clue icons (CL_01 ... CL_10)")]
        [SerializeField] private List<SpriteEntry> clueIcons = new List<SpriteEntry>();

        [Header("Optional UI sprites (UI_01 ... UI_10)")]
        [SerializeField] private List<SpriteEntry> uiSprites = new List<SpriteEntry>();

        public Sprite GetBackground(string id)
        {
            return Find(backgrounds, id);
        }

        public Sprite GetPortrait(string characterId, string expression)
        {
            string key = string.IsNullOrEmpty(expression) ? characterId : characterId + "." + expression;
            Sprite sprite = Find(portraits, key);
            if (sprite == null && !string.IsNullOrEmpty(characterId) && expression != "neutral")
            {
                sprite = Find(portraits, characterId + ".neutral");
            }

            return sprite;
        }

        public Sprite GetClueIcon(string clueId)
        {
            return Find(clueIcons, clueId);
        }

        public Sprite GetUi(string id)
        {
            return Find(uiSprites, id);
        }

        public void SetBackground(string id, Sprite sprite) => Set(backgrounds, id, sprite);
        public void SetPortrait(string id, Sprite sprite) => Set(portraits, id, sprite);
        public void SetClueIcon(string id, Sprite sprite) => Set(clueIcons, id, sprite);
        public void SetUi(string id, Sprite sprite) => Set(uiSprites, id, sprite);

        public void EnsureEntries(
            IReadOnlyList<string> backgroundIds,
            IReadOnlyList<string> portraitIds,
            IReadOnlyList<string> clueIds,
            IReadOnlyList<string> uiIds)
        {
            Ensure(backgrounds, backgroundIds);
            Ensure(portraits, portraitIds);
            Ensure(clueIcons, clueIds);
            Ensure(uiSprites, uiIds);
        }

        private static Sprite Find(List<SpriteEntry> entries, string id)
        {
            if (entries == null || string.IsNullOrEmpty(id))
            {
                return null;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i] != null && entries[i].Id == id)
                {
                    return entries[i].Sprite;
                }
            }

            return null;
        }

        private static void Set(List<SpriteEntry> entries, string id, Sprite sprite)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i] != null && entries[i].Id == id)
                {
                    entries[i].Sprite = sprite;
                    return;
                }
            }

            entries.Add(new SpriteEntry { Id = id, Sprite = sprite });
        }

        private static void Ensure(List<SpriteEntry> entries, IReadOnlyList<string> ids)
        {
            if (ids == null)
            {
                return;
            }

            for (int i = 0; i < ids.Count; i++)
            {
                string id = ids[i];
                bool exists = false;

                for (int j = 0; j < entries.Count; j++)
                {
                    if (entries[j] != null && entries[j].Id == id)
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    entries.Add(new SpriteEntry { Id = id, Sprite = null });
                }
            }
        }
    }
}
