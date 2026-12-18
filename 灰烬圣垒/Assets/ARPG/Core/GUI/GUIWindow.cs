using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Window")]
    public class GUIWindow : MonoBehaviour, IPointerDownHandler
    {
        [Header("窗口设置")]
        public bool closeWhenPlayerMove;

        [Header("音频设置")]
        public AudioClip openClip;

        public AudioClip closeClip;

        [Header("窗口事件")]
        public UnityEvent onOpen;
        public UnityEvent onClose;

        protected float m_lastToggleTime;
        protected RectTransform m_rect;
        protected Entity m_player;

        protected const float k_toggleDelay = 0.1f;

        protected RectTransform rect
        {
            get
            {
                if (!m_rect)
                    m_rect = GetComponent<RectTransform>();

                return m_rect;
            }
        }

        public bool isOpen => gameObject.activeSelf;

        protected GameAudio m_audio => GameAudio.instance;

        public virtual void Toggle()
        {
            if (IsQuickToggle())
                return;

            rect.SetAsLastSibling();

            if (isOpen)
                Hide();
            else
                Show();
        }

        public virtual void Show()
        {
            if (isOpen || IsQuickToggle()) return;

            m_lastToggleTime = Time.unscaledTime;
            m_audio.PlayUiEffect(openClip);
            gameObject.SetActive(true);
            rect.SetAsLastSibling();
            OnOpen();
            onOpen.Invoke();
        }

        public virtual void Hide()
        {
            if (!isOpen || IsQuickToggle()) return;

            m_lastToggleTime = Time.unscaledTime;
            m_audio?.PlayUiEffect(closeClip);
            gameObject.SetActive(false);
            OnClose();
            onClose.Invoke();
        }

        protected virtual bool IsQuickToggle() =>
            Time.unscaledTime - m_lastToggleTime < k_toggleDelay;

        protected virtual void OnOpen() { }
        protected virtual void OnClose() { }

        public void OnPointerDown(PointerEventData eventData) => rect.SetAsLastSibling();

        protected virtual void Start()
        {
            m_player = Level.instance.player;
        }

        protected virtual void LateUpdate()
        {
            if (closeWhenPlayerMove && m_player &&
                m_player.lateralVelocity.sqrMagnitude > 0)
            {
                Hide();
            }
        }
    }
}
