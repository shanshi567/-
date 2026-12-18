using UnityEngine;
using UnityEngine.Events;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Collider))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Interactive")]
    public class Interactive : MonoBehaviour
    {
        public UnityEvent onInteract;

        [Header("交互设置")]
        public bool interactOnce;

        public bool disableOnInteract;

        public Animator animator;

        public AudioClip interactClip;

        protected Collider m_collider;

        public bool interactive { get; set; } = true;

        protected virtual void InitializeCollider()
        {
            m_collider = GetComponent<Collider>();
            m_collider.isTrigger = true;
        }

        protected virtual void InitializeState()
        {
            if (interactive) return;

            HandleState();
            PlayAnimation();
        }

        protected virtual void InitializeTag() =>
            gameObject.tag = GameTags.Interactive;

        protected virtual void PlayAnimation()
        {
            if (!animator) return;

            animator.SetTrigger("OnInteract");
        }

        protected virtual void PlayAudioClip()
        {
            if (!interactClip) return;

            GameAudio.instance.PlayEffect(interactClip);
        }

        protected virtual void HandleState()
        {
            if (interactOnce)
                DisableInteraction();

            if (disableOnInteract)
                gameObject.SetActive(false);
        }

        protected virtual void OnInteract(object other) { }

        public virtual void Interact(object other = null)
        {
            if (interactive)
            {
                HandleState();
                PlayAnimation();
                PlayAudioClip();
                OnInteract(other);
                onInteract.Invoke();
            }
        }

        public virtual void DisableInteraction()
        {
            interactive = false;
            m_collider.enabled = false;
        }

        protected virtual void Start()
        {
            InitializeCollider();
            InitializeState();
            InitializeTag();
        }
    }
}
