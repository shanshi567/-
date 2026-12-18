using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Item Loot Stats", menuName = "PLAYER TWO/ARPG Project/Item/Item Loot Stats")]
    public class ItemLootStats : ScriptableObject
    {
        [Header("战利品设置")]
        [Range(0, 1)]
        public float lootChance = 0.5f;

        public int loopCount;

        [Header("位置设置")]
        public bool randomPosition;

        public float randomPositionMaxRadius = 3f;

        public float randomPositionMinRadius = 1.5f;

        [Header("属性设置")]
        public bool generateAttributes = true;

        public int minAttributes;

        public int maxAttributes;

        [Space(10)]
        public Item[] items;

        [Header("金钱设置")]
        [Range(0, 1)]
        public float moneyChance = 0.5f;

        public int minMoneyAmount = 500;

        public int maxMoneyAmount = 2500;
    }
}
