using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Fountain")]
    public class Fountain : Interactive
    {
        [Header("泉水设置")]
        public bool resetHealth;

        public bool resetMana;

        public GameObject content;

        protected bool m_canUse = true;

        protected override void OnInteract(object other)
        {
            if (!(other is Entity) || !m_canUse) return;

            if (resetHealth)
                (other as Entity).stats.ResetHealth();

            if (resetMana)
                (other as Entity).stats.ResetMana();

            m_canUse = false;
            content.SetActive(false);
        }
    }
}
