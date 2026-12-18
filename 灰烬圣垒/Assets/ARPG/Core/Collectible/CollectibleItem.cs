using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Collectible/Collectible Item")]
    public class CollectibleItem : Collectible
    {
        [Header("音频设置")]
        public AudioClip dropRegularClip;

        public AudioClip dropArmorClip;

        public AudioClip dropWeaponClip;

        public AudioClip collectRegularClip;

        public AudioClip collectArmorClip;

        public AudioClip collectWeaponClip;

        public ItemInstance item { get; protected set; }

        protected GameAudio m_audio => GameAudio.instance;

        public virtual void SetItem(ItemInstance item)
        {
            this.item = item;

            var position = transform.position + item.data.dropPosition;
            var rotation = Quaternion.Euler(item.data.dropRotation);

            Instantiate(this.item.data.prefab, position, rotation, transform);
            PlayClip(dropRegularClip, dropArmorClip, dropWeaponClip);
        }

        public override string GetName() => item.data.name;

        protected override bool TryCollect(Inventory inventory)
        {
            if (inventory.TryAddItem(item))
            {
                PlayClip(collectRegularClip, collectArmorClip, collectWeaponClip);
                return true;
            }

            m_audio.PlayDeniedSound();
            return false;
        }

        protected virtual void PlayClip(AudioClip regular, AudioClip armor, AudioClip weapon)
        {
            if (item.IsArmor())
                m_audio.PlayEffect(armor);
            else if (item.IsWeapon())
                m_audio.PlayEffect(weapon);
            else
                m_audio.PlayEffect(regular);
        }
    }
}
