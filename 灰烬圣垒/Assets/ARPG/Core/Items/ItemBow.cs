using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Shield", menuName = "PLAYER TWO/ARPG Project/Item/Bow")]
    public class ItemBow : ItemWeapon
    {
        public enum Type { Bow, Crossbow }

        [Header("弓箭设置")]
        public Type type;

        public Projectile projectile;

        public float shotDistance;

        [Header("手部设置")]
        public Vector3 handPosition;

        public Vector3 handRotation;

        public virtual bool IsBow() => type == Type.Bow;

        public virtual bool IsCrossBow() => type == Type.Crossbow;

        public virtual GameObject Instantiate(Transform rightHandSlot, Transform leftHandSlot)
        {
            var slot = type == ItemBow.Type.Bow ? leftHandSlot : rightHandSlot;
            var instance = Instantiate(prefab, slot);
            instance.transform.localPosition += handPosition;
            instance.transform.localRotation *= Quaternion.Euler(handRotation);
            return instance;
        }
    }
}
