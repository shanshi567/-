using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Weapon", menuName = "PLAYER TWO/ARPG Project/Item/Blade")]
    public class ItemBlade : ItemWeapon
    {
        public enum Type { OneHand, TwoHand }

        [Header("刀刃设置")]
        public Type type;

        [Header("右手设置")]
        public Vector3 rightHandPosition;

        public Vector3 rightHandRotation;

        [Header("左手设置")]
        public Vector3 leftHandPosition;

        public Vector3 leftHandRotation;

        public virtual bool IsOneHanded() => type == Type.OneHand;

        public virtual bool IsTwoHanded() => type == Type.TwoHand;

        public virtual GameObject InstantiateRightHand(Transform slot)
        {
            var instance = Instantiate(prefab, slot);
            instance.transform.localPosition += rightHandPosition;
            instance.transform.localRotation *= Quaternion.Euler(rightHandRotation);
            return instance;
        }

        public virtual GameObject InstantiateLeftHand(Transform slot)
        {
            var instance = Instantiate(prefab, slot);
            instance.transform.localPosition += leftHandPosition;
            instance.transform.localRotation *= Quaternion.Euler(leftHandRotation);
            return instance;
        }
    }
}
