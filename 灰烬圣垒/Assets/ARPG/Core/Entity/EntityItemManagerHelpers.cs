namespace PLAYERTWO.ARPGProject
{
    public partial class EntityItemManager
    {
        public virtual bool IsUsingWeapon() => IsUsingWeaponLeft() || IsUsingWeaponRight();

        public virtual bool IsUsingWeaponRight() => GetOrInitializeItem(ItemSlots.RightHand)?.data is ItemWeapon;

        public virtual bool IsUsingWeaponLeft() => GetOrInitializeItem(ItemSlots.LeftHand)?.data is ItemWeapon;

        public virtual bool IsUsingBlade() => GetOrInitializeItem(ItemSlots.RightHand)?.data is ItemBlade;

        public virtual bool IsUsingBladeLeft() => GetOrInitializeItem(ItemSlots.LeftHand)?.data is ItemBlade;

        public virtual bool IsUsingShield() => GetOrInitializeItem(ItemSlots.LeftHand)?.data is ItemShield;

        public virtual bool IsUsingBow() => GetOrInitializeItem(ItemSlots.RightHand)?.data is ItemBow;

        public virtual ItemInstance GetRightHand() => GetOrInitializeItem(ItemSlots.RightHand);

        public virtual ItemInstance GetLeftHand() => GetOrInitializeItem(ItemSlots.LeftHand);

        public virtual ItemInstance GetHelm() => GetOrInitializeItem(ItemSlots.Helm);

        public virtual ItemInstance GetChest() => GetOrInitializeItem(ItemSlots.Chest);

        public virtual ItemInstance GetPants() => GetOrInitializeItem(ItemSlots.Pants);

        public virtual ItemInstance GetGloves() => GetOrInitializeItem(ItemSlots.Gloves);

        public virtual ItemInstance GetBoots() => GetOrInitializeItem(ItemSlots.Boots);

        public virtual ItemWeapon GetRightWeapon() => GetOrInitializeItem(ItemSlots.RightHand).GetData<ItemWeapon>();

        public virtual ItemWeapon GetLeftWeapon() => GetOrInitializeItem(ItemSlots.LeftHand).GetData<ItemWeapon>();

        public virtual ItemWeapon GetWeapon() => IsUsingWeaponRight() ? GetRightWeapon() : GetLeftWeapon();

        public virtual ItemBlade GetRightBlade() => GetOrInitializeItem(ItemSlots.RightHand).GetData<ItemBlade>();

        public virtual ItemBlade GetLeftBlade() => GetOrInitializeItem(ItemSlots.LeftHand).GetData<ItemBlade>();

        public virtual ItemShield GetShield() => GetOrInitializeItem(ItemSlots.LeftHand).GetData<ItemShield>();

        public virtual ItemBow GetBow() => GetOrInitializeItem(ItemSlots.RightHand).GetData<ItemBow>();
    }
}
