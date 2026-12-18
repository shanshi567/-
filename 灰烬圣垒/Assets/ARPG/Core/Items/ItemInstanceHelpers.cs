namespace PLAYERTWO.ARPGProject
{
    public partial class ItemInstance
    {
        public virtual T GetData<T>() where T : Item => data as T;

        public virtual ItemEquippable GetEquippable() => GetData<ItemEquippable>();

        public virtual ItemSkill GetSkill() => GetData<ItemSkill>();

        public virtual ItemArmor GetArmor() => GetData<ItemArmor>();

        public virtual ItemConsumable GetConsumable() => GetData<ItemConsumable>();

        public virtual ItemPotion GetPotion() => GetData<ItemPotion>();

        public virtual ItemWeapon GetWeapon() => GetData<ItemWeapon>();

        public virtual ItemShield GetShield() => GetData<ItemShield>();

        public virtual ItemBlade GetBlade() => GetData<ItemBlade>();

        public virtual ItemBow GetBow() => GetData<ItemBow>();

        public virtual bool IsStackable() => data.canStack;

        public virtual bool IsEquippable() => data is ItemEquippable;

        public virtual bool IsSkill() => data is ItemSkill;

        public virtual bool IsArmor() => data is ItemArmor;

        public virtual bool IsConsumable() => data is ItemConsumable;

        public virtual bool IsPotion() => data is ItemPotion;

        public virtual bool IsWeapon() => data is ItemWeapon;

        public virtual bool IsShield() => data is ItemShield;

        public virtual bool IsBlade() => data is ItemBlade;

        public virtual bool IsBow() => data is ItemBow;
    }
}
