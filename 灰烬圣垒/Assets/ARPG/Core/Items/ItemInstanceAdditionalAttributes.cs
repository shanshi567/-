namespace PLAYERTWO.ARPGProject
{
    public partial class ItemInstance
    {
        public virtual int GetAttributesCount() => ContainAttributes() ? attributes.GetAttributesCount() : 0;

        public virtual int GetAdditionalDamage() => UseAttributes() ? attributes.damage : 0;

        public virtual int GetAttackSpeed() => UseAttributes() ? attributes.attackSpeed : 0;

        public virtual int GetAdditionalDefense() => UseAttributes() ? attributes.defense : 0;

        public virtual int GetAdditionalMana() => UseAttributes() ? attributes.mana : 0;

        public virtual int GetAdditionalHealth() => UseAttributes() ? attributes.health : 0;

        public virtual float GetDamageMultiplier() => UseAttributes() ? attributes.GetDamageMultiplier() : 0;

        public virtual float GetCriticalChanceMultiplier() => UseAttributes() ? attributes.GetCriticalMultiplier() : 0;

        public virtual float GetDefenseMultiplier() => UseAttributes() ? attributes.GetDefenseMultiplier() : 0;

        public virtual float GetManaMultiplier() => UseAttributes() ? attributes.GetManaMultiplier() : 0;

        public virtual float GetHealthMultiplier() => UseAttributes() ? attributes.GetHealthMultiplier() : 0;
    }
}
