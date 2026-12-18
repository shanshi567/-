using UnityEngine;
using System.Collections;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Entity))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/Entity/Entity Feedback")]
    public class EntityFeedback : MonoBehaviour
    {
        [Header("伤害飘字")]
        public GameObject damageText;

        public Vector3 damageTextOffset = new(0, 1, 0);

        [Header("受伤粒子特效")]
        public ParticleSystem damageParticle;

        public ParticleSystem criticalDamageParticle;

        [Header("受伤音效")]
        public AudioClip[] damageAudios;

        public AudioClip[] criticalDamageAudios;

        [Header("受伤闪烁")]
        public bool flashOnDamage = true;

        public Color damageColor = Color.red;

        public SkinnedMeshRenderer[] meshRenderers;

        [Header("升级")]
        public AudioClip levelUpAudio;

        public ParticleSystem levelUpParticle;

        protected Entity m_entity;

        protected bool m_isFlashing;

        protected const float k_flashDuration = 0.25f;

        protected GameAudio m_audio => GameAudio.instance;

        protected virtual void InitializeEntity()
        {
            m_entity = GetComponent<Entity>();
            m_entity.onDamage.AddListener(OnEntityDamage);
            m_entity.stats.onLevelUp.AddListener(OnLevelUp);
        }

        protected virtual void OnEntityDamage(int amount, Vector3 _, bool critical)
        {
            InstantiateDamageText(amount, critical);
            PlayDamageParticle(critical);
            PlayDamageAudio(critical);
            FlashDamageColor();
        }

        protected virtual void OnLevelUp()
        {
            m_audio.PlayEffect(levelUpAudio);
            levelUpParticle?.Play();
        }

        protected virtual void InstantiateDamageText(int amount, bool critical)
        {
            var origin = transform.position + damageTextOffset;
            var instance = Instantiate(damageText, origin, Quaternion.identity);

            if (instance.TryGetComponent(out DamageText text))
            {
                text.target = transform;
                text.SetText(amount, critical);
            }
        }

        protected virtual void PlayDamageParticle(bool critical)
        {
            if (critical)
            {
                if (criticalDamageParticle)
                    criticalDamageParticle.Play();

                return;
            }

            if (damageParticle)
                damageParticle.Play();
        }

        protected virtual void PlayDamageAudio(bool critical)
        {
            if (critical)
            {
                PlayRandomAudio(criticalDamageAudios);
                return;
            }

            PlayRandomAudio(damageAudios);
        }

        protected virtual void PlayRandomAudio(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0)
                return;

            var clip = clips[Random.Range(0, clips.Length)];
            m_audio.PlayEffect(clip);
        }

        protected virtual void FlashDamageColor()
        {
            if (!flashOnDamage || m_isFlashing)
                return;

            foreach (var meshRenderer in meshRenderers)
            {
                StartCoroutine(FlashColorRoutine(meshRenderer.material));
            }
        }

        protected virtual IEnumerator FlashColorRoutine(Material material)
        {
            var elapsedTime = 0f;
            var flashColor = damageColor;
            var initialColor = material.color;

            m_isFlashing = true;

            while (elapsedTime < k_flashDuration)
            {
                elapsedTime += Time.deltaTime;
                var t = elapsedTime / k_flashDuration;
                material.color = Color.Lerp(flashColor, initialColor, t);
                yield return null;
            }

            material.color = initialColor;
            m_isFlashing = false;
        }

        protected virtual void Start()
        {
            InitializeEntity();
        }
    }
}
