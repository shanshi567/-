using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Game/Game Pause")]
    public class GamePause : Singleton<GamePause>
    {
        public bool isPaused => Time.timeScale == 0;

        public virtual void Pause(bool value) => Time.timeScale = value ? 0 : 1;


       
    }
}
