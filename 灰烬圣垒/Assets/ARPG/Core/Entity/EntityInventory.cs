using UnityEngine;
using UnityEngine.Events;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Entity/Entity Inventory")]
    public class EntityInventory : MonoBehaviour
    {
        [Header("设置")]
        public int rows = 6;

        public int columns = 10;

        [Header("背包事件")]
        public UnityEvent<ItemInstance> onItemAdded;
        public UnityEvent<ItemInstance> onItemInserted;
        public UnityEvent onItemRemoved;

        protected Inventory m_inventory;

        public Inventory instance
        {
            get
            {
                if (m_inventory == null)
                {
                    m_inventory = new Inventory(rows, columns);
                    m_inventory.onItemAdded += (item, _) => onItemAdded.Invoke(item);
                    m_inventory.onItemInserted += (item, _) => onItemInserted.Invoke(item);
                    m_inventory.onItemRemoved += () => onItemRemoved.Invoke();
                }

                return m_inventory;
            }
        }
    }
}
