using System;
using System.Collections.Generic;
using UnityEngine;

namespace BestJam.Game
{
    [CreateAssetMenu(menuName = "BestJam/Game Audio", fileName = "GameAudioLibrary")]
    public sealed class GameAudioLibrary : ScriptableObject
    {
        [Serializable]
        public sealed class ClipEntry
        {
            public string Id;
            public AudioClip Clip;
        }

        [SerializeField] private List<ClipEntry> music = new List<ClipEntry>();
        [SerializeField] private List<ClipEntry> ambience = new List<ClipEntry>();
        [SerializeField] private List<ClipEntry> sfx = new List<ClipEntry>();
        [SerializeField] private List<ClipEntry> voice = new List<ClipEntry>();

        public AudioClip GetMusic(string id) => Find(music, id);
        public AudioClip GetAmbience(string id) => Find(ambience, id);
        public AudioClip GetSfx(string id) => Find(sfx, id);
        public AudioClip GetVoice(string id) => Find(voice, id);

        public void EnsureEntries(
            IReadOnlyList<string> musicIds,
            IReadOnlyList<string> ambienceIds,
            IReadOnlyList<string> sfxIds,
            IReadOnlyList<string> voiceIds)
        {
            Ensure(music, musicIds);
            Ensure(ambience, ambienceIds);
            Ensure(sfx, sfxIds);
            Ensure(voice, voiceIds);
        }

        public void SetMusic(string id, AudioClip clip) => Set(music, id, clip);
        public void SetAmbience(string id, AudioClip clip) => Set(ambience, id, clip);
        public void SetSfx(string id, AudioClip clip) => Set(sfx, id, clip);
        public void SetVoice(string id, AudioClip clip) => Set(voice, id, clip);

        private static AudioClip Find(List<ClipEntry> entries, string id)
        {
            if (entries == null || string.IsNullOrEmpty(id))
            {
                return null;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i] != null && entries[i].Id == id)
                {
                    return entries[i].Clip;
                }
            }

            return null;
        }

        private static void Ensure(List<ClipEntry> entries, IReadOnlyList<string> ids)
        {
            if (ids == null)
            {
                return;
            }

            for (int i = 0; i < ids.Count; i++)
            {
                bool exists = false;
                for (int j = 0; j < entries.Count; j++)
                {
                    if (entries[j] != null && entries[j].Id == ids[i])
                    {
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    entries.Add(new ClipEntry { Id = ids[i], Clip = null });
                }
            }
        }

        private static void Set(List<ClipEntry> entries, string id, AudioClip clip)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i] != null && entries[i].Id == id)
                {
                    entries[i].Clip = clip;
                    return;
                }
            }

            entries.Add(new ClipEntry { Id = id, Clip = clip });
        }
    }
}
