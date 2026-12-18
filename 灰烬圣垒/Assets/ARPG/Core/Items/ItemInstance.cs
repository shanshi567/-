using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [System.Serializable]
    public partial class ItemInstance
    {
        public System.Action onChanged;

        public System.Action onStackChanged;

        public System.Action onBreak;

        public Item data;

        public ItemAttributes attributes;

        protected int m_stack;

        public int durability { get; protected set; }

        public int stack
        {
            get { return m_stack; }

            set
            {
                if (!IsStackable()) return;

                m_stack = Mathf.Clamp(value, 0, data.stackCapacity);
                onStackChanged?.Invoke();
            }
        }

        public int rows => data.rows;

        public int columns => data.columns;

        public ItemInstance(Item data, bool generateAttributes = true,
            int minAttributes = 0, int maxAttributes = 0)
        {
            SetDefaultData(data);

            if (generateAttributes)
                GenerateAdditionalAttributes(minAttributes, maxAttributes);
        }

        public ItemInstance(Item data, ItemAttributes attributes)
        {
            this.data = data;
            this.attributes = attributes;

            if (IsEquippable())
                durability = GetEquippable().maxDurability;

            if (IsStackable())
                stack = 1;
        }

        public ItemInstance(Item data, int durability, int stack, bool generateAttributes = true)
        {
            this.data = data;
            this.durability = durability;
            this.stack = stack;

            if (generateAttributes)
                GenerateAdditionalAttributes();
        }

        public ItemInstance(Item data, ItemAttributes attributes, int durability, int stack)
        {
            this.data = data;
            this.attributes = attributes;
            this.durability = durability;
            this.stack = stack;
        }

        public virtual bool TryStack(ItemInstance other)
        {
            if (!CanStack(other)) return false;

            stack += other.stack;
            return true;
        }

        public virtual int GetRequiredLevel()
        {
            if (IsEquippable()) return GetEquippable().requiredLevel;
            if (IsSkill()) return GetSkill().requiredLevel;

            return 0;
        }

        public virtual int GetRequiredStrength()
        {
            if (IsEquippable()) return GetEquippable().requiredStrength;
            if (IsSkill()) return GetSkill().requiredStrength;

            return 0;
        }

        public virtual int GetRequiredDexterity()
        {
            if (IsEquippable()) return GetEquippable().requiredDexterity;

            return 0;
        }

        public virtual int GetRequiredEnergy()
        {
            if (IsSkill()) return GetSkill().requiredEnergy;

            return 0;
        }

        public virtual bool CanStack(ItemInstance other) =>
            IsStackable() && other.data == data && stack + other.stack <= data.stackCapacity;

        public virtual bool IsBroken() => durability == 0;

        public virtual bool IsAboutToBreak()
        {
            if (!IsEquippable()) return false;

            return durability <= GetEquippable().maxDurability / 2f;
        }

        public virtual bool ContainAttributes() => IsEquippable() && attributes != null;

        public virtual bool UseAttributes() => ContainAttributes() && !IsBroken();

        public virtual void ApplyDamage(int amount)
        {
            if (!IsEquippable()) return;

            var maxDurability = GetEquippable().maxDurability;
            durability = Mathf.Clamp(durability - amount, 0, maxDurability);

            if (durability <= 0)
                onBreak?.Invoke();

            onChanged?.Invoke();
        }

        public virtual MinMax GetDamage()
        {
            if (!IsWeapon() || IsBroken()) return MinMax.Zero;

            var minDamage = GetWeapon().minDamage;
            var maxDamage = GetWeapon().maxDamage;

            if (IsAboutToBreak())
                return new((int)(minDamage / 2f), (int)(maxDamage / 2f));

            return new(minDamage, maxDamage);
        }

        public virtual int GetDefense()
        {
            if (IsBroken()) return 0;

            var defense = 0;

            if (IsArmor())
                defense = GetArmor().defense;
            else if (IsShield())
                defense = GetShield().defense;

            return IsAboutToBreak() ? (int)(defense / 2f) : defense;
        }

        public virtual void Repair()
        {
            if (!IsEquippable()) return;

            durability = GetEquippable().maxDurability;
            onChanged?.Invoke();
        }

        public virtual float GetDurabilityRate()
        {
            if (!IsEquippable()) return 1;

            return durability / (float)GetEquippable().maxDurability;
        }

        protected virtual void SetDefaultData(Item data)
        {
            this.data = data;

            if (IsEquippable())
                durability = GetEquippable().maxDurability;

            if (IsStackable())
                stack = 1;
        }

        protected virtual void GenerateAdditionalAttributes(int minAttributes = 0, int maxAttributes = 0)
        {
            if (!IsEquippable()) return;

            if (IsWeapon())
                attributes = new WeaponAttributes(minAttributes, maxAttributes);
            else if (IsArmor() || IsShield())
                attributes = new ArmorAttributes(minAttributes, maxAttributes);
        }

        public virtual int GetSellPrice() => (int)(GetPrice() / 2f);

        public virtual int GetPrice()
        {
            var price = data.price;

            if (IsStackable()) price *= stack;

            if (IsEquippable())
            {
                if (attributes != null)
                {
                    var totalAttr = attributes.GetAttributesCount();
                    price += totalAttr * Game.instance.pricePerAttribute;
                }

                price = (int)(price * GetDurabilityRate());
            }

            return price;
        }

        protected string InspectRequired(string name, int required, int current, Color error, bool breakLine)
        {
            var lineBreak = breakLine ? "\n" : "";
            var attr = $"需求{name}：{required}";

            if (current < required)
                return lineBreak + StringUtils.StringWithColor(attr, error);

            return lineBreak + attr;
        }

        public virtual string Inspect(EntityStatsManager stats, Color warning, Color error)
        {
            var text = "";

            if (IsArmor())
                text += $"防御：{GetArmor().defense}";
            else if (IsShield())
            {
                text += $"防御：{GetShield().defense}";
                text += $"\n格挡几率：{GetShield().chanceToBlock}%";
            }
            else if (IsWeapon())
            {
                text += $"伤害：{GetWeapon().minDamage} ~ {GetWeapon().maxDamage}";
                text += $"\n攻击速度：{GetWeapon().attackSpeed}";
            }

            if (IsEquippable())
            {
                var lineBreak = text.Length > 0 ? "\n" : "";
                var attr = $"耐久：{durability} / {GetEquippable().maxDurability}";

                if (IsAboutToBreak())
                    text += lineBreak + StringUtils.StringWithColor(attr, warning);
                else if (IsBroken())
                    text += lineBreak + StringUtils.StringWithColor(attr, error);
                else
                    text += lineBreak + attr;
            }

            if (GetRequiredLevel() > 1)
                text += InspectRequired("等级", GetRequiredLevel(), stats.level, error, text.Length > 0);

            if (GetRequiredStrength() > 0)
                text += InspectRequired("力量", GetRequiredStrength(), stats.strength, error, text.Length > 0);

            if (GetRequiredDexterity() > 0)
                text += InspectRequired("敏捷", GetRequiredDexterity(), stats.dexterity, error, text.Length > 0);

            if (GetRequiredEnergy() > 0)
                text += InspectRequired("精力", GetRequiredEnergy(), stats.energy, error, text.Length > 0);

            return text;
        }

        public static ItemInstance CreateFromSerializer(ItemSerializer serializer)
        {
            if (serializer == null || serializer.itemId < 0) return null;

            var item = GameDatabase.instance.FindElementById<Item>(serializer.itemId);
            var attributes = ItemAttributes.CreateFromSerializer(serializer.attributes);

            return new ItemInstance(item, attributes, serializer.durability, serializer.stack);
        }
    }
}
