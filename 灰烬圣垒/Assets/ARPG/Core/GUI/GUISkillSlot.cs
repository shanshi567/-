using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Skill Slot")]
    public class GUISkillSlot : GUISlot, IDropHandler
    {
        public event System.Action<Skill> OnDropSKill;

        public Image selection;

        public Image coolDownImage;

        [Header("槽位事件")]
        public UnityEvent onIconClick;
        public UnityEvent onIconDoubleClick;

        protected GUISkillIcon m_icon;
        protected Coroutine m_coolDownRoutine;

        public Skill skill { get; protected set; }

        public float coolDown { get; set; }

        public GUISkillIcon icon
        {
            get
            {
                if (!m_icon)
                {
                    m_icon = GetComponentInChildren<GUISkillIcon>();
                }

                return m_icon;
            }
        }

        public bool selected => selection.enabled;

        public virtual void SetSkill(Skill skill, bool draggable = false)
        {
            this.skill = skill;
            icon.draggable = draggable;
            SetIcon(this.skill?.icon);
            Visible(this.skill);
        }

        public virtual void SetIcon(Sprite sprite) => icon.image.sprite = sprite;

        public virtual void Visible(bool value) => icon.image.enabled = value;

        public virtual void Select(bool value) => selection.enabled = value;

        public virtual void StartCoolDown(float duration)
        {
            if (m_coolDownRoutine != null)
                StopCoroutine(m_coolDownRoutine);

            m_coolDownRoutine = StartCoroutine(CoolDownRoutine(duration));
        }

        protected IEnumerator CoolDownRoutine(float coolDown)
        {
            var duration = coolDown;

            coolDownImage.fillAmount = 1;

            while (duration > 0)
            {
                duration -= Time.deltaTime;
                coolDownImage.fillAmount = duration / coolDown;
                yield return null;
            }

            coolDownImage.fillAmount = 0;
        }

        protected virtual void Start()
        {
            icon.onClick.AddListener(onIconClick.Invoke);
            icon.onDoubleClick.AddListener(onIconDoubleClick.Invoke);
        }

        protected virtual void OnEnable() => Select(false);

        public void OnDrop(PointerEventData eventData)
        {
            if (eventData.pointerDrag &&
                eventData.pointerDrag.TryGetComponent(out GUISkillIcon skillIcons))
            {
                OnDropSKill?.Invoke(skillIcons.GetSkill());
            }
        }
    }
}
