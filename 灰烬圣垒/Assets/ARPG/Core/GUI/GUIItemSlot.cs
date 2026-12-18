using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Image))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Item Slot")]
    public abstract class GUIItemSlot : GUISlot,
        IPointerEnterHandler,
        IPointerExitHandler,
        IPointerDownHandler
#if UNITY_ANDROID || UNITY_IOS
        ,IDeselectHandler,
        IDragHandler,
        IEndDragHandler,
        IDropHandler
#endif
    {
        [Header("颜色设置")]
        public Color valid = GameColors.LightBlue;

        public Color invalid = GameColors.LightRed;

        [Header("槽位事件")]
        public UnityEvent<GUIItem> onEquip;
        public UnityEvent<GUIItem> onUnequip;

        [Header("音频设置")]
        public AudioClip equipClip;

        public AudioClip unequipClip;

        protected bool m_hovering;
        protected bool m_inspecting;
        protected float m_initializationTime;
        protected float m_lastClickTime;

        protected Image m_image;
        protected Color m_initialColor;
        protected GUIItem m_tempItem;

        protected const float k_doubleClickThreshold = 0.3f;

        public GUIItem item { get; protected set; }

        protected GameAudio m_audio => GameAudio.instance;

        public virtual void Equip(GUIItem item)
        {
            this.item = item;
            this.item.interactable = false;
            this.item.transform.position = transform.position;
            this.item.transform.SetParent(transform);
            m_image.color = m_initialColor;
            PlayAudio(equipClip);
            onEquip.Invoke(item);
        }

        public virtual void Unequip()
        {
            m_tempItem = item;
            item.SetLastPosition(this);
            item = null;
            PlayAudio(unequipClip);
            onUnequip.Invoke(m_tempItem);
        }

        public virtual bool CanStack(GUIItem other) => item && item.CanStack(other);

        public virtual bool TryStack(GUIItem other) => item && item.TryStack(other);

        public virtual bool TryEquipOrStackSelectedItem()
        {
            if (TryStack(GUI.instance.selected))
            {
                PlayAudio(unequipClip);
                onEquip.Invoke(item);
                GUI.instance.ClearSelection();
                return true;
            }
            else if (CanEquip(GUI.instance.selected))
            {
                var item = GUI.instance.selected;
                GUI.instance.Deselect();
                Equip(item);
                return true;
            }

            return false;
        }

        public abstract bool CanEquip(GUIItem item);

        public abstract bool CanUnequip();

        protected virtual void HandleLeftClick()
        {
            if (GUI.instance.selected)
            {
                if (!TryEquipOrStackSelectedItem())
                    GameAudio.instance.PlayDeniedSound();
            }
            else if (item && CanUnequip())
            {
                GUI.instance.Select(item);
                Unequip();
            }
        }

        protected virtual void PlayAudio(AudioClip audio)
        {
            if (Time.time > m_initializationTime)
                m_audio?.PlayUiEffect(audio);
        }

        protected virtual void HandleRightClick() { }

        public void OnPointerEnter(PointerEventData eventData)
        {
            m_hovering = true;
#if UNITY_STANDALONE || UNITY_WEBGL
            m_inspecting = true;
#endif
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            m_hovering = false;
#if UNITY_STANDALONE || UNITY_WEBGL
            m_inspecting = true;
            GUIItemInspector.instance.Hide();
#endif
        }

        public virtual void OnPointerDown(PointerEventData eventData)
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
                GUIItemInspector.instance.Show(item);
                GUIItemInspector.instance.SetPositionRelativeTo((RectTransform)transform);
                EventSystem.current.SetSelectedGameObject(gameObject);
            }

            m_inspecting = true;
            m_lastClickTime = Time.time;
#endif
        }

#if UNITY_ANDROID || UNITY_IOS
        public virtual void OnDeselect(BaseEventData _)
        {
            m_hovering = false;
            GUIItemInspector.instance.Hide();
        }

        public virtual void OnDrag(PointerEventData _)
        {
            if (!GUI.instance.selected && item && CanUnequip())
            {
                GUI.instance.Select(item);
                Unequip();
            }
        }

        public virtual void OnEndDrag(PointerEventData _) => GUI.instance.DropItem();

        public virtual void OnDrop(PointerEventData _)
        {
            if (m_hovering && GUI.instance.selected)
            {
                if (!TryEquipOrStackSelectedItem())
                    GameAudio.instance.PlayDeniedSound();
            }

            m_hovering = false;
        }
#endif

        protected override void Awake()
        {
            base.Awake();
            m_image = GetComponent<Image>();
            m_initialColor = m_image.color;
            m_initializationTime = Time.time;
        }

        protected virtual void Update()
        {
            if (m_hovering)
            {
                if (GUI.instance.selected)
                {
                    m_image.color = invalid;

                    if (!item && CanEquip(GUI.instance.selected) ||
                        CanStack(GUI.instance.selected))
                        m_image.color = valid;
                }
#if UNITY_STANDALONE || UNITY_WEBGL
                else if (item)
                    GUIItemInspector.instance.Show(item);
                else
                    GUIItemInspector.instance.Hide();
#endif
            }
            else if (m_image.color != m_initialColor)
            {
                m_image.color = m_initialColor;
            }
        }

        protected virtual void OnDisable()
        {
            if (m_inspecting)
            {
                m_inspecting = false;
#if UNITY_STANDALONE || UNITY_WEBGL
                m_hovering = false;
#endif
                GUIItemInspector.instance.Hide();
            }
        }
    }
}
