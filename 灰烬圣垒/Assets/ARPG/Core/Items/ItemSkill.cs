using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Skill", menuName = "PLAYER TWO/ARPG Project/Item/Skill")]
    public class ItemSkill : Item
    {
        [Header("技能书设置")]
        public Skill skill;

        public int requiredLevel;

        public int requiredStrength;

        public int requiredEnergy;
    }
}
