using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;
using System.Linq;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Entity/Entity Item Manager")]
    public partial class EntityItemManager : MonoBehaviour
    {
        public UnityEvent onChanged;
        public UnityEvent<int> onConsumeItem;

        [Header("物品槽位")]
        public Transform rightHandSlot;

        public Transform leftHandSlot;

        public Transform leftHandShieldSlot;

        public Transform projectileOrigin;

        [Header("物品渲染器")]
        public SkinnedMeshRenderer helmRenderer;

        public SkinnedMeshRenderer chestRenderer;

        public SkinnedMeshRenderer pantsRenderer;

        public SkinnedMeshRenderer glovesRenderer;

        public SkinnedMeshRenderer bootsRenderer;

        [Header("角色部件")]
        public GameObject[] entityPieces;

        public string[] initialVisiblePieces;

        [Header("初始物品")]
        public Item rightHandItem;

        public Item leftHandItem;

        [Header("耐久度设置")]
        [Range(0, 1f)]
        public float onDamageDecreaseChance = 0.1f;

        public int onDamageDecreaseAmount = 1;

        protected GameObject m_rightHandObject;
        protected GameObject m_leftHandObject;

        protected Dictionary<ItemSlots, ItemInstance> m_items = new();
        protected Dictionary<ItemSlots, GameObject> m_activeInstances = new();
        protected Dictionary<ItemSlots, Dictionary<ItemInstance, GameObject>> m_itemInstances = new();
        protected Dictionary<ItemSlots, SkinnedMeshRenderer> m_itemRenderers = new();
        protected Dictionary<ItemSlots, Material[]> m_itemMaterials = new();
        protected Dictionary<ItemSlots, Mesh> m_defaultItemMeshes = new();
        protected Dictionary<ItemSlots, Material[]> m_defaultItemMaterials = new();

        protected Dictionary<string, GameObject> m_entityPieces = new();

        protected List<ItemInstance> m_consumables = new();

        protected Entity m_entity;

        public Entity entity
        {
            get
            {
                if (!m_entity)
                    m_entity = GetComponent<Entity>();

                return m_entity;
            }
        }

        protected virtual void InitializeRenderers()
        {
            InitializeSlotRenderer(ItemSlots.Helm, ref helmRenderer);
            InitializeSlotRenderer(ItemSlots.Chest, ref chestRenderer);
            InitializeSlotRenderer(ItemSlots.Pants, ref pantsRenderer);
            InitializeSlotRenderer(ItemSlots.Gloves, ref glovesRenderer);
            InitializeSlotRenderer(ItemSlots.Boots, ref bootsRenderer);
        }

        protected virtual void InitializeCallbacks()
        {
            entity.onDamage.AddListener((amount, origin, critical) => ApplyDamage());
        }

        protected virtual void InitializeItems()
        {
            if (rightHandItem)
            {
                var instance = new ItemInstance(rightHandItem);
                Equip(instance, ItemSlots.RightHand);
            }

            if (leftHandItem)
            {
                var instance = new ItemInstance(leftHandItem);
                Equip(instance, ItemSlots.LeftHand);
            }
        }

        protected virtual void InitializeSlotRenderer(ItemSlots slot, ref SkinnedMeshRenderer renderer)
        {
            if (!renderer) return;

            var defaultMaterials = new List<Material>();
            m_itemRenderers.Add(slot, renderer);
            m_defaultItemMeshes.Add(slot, renderer.sharedMesh);
            renderer.GetSharedMaterials(defaultMaterials);
            m_itemMaterials.Add(slot, defaultMaterials.ToArray());
            m_defaultItemMaterials.Add(slot, defaultMaterials.ToArray());
        }

        protected virtual void InitializeEntityPieces()
        {
            InitializePiecesHash();
            InitializePiecesVisibility();
        }

        protected virtual void InitializePiecesHash()
        {
            foreach (var piece in entityPieces)
            {
                if (piece == null) continue;

                if (m_entityPieces.ContainsKey(piece.name))
                {
                    Debug.LogWarning($"The entity '{gameObject.name}' already has a piece named '{piece.name}'.");
                    continue;
                }

                m_entityPieces.Add(piece.name, piece);
            }
        }

        protected virtual void InitializePiecesVisibility()
        {
            foreach (var piece in m_entityPieces)
                piece.Value.SetActive(false);

            foreach (var name in initialVisiblePieces)
            {
                if (!m_entityPieces.ContainsKey(name))
                {
                    Debug.LogWarning($"The entity '{gameObject.name}' does not have a piece named '{name}'.");
                    continue;
                }

                m_entityPieces[name].SetActive(true);
            }
        }

        public virtual ItemInstance[] GetEquippedItems()
        {
            var items = m_items.Select(item => item.Value);

            return items.Where(item => item != null).ToArray();
        }

        public virtual bool CanEquip(ItemInstance item, ItemSlots slot)
        {
            if (item == null || !item.IsEquippable()) return false;

            if (entity.stats.level < item.GetEquippable().requiredLevel) return false;
            if (entity.stats.strength < item.GetEquippable().requiredStrength) return false;
            if (entity.stats.dexterity < item.GetEquippable().requiredDexterity) return false;

            if (item.IsArmor() && item.GetArmor().slot != slot) return false;
            if (item.IsWeapon() && slot != ItemSlots.RightHand && slot != ItemSlots.LeftHand) return false;

            if (item.IsShield())
            {
                if (slot != ItemSlots.LeftHand) return false;

                if (IsUsingWeaponRight())
                {
                    if (!IsUsingBlade() || GetRightBlade().IsTwoHanded())
                        return false;
                }
            }

            if (item.IsBlade())
            {
                if (item.GetBlade().IsTwoHanded())
                {
                    if (slot != ItemSlots.RightHand) return false;
                    if (IsUsingWeaponLeft() || IsUsingShield()) return false;
                }
                else if (slot == ItemSlots.LeftHand)
                {
                    if (!IsUsingBlade() || GetRightBlade().IsTwoHanded())
                        return false;
                }
            }

            if (item.IsBow())
            {
                if (slot != ItemSlots.RightHand) return false;
                if (IsUsingWeaponLeft() || IsUsingShield()) return false;
            }

            return true;
        }

        public virtual bool TryEquip(ItemInstance item, ItemSlots slot)
        {
            if (!CanEquip(item, slot)) return false;

            Equip(item, slot);
            return true;
        }

        protected virtual void Equip(ItemInstance item, ItemSlots slot)
        {
            if (!m_items.ContainsKey(slot))
                m_items.Add(slot, null);

            m_items[slot] = item;
            m_items[slot].onChanged += OnItemChanged;

            if (item.IsWeapon() || item.IsShield())
                EquipAndInstantiate(item, slot);
            else if (item.IsArmor())
                UpdateArmor(item);

            onChanged?.Invoke();
        }

        protected virtual void EquipAndInstantiate(ItemInstance item, ItemSlots slot)
        {
            if (!m_activeInstances.ContainsKey(slot))
                m_activeInstances.Add(slot, null);

            m_activeInstances[slot]?.SetActive(false);

            if (!m_itemInstances.ContainsKey(slot))
                m_itemInstances.Add(slot, new Dictionary<ItemInstance, GameObject>());

            if (!m_itemInstances[slot].ContainsKey(item))
            {
                var instance = InstantiateItem(item.data, slot);
                m_itemInstances[slot].Add(item, instance);
                m_activeInstances[slot] = instance;
            }
            else
            {
                m_activeInstances[slot] = m_itemInstances[slot][item];
                m_activeInstances[slot].SetActive(true);
            }
        }

        protected virtual void UpdateArmor(ItemInstance item)
        {
            EquipAndUpdateRenderer(item, item.GetArmor().slot);
            UpdateEntityPieces(item);
        }

        protected virtual void EquipAndUpdateRenderer(ItemInstance item, ItemSlots slot)
        {
            if (!m_itemRenderers.ContainsKey(slot)) return;

            m_itemRenderers[slot].sharedMesh = item.GetArmor().mesh;

            if (item.GetArmor().HasMaterials())
                m_itemRenderers[slot].sharedMaterials = item.GetArmor().materials;
        }

        protected virtual void UpdateEntityPieces(ItemInstance item, bool inverse = false)
        {
            foreach (var piece in item.GetArmor().pieces)
            {
                if (!m_entityPieces.ContainsKey(piece.name))
                {
                    Debug.LogWarning($"The entity '{gameObject.name}' does not have a piece named '{piece.name}'.");
                    continue;
                }

                var visibility = inverse ? !piece.show : piece.show;
                m_entityPieces[piece.name].SetActive(visibility);
            }
        }

        public virtual void RemoveItem(ItemSlots slot)
        {
            if (!m_items.TryGetValue(slot, out var item)) return;

            if (item.IsWeapon() || item.IsShield())
            {
                m_itemInstances[slot][m_items[slot]]?.SetActive(false);
            }
            else if (item.IsArmor())
            {
                if (m_itemRenderers.ContainsKey(slot))
                {
                    m_itemRenderers[slot].sharedMesh = m_defaultItemMeshes[slot];

                    if (item.GetArmor().HasMaterials())
                        m_itemRenderers[slot].sharedMaterials = m_defaultItemMaterials[slot];
                }

                UpdateEntityPieces(item, inverse: true);
            }

            m_items[slot].onChanged -= OnItemChanged;
            m_items[slot] = null;
            onChanged?.Invoke();
        }

        public virtual ItemInstance GetOrInitializeItem(ItemSlots slot)
        {
            if (!m_items.ContainsKey(slot))
                m_items.Add(slot, null);

            return m_items[slot];
        }

        public virtual void SetConsumables(ItemInstance[] items)
        {
            if (items == null) return;

            m_consumables = new List<ItemInstance>(items);
        }

        public virtual void SetConsumable(int index, ItemInstance item) => m_consumables[index] = item;

        public virtual ItemInstance[] GetConsumables() => m_consumables.ToArray();

        public virtual void ConsumeItem(ItemInstance item)
        {
            var index = m_consumables.FindIndex(c => c == item);
            ConsumeItem(index);
        }

        public virtual void ConsumeItem(int index)
        {
            if (index < 0 || index >= m_consumables.Count || m_consumables[index] == null)
                return;

            if (m_consumables[index].stack > 0)
            {
                m_consumables[index].stack--;
                m_consumables[index].GetConsumable().Consume(entity);

                if (m_consumables[index].stack == 0)
                    m_consumables[index] = null;
            }

            onConsumeItem?.Invoke(index);
        }

        public virtual void ApplyDamage()
        {
            foreach (var item in m_items)
            {
                if (item.Value == null) continue;

                if (Random.Range(0, 1f) < onDamageDecreaseChance)
                    item.Value.ApplyDamage(onDamageDecreaseAmount);
            }
        }

        protected virtual GameObject InstantiateItem(Item item, ItemSlots slot)
        {
            GameObject instance = null;

            if (item is ItemBlade)
            {
                if (slot == ItemSlots.RightHand)
                    instance = ((ItemBlade)item).InstantiateRightHand(rightHandSlot);
                else if (slot == ItemSlots.LeftHand)
                    instance = ((ItemBlade)item).InstantiateLeftHand(leftHandSlot);
            }
            else if (item is ItemBow)
                instance = ((ItemBow)item).Instantiate(rightHandSlot, leftHandSlot);
            else if (item is ItemShield)
                instance = item.Instantiate(leftHandShieldSlot);

            return instance;
        }

        public virtual int GetDefense()
        {
            var total = 0;

            foreach (var item in m_items)
            {
                if (item.Value == null) continue;

                total += item.Value.GetDefense();
            }

            return total;
        }

        public virtual MinMax GetDamage()
        {
            var total = MinMax.Zero;

            foreach (var item in m_items)
            {
                if (item.Value == null) continue;

                var damage = item.Value.GetDamage();
                total.min += damage.min;
                total.max += damage.max;
            }

            return total;
        }

        public virtual int GetAttackSpeed()
        {
            if (!IsUsingWeaponRight()) return 0;

            var total = GetRightWeapon().attackSpeed;

            if (IsUsingWeaponLeft())
                total += (int)(GetLeftWeapon().attackSpeed * 0.5f);

            return total;
        }

        public virtual float GetChanceToBlock()
        {
            if (!IsUsingShield() || GetLeftHand().IsBroken())
                return 0;

            return GetShield().chanceToBlock / 100f;
        }

        public virtual ItemFinalAttributes GetFinalAttributes() => new(m_items.Values.ToArray());

        public virtual Projectile ShootProjectile()
        {
            if (!IsUsingBow()) return null;

            var damage = entity.stats.GetDamage(out var critical);
            var projectile = Instantiate(GetBow().projectile,
                projectileOrigin.position, projectileOrigin.rotation);

            projectile.SetDamage(entity, damage, critical, entity.targetTags);
            return projectile;
        }

        protected virtual void OnItemChanged() => onChanged.Invoke();

        protected virtual void Awake()
        {
            InitializeRenderers();
            InitializeEntityPieces();
            InitializeCallbacks();
            InitializeItems();
        }
    }
}
