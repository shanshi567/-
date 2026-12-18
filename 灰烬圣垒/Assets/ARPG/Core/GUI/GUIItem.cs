using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(RectTransform), typeof(Image), typeof(CanvasGroup))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Item")]
    public class GUIItem : MonoBehaviour,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler
#if UNITY_ANDROID || UNITY_IOS
        ,IDragHandler,
        IEndDragHandler,
        IDropHandler,
        IDeselectHandler
#endif
    {
        public Text stackText;

        protected Image m_image;
        protected CanvasGroup m_group;
        protected GUIItemSlot m_lastSlot;
        protected GUIInventory m_lastInventory;

        protected bool m_hovering;
        protected bool m_selected;
        protected InventoryCell m_lastInventoryPosition;

        protected float m_lastClickTime;

        protected const float k_doubleClickThreshold = 0.3f;

        public GUIMerchant merchant { get; set; }

        public ItemInstance item { get; protected set; }

        public Image image
        {
            get
            {
                if (!m_image)
                    m_image = GetComponent<Image>();

                return m_image;
            }
        }

        public CanvasGroup group
        {
            get
            {
                if (!m_group)
                    m_group = GetComponent<CanvasGroup>();

                return m_group;
            }
        }

        public bool interactable
        {
            get { return group.blocksRaycasts; }
            set { group.blocksRaycasts = value; }
        }

        public bool onMerchant => merchant;

        protected Entity player => Level.instance.player;

        public Vector2 size => ((RectTransform)transform).sizeDelta;

        protected GUIWindowsManager windowsManager => GUIWindowsManager.instance;
        protected GUIBlacksmith m_blacksmith => windowsManager.blacksmith;
        protected GUIWindow m_stash => windowsManager.stashWindow;
        protected GUIWindow m_merchant => windowsManager.merchantWindow;
        protected GUIInventory m_inventory => windowsManager.GetInventory();

        public virtual void Select()
        {
            group.blocksRaycasts = false;
            ((RectTransform)transform).SetAsLastSibling();
        }

        public virtual void Deselect() => group.blocksRaycasts = true;

        public virtual bool CanStack(GUIItem other) => item.CanStack(other.item);

        public virtual bool TryStack(GUIItem other) => item.TryStack(other.item);

        protected virtual void HandleLeftClick()
        {
            if (onMerchant)
                HandleBuy();
            else if (item.IsSkill() && !GUI.instance.selected && !m_blacksmith.isOpen &&
                !m_stash.isOpen && !m_merchant.isOpen)
                HandleLearnSkill();
            else if (!GUI.instance.selected)
                GUI.instance.Select(this);
            else if (TryStack(GUI.instance.selected))
                GUI.instance.ClearSelection();
            else
                GameAudio.instance.PlayDeniedSound();
        }

        protected virtual void HandleRightClick()
        {
            if (onMerchant)
            {
#if UNITY_ANDROID || UNITY_IOS
                HandleBuy();
#endif
                return;
            }

            if (m_blacksmith.isOpen)
                HandleBlacksmithEquip();
            else if (m_stash.isOpen)
                HandleMoveToStash();
            else if (m_merchant.isOpen)
                HandleSell();
            else
                HandleEquip();
        }

        protected virtual void HandleBuy()
        {
            if (merchant.TrySell(this))
                merchant = null;
        }

        protected virtual void HandleSell()
        {
            var merchant = m_merchant.GetComponent<GUIMerchant>();

            if (merchant.TryBuy(this))
                this.merchant = merchant;
        }

        protected virtual void HandleBlacksmithEquip()
        {
            if (!m_blacksmith.slot.CanEquip(this)) return;

            if (m_inventory.TryRemove(this))
                m_blacksmith.slot.Equip(this);
        }

        protected virtual void HandleEquip()
        {
            if (item.IsEquippable())
            {
                if (m_inventory && m_inventory.equipments.TryAutoEquip(this) &&
                    m_inventory.TryRemove(this))
                    return;
            }
            else if (item.IsConsumable())
            {
                var hud = GUIEntity.instance;

                if (hud && hud.TryEquipConsumable(this))
                    m_inventory?.TryRemove(this);
            }
            else if (item.IsSkill())
            {
                HandleLearnSkill();
            }
        }

        protected virtual void HandleLearnSkill()
        {
            if (player.skills.TryLearnSkill(item.GetSkill()))
            {
                if (m_inventory.TryRemove(this))
                {
                    windowsManager.skills?.Refresh();
                    Destroy(gameObject);
                }
            }
            else
            {
                GameAudio.instance.PlayDeniedSound();
            }
        }

        protected virtual void HandleMoveToStash()
        {
            var source = GetComponentInParent<GUIInventory>();

            if (source is GUIStash)
            {
                if (m_inventory.TryAutoInsert(this))
                    source.TryRemove(this);
            }
            else if (m_stash.GetComponentInChildren<GUIInventory>().TryAutoInsert(this))
                source.TryRemove(this);
        }

        public virtual void UpdateStackText()
        {
            if (!stackText || item == null) return;

            stackText.enabled = item.IsStackable() && item.stack > 1;

            if (stackText.enabled)
                stackText.text = item.stack.ToString();
        }

        public virtual void SetLastPosition(GUIInventory inventory, InventoryCell position)
        {
            m_lastInventory = inventory;
            m_lastInventoryPosition = position;
            m_lastSlot = null;
        }

        public virtual void SetLastPosition(GUIItemSlot slot)
        {
            m_lastSlot = slot;
            m_lastInventory = null;
        }

        public virtual bool TryMoveToLastPosition()
        {
            if (GUI.instance.selected == this)
                GUI.instance.Deselect();

            if (m_lastInventory)
            {
                return m_lastInventory.TryInsert(this, m_lastInventoryPosition) ||
                    m_lastInventory.TryAutoInsert(this);
            }

            if (m_lastSlot && m_lastSlot.CanEquip(this))
            {
                m_lastSlot.Equip(this);
                return true;
            }
            else if (Level.instance.player.inventory.instance.TryAddItem(item))
            {
                Destroy(gameObject);
                return true;
            }

            return false;
        }

        public void OnPointerEnter(PointerEventData _)
        {
#if UNITY_STANDALONE || UNITY_WEBGL
            m_hovering = true;

            if (!GUI.instance.selected)
                GUIItemInspector.instance.Show(this);
#endif
        }

        public void OnPointerExit(PointerEventData _)
        {
#if UNITY_STANDALONE || UNITY_WEBGL
            m_hovering = false;
            GUIItemInspector.instance.Hide();
#endif
        }

        public void OnPointerDown(PointerEventData eventData)
        {
#if UNITY_STANDALONE || UNITY_WEBGL
            switch (eventData.button)
            {
                case PointerEventData.InputButton.Left:
                    HandleLeftClick();
                    break;
                case PointerEventData.InputButton.Right:
                    HandleRightClick();
                    break;
            }
#else
            if (Time.time - m_lastClickTime < k_doubleClickThreshold)
            {
                HandleRightClick();
            }
            else
            {
                GUIItemInspector.instance.Hide();
                GUIItemInspector.instance.Show(this);
                GUIItemInspector.instance.SetPositionRelativeTo((RectTransform)transform);
                EventSystem.current.SetSelectedGameObject(gameObject);
            }

            m_hovering = true;
            m_lastClickTime = Time.time;

#endif
        }

#if UNITY_ANDROID || UNITY_IOS
        public virtual void OnDrag(PointerEventData _)
        {
            if (onMerchant) return;

            GUI.instance.Select(this);
        }

        public virtual void OnEndDrag(PointerEventData _) => GUI.instance.DropItem();

        public virtual void OnDrop(PointerEventData _)
        {
            if (TryStack(GUI.instance.selected))
                GUI.instance.ClearSelection();
        }

        public virtual void OnDeselect(BaseEventData _)
        {
            m_hovering = false;
            GUIItemInspector.instance.Hide();
        }
#endif

        public virtual void Initialize(ItemInstance item)
        {
            if (item == null) return;

            this.item = item;
            this.item.onStackChanged += UpdateStackText;

            image.sprite = item.data.image;
            stackText.enabled = item.IsStackable();
            ((RectTransform)transform).sizeDelta =
                new Vector2(item.columns, item.rows) * Inventory.CellSize;
            merchant = GetComponentInParent<GUIMerchant>();

            UpdateStackText();
        }

        protected virtual void OnDisable()
        {
            if (m_hovering)
            {
                m_hovering = false;
                GUIItemInspector.instance.Hide();
            }
        }
    }
}
