using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Collectible/Collectible Money")]
    public class CollectibleMoney : Collectible
    {
        [Header("音频设置")]
        public AudioClip dropClip;

        public AudioClip collectClip;

        public int amount { get; set; }

        protected GameAudio m_audio => GameAudio.instance;

        public override string GetName() => amount.ToString();

        protected override bool TryCollect(Inventory inventory)
        {
            inventory.money += amount;
            m_audio.PlayEffect(collectClip);
            return true;
        }

        protected virtual void OnEnable() => m_audio.PlayEffect(dropClip);
    }
}
