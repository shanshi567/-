using UnityEngine;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Merchant")]
    public class Merchant : Interactive
    {
        [System.Serializable]
        public class MerchantItem
        {
            public Item data;

            public int attributes;
        }

        [System.Serializable]
        public class Section
        {
            public string title;

            public MerchantItem[] items;
        }

        [Header("商人设置")]
        public int rows;

        public int columns;

        public string buyBackTitle = "回购";

        public Section[] sections;

        public Dictionary<string, Inventory> inventories { get; protected set; }

        protected GUIMerchant m_guiMerchant => GUIWindowsManager.instance.GetMerchant();

        protected virtual void InitializeInventories()
        {
            inventories = new Dictionary<string, Inventory>();

            foreach (var section in sections)
            {
                if (section.items == null) continue;

                var inventory = new Inventory(rows, columns);
                inventories.Add(section.title, inventory);

                foreach (var item in section.items)
                {
                    if (item.data == null) continue;

                    if (item.attributes > 0)
                        inventory.TryAddItem(new ItemInstance(item.data,
                            true, item.attributes, item.attributes));
                    else
                        inventory.TryAddItem(new ItemInstance(item.data, false));
                }
            }

            inventories.Add(buyBackTitle, new Inventory(rows, columns));
        }

        protected override void OnInteract(object other)
        {
            if (!(other is Entity)) return;

            GUIWindowsManager.instance.merchantWindow.Show();
            GUIWindowsManager.instance.inventoryWindow.Show();

            m_guiMerchant.SetMerchant(this);
        }

        protected override void Start()
        {
            base.Start();
            InitializeInventories();
        }
    }
}
