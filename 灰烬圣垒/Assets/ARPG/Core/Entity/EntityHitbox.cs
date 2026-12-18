using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Collider))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/Entity/Entity Hitbox")]
    public class EntityHitbox : MonoBehaviour
    {
        [Header("设置")]
        public bool incrementCombo;

        public float defaultToggleDuration = 0.1f;

        protected int m_damage;
        protected bool m_critical;

        protected Entity m_entity;
        protected Entity m_otherEntity;
        protected Destructible m_destructible;
        protected Collider m_collider;

        protected Dictionary<int, WaitForSeconds> m_waitForToggles = new();

        protected virtual void InitializeEntity() => m_entity = GetComponentInParent<Entity>();

        protected virtual void InitializeCollider()
        {
            m_collider = GetComponent<Collider>();
            m_collider.isTrigger = true;
        }

        public virtual void SetDamage(int amount, bool critical)
        {
            m_damage = amount;
            m_critical = critical;
        }

        public void Toggle() => Toggle(defaultToggleDuration);

        public void Toggle(float duration)
        {
            var milliseconds = (int)(duration * 1000);

            if (!m_waitForToggles.ContainsKey(milliseconds))
                m_waitForToggles.Add(milliseconds, new WaitForSeconds(duration));

            StartCoroutine(ToggleRoutine(m_waitForToggles[milliseconds]));
        }

        protected virtual void HandleCombo()
        {
            if (incrementCombo && m_entity.stats.maxCombos > 1)
                m_entity.IncrementCombo();
        }

        public IEnumerator ToggleRoutine(WaitForSeconds waitForSeconds)
        {
            m_collider.enabled = true;
            yield return waitForSeconds;
            m_collider.enabled = false;
        }

        protected virtual void HandleEntityAttack(Collider other)
        {
            if (GameTags.InTagList(other, m_entity.targetTags) &&
                other.TryGetComponent(out m_otherEntity))
            {
                HandleCombo();
                m_otherEntity.Damage(m_entity, m_damage, m_critical);
                m_collider.enabled = false;
            }
        }

        protected virtual void HandleDestructibleAttack(Collider other)
        {
            if (m_entity.CompareTag(GameTags.Player) &&
                other.CompareTag(GameTags.Destructible) &&
                other.TryGetComponent(out m_destructible))
            {
                HandleCombo();
                m_destructible.Damage(m_damage);
                m_collider.enabled = false;
            }
        }

        protected virtual void Start()
        {
            InitializeEntity();
            InitializeCollider();
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            if (other.transform == m_entity.transform) return;

            HandleEntityAttack(other);
            HandleDestructibleAttack(other);
        }
    }
}
