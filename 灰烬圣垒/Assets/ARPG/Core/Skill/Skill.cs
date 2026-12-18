using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Skill", menuName = "PLAYER TWO/ARPG Project/Skills/Skill")]
    public class Skill : ScriptableObject
    {
        public enum CastingOrigin { Center, Hands, Floor, TargetCenter, TargetFloor }

        [Header("常规设置")]
        public Sprite icon;

        public AudioClip sound;

        public float coolDown;

        [Header("施法设置")]
        public GameObject castObject;

        public CastingOrigin castingOrigin;

        [Header("目标设置")]
        public bool requireTarget = true;

        public bool faceInterestDirection = true;

        [Header("动画设置")]
        public bool useRegularAttackClip;

        public AnimationClip overrideClip;

        [Header("法力值设置")]
        public bool useMana = true;

        public int manaCost;

        [Header("血液特效设置")]
        public bool useBlood;

        public int bloodCost;

        [Header("治疗设置")]
        public bool useHealing;

        public int healingAmount;

        public virtual bool IsAttack() => this is SkillAttack;

        public virtual SkillAttack AsAttack() => (SkillAttack)this;

        public virtual GameObject Cast(Entity caster, Vector3 position, Quaternion rotation)
        {
            if (!castObject) return null;

            var instance = Instantiate(castObject, position, rotation);

            if (instance.TryGetComponent(out Projectile projectile))
            {
                var damage = caster.stats.GetSkillDamage(caster.skills.current, out var critical);
                projectile.SetDamage(caster, damage, critical, caster.targetTags);
            }
            else if (instance.TryGetComponent(out SkillParticle hitbox))
                hitbox.SetSkills(caster, caster.skills.current);

            return instance;
        }
    }
}
