using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Game/Level Audio")]
    public class LevelAudio : MonoBehaviour
    {
        public AudioClip theme;

        protected GameAudio m_audio => GameAudio.instance;

        protected virtual void Start() => m_audio.PlayMusic(theme);
        protected virtual void OnDisable() => GameAudio.instance?.StopMusic();
    }
}
