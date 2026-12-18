using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Shield", menuName = "PLAYER TWO/ARPG Project/Item/Shield")]
    public class ItemShield : ItemEquippable
    {
        [Header("盾牌设置")]
        public int defense;

        public int chanceToBlock;

        [Header("变换设置")]
        public Vector3 armPosition;

        public Vector3 armRotation;

        public override GameObject Instantiate(Transform slot)
        {
            var instance = Instantiate(prefab, slot);
            instance.transform.localPosition += armPosition;
            instance.transform.localRotation *= Quaternion.Euler(armRotation);
            return instance;
        }
    }
}
