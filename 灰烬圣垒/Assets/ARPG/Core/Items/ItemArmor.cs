using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Armor", menuName = "PLAYER TWO/ARPG Project/Item/Armor")]
    public class ItemArmor : ItemEquippable
    {
        [System.Serializable]
        public class PieceSettings
        {
            public string name;
            public bool show;
        }

        [Header("护甲设置")]
        public ItemSlots slot;

        public int defense;

        [Header("渲染设置")]
        public Mesh mesh;

        public Material[] materials;

        [Header("角色部件设置")]
        public PieceSettings[] pieces;

        public virtual bool HasMaterials() => materials != null && materials.Length > 0;
    }
}
