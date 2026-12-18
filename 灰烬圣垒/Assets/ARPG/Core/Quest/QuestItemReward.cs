using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [System.Serializable]
    public class QuestItemReward
    {
        public Item data;

        public int attributes;

        public ItemInstance CreateItemInstance()
        {
            if (attributes > 0)
                return new ItemInstance(data, true, attributes, attributes);

            return new ItemInstance(data, false);
        }
    }
}
