using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Character", menuName = "PLAYER TWO/ARPG Project/Character/Character")]
    public class Character : ScriptableObject
    {
        [Header("常规设置")]
        public Entity entity;

        public string initialScene;

        [Header("初始属性")]
        public int level = 1;

        public int strength = 25;

        public int dexterity = 15;

        public int vitality = 15;

        public int energy = 10;

        [Header("初始装备")]
        public CharacterItem rightHand;

        public CharacterItem leftHand;

        public CharacterItem helm;

        public CharacterItem chest;

        public CharacterItem pants;

        public CharacterItem gloves;

        public CharacterItem boots;

        [Header("初始消耗品")]
        public int maxConsumableSlots = 4;

        public ItemConsumable[] initialConsumables;

        [Header("初始背包")]
        public int initialMoney;

        public CharacterInventoryItem[] inventory;

        [Header("初始技能")]
        public Skill[] availableSkills;

        public Skill[] equippedSkills;
    }
}
