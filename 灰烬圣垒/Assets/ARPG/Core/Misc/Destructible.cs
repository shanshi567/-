using UnityEngine;
using UnityEngine.Events;
using System.Collections;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Destructible")]
    public class Destructible : MonoBehaviour
    {
        public UnityEvent OnHit;
        public UnityEvent OnDestruct;

        [Header("常规设置")]
        public int hitPoints = 100;

        public float maxHitRate = 0.15f;

        public Collider triggerCollider;

        [Header("破坏设置")]
        public bool disableOnBreak = true;

        public float disableDelay;

        public GameObject regularObject;

        public GameObject crackedObject;

        [Header("音频设置")]
        public AudioClip hitAudio;

        public AudioClip breakingAudio;

        protected float m_lastHitTime;

        protected WaitForSeconds m_waitForDisableDelay;

        protected const string k_crackedObjectParentName = "Cracked Objects";

        protected GameAudio m_audio => GameAudio.instance;

        protected virtual void InitializeWaits()
        {
            m_waitForDisableDelay = new WaitForSeconds(disableDelay);
        }

        protected virtual void InitializeRigidbody()
        {
            if (!TryGetComponent(out Rigidbody _))
            {
                var rigidbody = gameObject.AddComponent<Rigidbody>();
                rigidbody.isKinematic = true;
            }
        }

        protected virtual void InitializeTag() => tag = GameTags.Destructible;

        public virtual void Damage(int amount)
        {
            if (hitPoints == 0) return;
            if (Time.time <= m_lastHitTime + maxHitRate) return;
            if (hitPoints > 0) m_audio.PlayEffect(hitAudio);

            m_lastHitTime = Time.time;
            hitPoints = Mathf.Max(hitPoints - amount, 0);
            OnHit.Invoke();

            if (hitPoints == 0)
                StartCoroutine(DestroyRoutine());
        }

        protected virtual IEnumerator DestroyRoutine()
        {
            if (crackedObject)
            {
                regularObject.SetActive(false);
                crackedObject.SetActive(true);
            }

            m_audio.PlayEffect(breakingAudio);
            triggerCollider.enabled = false;
            OnDestruct.Invoke();

            if (disableOnBreak)
            {
                yield return m_waitForDisableDelay;
                gameObject.SetActive(false);
            }
        }

        protected virtual void Start()
        {
            InitializeWaits();
            InitializeRigidbody();
            InitializeTag();
        }
    }
}
