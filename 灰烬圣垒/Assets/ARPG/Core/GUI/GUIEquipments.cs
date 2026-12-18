using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Equipments")]
    public class GUIEquipments : MonoBehaviour
    {
        [Header("装备槽位")]
        public GUIEquipmentSlot rightHandSlot;

        public GUIEquipmentSlot leftHandSlot;

        public GUIEquipmentSlot helmSlot;

        public GUIEquipmentSlot chestSlot;

        public GUIEquipmentSlot pantsSlot;

        public GUIEquipmentSlot glovesSlot;

        public GUIEquipmentSlot bootsSlots;

        protected EntityItemManager m_equipments;

        public EntityItemManager equipments
        {
            get
            {
                if (!m_equipments)
                    m_equipments = Level.instance.player.items;

                return m_equipments;
            }
        }

        protected virtual void InitializeEquipments()
        {
            Equip(equipments.GetRightHand(), rightHandSlot);
            Equip(equipments.GetLeftHand(), leftHandSlot);
            Equip(equipments.GetHelm(), helmSlot);
            Equip(equipments.GetChest(), chestSlot);
            Equip(equipments.GetPants(), pantsSlot);
            Equip(equipments.GetGloves(), glovesSlot);
            Equip(equipments.GetBoots(), bootsSlots);
        }

        public virtual bool TryAutoEquip(GUIItem item)
        {
            if (TryEquip(item, rightHandSlot)) return true;
            if (TryEquip(item, leftHandSlot)) return true;
            if (TryEquip(item, helmSlot)) return true;
            if (TryEquip(item, chestSlot)) return true;
            if (TryEquip(item, pantsSlot)) return true;
            if (TryEquip(item, glovesSlot)) return true;
            if (TryEquip(item, bootsSlots)) return true;

            return false;
        }

        public virtual bool TryEquip(GUIItem item, GUIEquipmentSlot slot)
        {
            if (!slot || !slot.CanEquip(item)) return false;

            slot.Equip(item);
            return true;
        }

        public virtual void Equip(ItemInstance item, GUIEquipmentSlot equipment)
        {
            if (item != null && equipment)
            {
                equipment.Equip(GUI.instance.CreateGUIItem(item));
            }
        }

        protected virtual void Start()
        {
            InitializeEquipments();
        }
    }
}
