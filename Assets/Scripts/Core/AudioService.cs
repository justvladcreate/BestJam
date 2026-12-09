using System.Collections;
using UnityEngine;

namespace BestJam
{
    /// <summary>
    /// Tiny persistent audio service with separate music / SFX buses.
    /// Replace the AudioSources with an AudioMixer if a project needs more buses.
    /// </summary>
    public sealed class AudioService : MonoBehaviour
    {
        public static AudioService Instance { get; private set; }

        [SerializeField] private AudioClip uiClickClip;

        private AudioSource musicSource;
        private AudioSource ambienceSource;
        private AudioSource sfxSource;
        private AudioSource voiceSource;
        private AppSettings settings;
        private Coroutine musicFade;
        private float musicTargetVolume = 1f;

        public void Initialize(AppSettings appSettings)
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            settings = appSettings;

            musicSource = CreateSource("Music", true);
            ambienceSource = CreateSource("Ambience", true);
            sfxSource = CreateSource("SFX", false);
            voiceSource = CreateSource("Voice", false);

            settings.Changed += ApplyVolumes;
            ApplyVolumes();
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (musicSource == null || clip == null)
            {
                return;
            }

            if (musicSource.clip == clip && musicSource.isPlaying)
            {
                return;
            }

            if (musicFade != null)
            {
                StopCoroutine(musicFade);
            }

            musicFade = StartCoroutine(FadeMusic(clip, loop));
        }

        public void StopMusic()
        {
            if (musicFade != null)
            {
                StopCoroutine(musicFade);
                musicFade = null;
            }

            if (musicSource != null)
            {
                musicSource.Stop();
                musicSource.clip = null;
            }
        }

        public void PlayAmbience(AudioClip clip)
        {
            if (ambienceSource == null || clip == null || settings == null)
            {
                return;
            }

            if (ambienceSource.clip == clip && ambienceSource.isPlaying)
            {
                return;
            }

            ambienceSource.clip = clip;
            ambienceSource.loop = true;
            ambienceSource.volume = settings.SfxVolume * 0.55f;
            ambienceSource.Play();
        }

        public void StopAmbience()
        {
            if (ambienceSource != null)
            {
                ambienceSource.Stop();
                ambienceSource.clip = null;
            }
        }

        public void PlayVoice(AudioClip clip)
        {
            if (voiceSource == null || clip == null || settings == null)
            {
                return;
            }

            voiceSource.PlayOneShot(clip, Mathf.Clamp01(settings.SfxVolume));
        }

        public void StopAll()
        {
            StopMusic();
            StopAmbience();

            if (sfxSource != null) sfxSource.Stop();
            if (voiceSource != null) voiceSource.Stop();
        }

        private IEnumerator FadeMusic(AudioClip clip, bool loop)
        {
            float startVolume = musicSource.volume;
            float fadeOutDuration = musicSource.isPlaying ? 0.35f : 0f;

            for (float t = 0f; t < fadeOutDuration; t += Time.unscaledDeltaTime)
            {
                musicSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeOutDuration);
                yield return null;
            }

            musicSource.Stop();
            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.volume = 0f;
            musicSource.Play();

            musicTargetVolume = settings != null ? settings.MusicVolume : 1f;
            for (float t = 0f; t < 0.65f; t += Time.unscaledDeltaTime)
            {
                musicSource.volume = Mathf.Lerp(0f, musicTargetVolume, t / 0.65f);
                yield return null;
            }

            musicSource.volume = musicTargetVolume;
            musicFade = null;
        }

        public void PlaySfx(AudioClip clip, float volumeScale = 1f)
        {
            if (sfxSource == null || clip == null || settings == null)
            {
                return;
            }

            sfxSource.PlayOneShot(clip, Mathf.Clamp01(settings.SfxVolume * volumeScale));
        }

        public void PlayUiClick()
        {
            PlaySfx(uiClickClip, 0.8f);
        }

        private AudioSource CreateSource(string sourceName, bool loop)
        {
            var sourceObject = new GameObject(sourceName);
            sourceObject.transform.SetParent(transform, false);
            var source = sourceObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }

        private void ApplyVolumes()
        {
            if (settings == null)
            {
                return;
            }

            musicTargetVolume = settings.MusicVolume;

            if (musicSource != null && musicFade == null)
            {
                musicSource.volume = musicTargetVolume;
            }

            if (ambienceSource != null)
            {
                ambienceSource.volume = settings.SfxVolume * 0.55f;
            }

            // Master volume is applied through AudioListener.volume.
            // SFX/voice volume is applied per shot in PlaySfx/PlayVoice.
        }

        private void OnDestroy()
        {
            if (settings != null)
            {
                settings.Changed -= ApplyVolumes;
            }

            if (Instance == this)
            {
                Instance = null;
            }
        }
    }
}
