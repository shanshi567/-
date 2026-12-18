using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Game/Game Stash")]
    public class GameStash : Singleton<GameStash>
    {
        [Header("设置")]
        public int amount = 5;

        public int rows = 10;

        public int columns = 7;

        public Inventory[] inventories { get; protected set; }

        protected virtual void InitializeInventories()
        {
            if (inventories != null) return;

            inventories = new Inventory[amount];

            for (int i = 0; i < amount; i++)
            {
                inventories[i] = new Inventory(rows, columns);
            }
        }

        public Inventory GetInventory(int index)
        {
            if (index < 0 || index >= inventories.Length) return null;

            return inventories[index];
        }

        public virtual void LoadData(InventorySerializer[] inventories)
        {
            if (inventories == null) return;

            this.inventories = new Inventory[amount];

            for (int i = 0; i < amount; i++)
            {
                this.inventories[i] = new Inventory(rows, columns);

                foreach (var item in inventories[i].items)
                {
                    var instance = ItemInstance.CreateFromSerializer(item.item);
                    this.inventories[i].TryInsertItem(instance, item.row, item.column);
                }

                this.inventories[i].money = inventories[i].money;
            }
        }

        protected override void Initialize()
        {
            InitializeInventories();
        }
    }
}
