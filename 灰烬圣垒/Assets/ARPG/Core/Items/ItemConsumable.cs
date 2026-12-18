using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    public abstract class ItemConsumable : Item
    {
        [Header("消耗品设置")]
        public AudioClip consumeSound;

        public ParticleSystem consumeParticles;

        public Vector3 particleOffset;

        public virtual void Consume(Entity entity)
        {
            if (consumeParticles)
            {
                var particlePosition = entity.position + particleOffset;
                Instantiate(consumeParticles, particlePosition, Quaternion.identity).Play();
            }

            if (consumeSound)
                GameAudio.instance?.PlayEffect(consumeSound);
        }
    }
}
