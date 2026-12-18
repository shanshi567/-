using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Potion", menuName = "PLAYER TWO/ARPG Project/Item/Potion")]
    public class ItemPotion : ItemConsumable
    {
        [Header("治疗设置")]
        public int healthAmount;

        public int manaAmount;

        public override void Consume(Entity entity)
        {
            base.Consume(entity);

            if (healthAmount > 0)
                entity.stats.health += healthAmount;

            if (manaAmount > 0)
                entity.stats.mana += manaAmount;
        }
    }
}
