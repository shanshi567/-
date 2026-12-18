using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    public class Item : ScriptableObject
    {
        [Header("物品设置")]
        public GameObject prefab;

        public int price;

        [Header("掉落设置")]
        public Vector3 dropPosition;

        public Vector3 dropRotation = new Vector3(-90, 0, 45);

        [Header("背包设置")]
        public Sprite image;

        public int rows = 1;

        public int columns = 1;

        public bool canStack;

        public int stackCapacity;

        public virtual GameObject Instantiate(Transform slot)
        {
            return Instantiate(prefab, slot);
        }
    }
}
