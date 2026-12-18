using UnityEngine;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Collider))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Projectile")]
    public class Projectile : MonoBehaviour
    {
        public float maxDistance = 15f;

        protected int m_damage;
        protected bool m_critical;
        protected List<string> m_targets;

        protected Vector3 m_origin;

        protected Entity m_entity;
        protected Entity m_otherEntity;
        protected Destructible m_destructible;

        public virtual void SetDamage(Entity entity, int damage, bool critical, List<string> targets)
        {
            m_entity = entity;
            m_damage = damage;
            m_critical = critical;
            m_targets = new List<string>(targets);
        }

        protected virtual void Update()
        {
            transform.position += transform.forward * 15f * Time.deltaTime;

            if (Vector3.Distance(m_origin, transform.position) >= maxDistance)
                Destroy(gameObject);
        }

        protected virtual void OnEnable() => m_origin = transform.position;

        protected virtual void HandleEntityAttack(Collider other)
        {
            if (GameTags.InTagList(other, m_targets) &&
                other.TryGetComponent(out m_otherEntity))
            {
                gameObject.SetActive(false);
                m_otherEntity.Damage(m_entity, m_damage, m_critical);
                Destroy(gameObject);
            }
        }

        protected virtual void HandleDestructibleAttack(Collider other)
        {
            if (m_entity.CompareTag(GameTags.Player) &&
                other.CompareTag(GameTags.Destructible) &&
                other.TryGetComponent(out m_destructible))
            {
                m_destructible.Damage(m_damage);
                Destroy(gameObject);
            }
        }

        protected virtual void OnTriggerEnter(Collider other)
        {
            HandleEntityAttack(other);
            HandleDestructibleAttack(other);
        }
    }
}
