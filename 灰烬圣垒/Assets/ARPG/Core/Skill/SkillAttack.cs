using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Skill Attack", menuName = "PLAYER TWO/ARPG Project/Skills/Skill Attack")]
    public class SkillAttack : Skill
    {
        public enum DamageMode { Regular, Magic }

        public enum RequiredWeapon { None, Blade, Bow }

        [Header("攻击设置")]
        public bool useMeleeHitbox;

        public float minAttackDistance;

        public RequiredWeapon requiredWeapon;

        [Header("伤害设置")]
        public DamageMode damageMode = DamageMode.Magic;

        public int minDamage;

        public int maxDamage;

        public virtual int GetDamage() => Random.Range(minDamage, maxDamage);
    }
}
