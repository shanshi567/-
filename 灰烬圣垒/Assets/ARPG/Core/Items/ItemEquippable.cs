using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    public abstract class ItemEquippable : Item
    {
        [Header("装备设置")]
        public int maxDurability;

        public int requiredLevel;

        public int requiredStrength;

        public int requiredDexterity;
    }
}
