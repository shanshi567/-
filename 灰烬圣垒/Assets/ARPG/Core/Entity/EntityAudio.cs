using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Entity))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/Entity/Entity Audio")]
    public class EntityAudio : MonoBehaviour
    {
        public AudioClip[] hitClips;

        public AudioClip[] criticalHitClips;

        public AudioClip[] dieClips;

        public AudioClip[] meleeAttackClips;

        public AudioClip[] targetSetClips;

        public AudioClip[] blockClips;

        public AudioClip[] stunClips;

        protected Entity m_entity;
        protected AudioClip m_tempClip;

        protected GameAudio m_audio => GameAudio.instance;

        protected virtual void InitializeEntity() => m_entity = GetComponent<Entity>();

        protected virtual void InitializeCallbacks()
        {
            m_entity.onDamage.AddListener((amount, source, critical) => OnDamage(critical));
            m_entity.onPerformAttack.AddListener(OnPerformAttack);
            m_entity.onTargetSet.AddListener(OnTargetSet);
            m_entity.onDie.AddListener(OnDie);
            m_entity.onBlock.AddListener(() => PlayRandomClip(blockClips));
            m_entity.onStunned.AddListener(() => PlayRandomClip(stunClips));
        }

        public virtual void PlayClip(AudioClip audioClip)
        {
            if (audioClip)
                m_audio.PlayEffect(audioClip);
        }

        protected void PlayRandomClip(AudioClip[] clips)
        {
            if (TryGetRandomClip(clips, out m_tempClip))
                PlayClip(m_tempClip);
        }

        protected bool TryGetRandomClip(AudioClip[] clips, out AudioClip clip)
        {
            clip = null;

            if (clips != null && clips.Length > 0)
                clip = clips[Random.Range(0, clips.Length)];

            return clip != null;
        }

        protected virtual void OnDamage(bool critical)
        {
            if (critical)
                PlayRandomClip(criticalHitClips);
            else
                PlayRandomClip(hitClips);
        }

        protected virtual void OnPerformAttack(EntityAttackType attackType)
        {
            switch (attackType)
            {
                default:
                    PlayRandomClip(meleeAttackClips);
                    break;
                case EntityAttackType.Weapon:
                    PlayRandomClip(m_entity.items.GetWeapon().attackClips);
                    break;
                case EntityAttackType.Skill:
                    PlayClip(m_entity.skills.current?.sound);
                    break;
            }
        }

        protected virtual void OnTargetSet()
        {
            if (m_entity.target != null)
                PlayRandomClip(targetSetClips);
        }

        protected virtual void OnDie() => PlayRandomClip(dieClips);

        protected virtual void Awake()
        {
            InitializeEntity();
            InitializeCallbacks();
        }
    }
}
