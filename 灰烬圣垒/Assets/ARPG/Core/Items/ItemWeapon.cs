using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    public abstract class ItemWeapon : ItemEquippable
    {
        [Header("武器设置")]
        public int minDamage;

        public int maxDamage;

        public int attackSpeed;

        public AudioClip[] attackClips;

        [Header("连招设置")]
        public int maxCombos = 3;

        public float timeToStopCombo = 1f;

        public float nextComboDelay = 0.1f;

        public virtual int GetDamage() => Random.Range(minDamage, maxDamage);
    }
}
