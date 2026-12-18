using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Game/Game Audio")]
    public class GameAudio : Singleton<GameAudio>
    {
        [Header("音频设置")]
        [Range(0, 1f)]
        public float initialMusicVolume = 0.5f;

        [Range(0, 1f)]
        public float initialEffectsVolume = 0.5f;

        [Range(0, 1f)]
        public float initialUiEffectsVolume = 0.5f;

        [Header("通用音效")]
        public AudioClip deniedClip;

        protected AudioSource m_musicSource;
        protected AudioSource m_effectsSource;
        protected AudioSource m_uiEffectsSource;

        public AudioSource musicSource
        {
            get
            {
                if (!m_musicSource)
                    InitializeMusicSource();

                return m_musicSource;
            }
        }

        public AudioSource effectsSource
        {
            get
            {
                if (!m_effectsSource)
                    InitializeEffectsSource();

                return m_effectsSource;
            }
        }

        public AudioSource uiEffectsSource
        {
            get
            {
                if (!m_uiEffectsSource)
                    InitializeUIEffectsSource();

                return m_uiEffectsSource;
            }
        }

        protected virtual void InitializeMusicSource()
        {
            if (m_musicSource)
                return;

            m_musicSource = gameObject.AddComponent<AudioSource>();
            m_musicSource.loop = true;
            m_musicSource.volume = initialMusicVolume;
        }

        protected virtual void InitializeEffectsSource()
        {
            if (m_effectsSource)
                return;

            m_effectsSource = gameObject.AddComponent<AudioSource>();
            m_effectsSource.volume = initialEffectsVolume;
        }

        protected virtual void InitializeUIEffectsSource()
        {
            if (m_uiEffectsSource)
                return;

            m_uiEffectsSource = gameObject.AddComponent<AudioSource>();
            m_uiEffectsSource.volume = initialUiEffectsVolume;
        }

        public virtual float GetMusicVolume() => musicSource.volume;

        public virtual float GetEffectsVolume() => effectsSource.volume;

        public virtual float GetUIEffectsVolume() => uiEffectsSource.volume;

        public virtual void SetMusicVolume(float value) => musicSource.volume = value;

        public virtual void SetEffectsVolume(float value) => effectsSource.volume = value;

        public virtual void SetUIEffectsVolume(float value) => uiEffectsSource.volume = value;

        public virtual void PlayMusic(AudioClip clip)
        {
            if (clip == null) return;

            musicSource.clip = clip;
            musicSource.Play();
        }

        public virtual void StopMusic() => musicSource.Stop();

        public virtual void PlayEffect(AudioClip clip)
        {
            if (clip == null) return;

            effectsSource.PlayOneShot(clip);
        }

        public virtual void PlayUiEffect(AudioClip clip)
        {
            if (clip == null) return;

            uiEffectsSource.Stop();
            uiEffectsSource.PlayOneShot(clip);
        }

        public virtual void PlayDeniedSound() => PlayEffect(deniedClip);

        protected override void Initialize()
        {
            InitializeMusicSource();
            InitializeEffectsSource();
            InitializeUIEffectsSource();
        }
    }
}
