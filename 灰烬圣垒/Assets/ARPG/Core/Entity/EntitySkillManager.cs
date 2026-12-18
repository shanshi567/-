using UnityEngine;
using UnityEngine.Events;
using System.Linq;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Entity/Entity Skill Manager")]
    public class EntitySkillManager : MonoBehaviour
    {
        public UnityEvent<Skill[]> onUpdatedSkills;
        public UnityEvent<Skill[]> onUpdatedEquippedSkills;
        public UnityEvent<Skill> onChanged;
        public UnityEvent<SkillInstance> onPerform;

        public List<Skill> skills;

        public bool autoEquipFirstSkill = true;

        public bool ignoreCoolDown;

        [Header("施法起点")]
        public Transform hands;

        public LayerMask skillGroundLayer;

        protected const float k_maxFloorDistance = 10f;
        protected const float k_floorOffset = 0.05f;
        protected const float k_mouseCenterOffset = 1f;

        protected Entity m_entity;

        public Skill this[int index] => skills[index];

        public int Count => skills.Count;

        public Skill current => currentInstance?.data;

        public int index { get; protected set; }

        public SkillInstance currentInstance { get; protected set; }

        public List<SkillInstance> equipped { get; set; }

        protected virtual void InitializeEntity() => m_entity = GetComponent<Entity>();

        protected virtual void InitializeSkills()
        {
            if (autoEquipFirstSkill)
            {
                EquipSkill(0);
            }
        }

        public virtual Skill[] ToArray() => skills.ToArray();

        public virtual bool IsAttack() => current is SkillAttack;

        public virtual bool CanUseSkill() =>
            current && (ignoreCoolDown || currentInstance.CanPerform()) &&
            (!current.useMana || m_entity.stats.mana >= current.manaCost) &&
            (!current.useBlood || m_entity.stats.health >= current.bloodCost) &&
            ValidRequiredWeapon();

        public virtual bool RequireTarget() => current && current.requireTarget;

        public virtual bool CanFaceDirection() => current && current.faceInterestDirection;

        public virtual SkillAttack GetSkillAttack() => (SkillAttack)current;

        public virtual void PerformSkill()
        {
            if (!CanUseSkill()) return;

            ConsumeMana();
            ConsumeBlood();
            HandleHealing();
            Cast();

            if (IsAttack() && current.AsAttack().useMeleeHitbox)
            {
                var skillDamage = m_entity.stats.GetSkillDamage(m_entity.skills.current, out var skillCritical);
                m_entity.hitbox.SetDamage(skillDamage, skillCritical);
                m_entity.hitbox.Toggle();
            }

            currentInstance.Perform();
            onPerform.Invoke(currentInstance);
        }

        protected virtual void ConsumeMana()
        {
            if (current.useMana)
            {
                m_entity.stats.mana = Mathf.Max(0, m_entity.stats.mana - current.manaCost);
            }
        }

        protected virtual void ConsumeBlood()
        {
            if (current.useBlood)
            {
                m_entity.stats.health = Mathf.Max(1, m_entity.stats.health - current.bloodCost);
            }
        }

        protected virtual void HandleHealing()
        {
            if (current.useHealing)
            {
                m_entity.stats.health += current.healingAmount;
            }
        }

        protected virtual GameObject Cast()
        {
            if (!current)
                return null;

            var spacePoint = GetCastOrigin();
            return current.Cast(m_entity, spacePoint.position, spacePoint.rotation);
        }

        public virtual bool TryLearnSkill(Skill skill)
        {
            if (skills.Contains(skill)) return false;

            skills.Add(skill);
            onUpdatedSkills.Invoke(skills.ToArray());

            return true;
        }

        public virtual bool TryLearnSkill(ItemSkill itemSkill)
        {
            if (!itemSkill?.skill || m_entity.stats.level < itemSkill.requiredLevel ||
                m_entity.stats.strength < itemSkill.requiredStrength ||
                m_entity.stats.energy < itemSkill.requiredEnergy)
                return false;

            return TryLearnSkill(itemSkill.skill);
        }

        public virtual void EquipSkill(int index)
        {
            if (index < 0 || index >= skills.Count || !skills[index]) return;

            if (equipped == null)
                equipped = new List<SkillInstance>();

            if (!equipped.Any((e) => e != null && e.data == skills[index]))
                equipped.Add(new SkillInstance(skills[index]));

            ChangeTo(equipped.FindIndex(e => e != null && e.data == skills[index]));
        }

        public virtual void SetEquippedSkills(Skill[] skills)
        {
            var list = new SkillInstance[skills.Length];

            for (int i = 0; i < skills.Length; i++)
                list[i] = skills[i] ? new SkillInstance(skills[i]) : null;

            equipped = new List<SkillInstance>(list);
            index = equipped.FindIndex(e => e != null && e.data == current);

            if (index >= 0)
                ChangeTo(index);
            else
            {
                currentInstance = null;
            }

            onUpdatedEquippedSkills?.Invoke(skills);
        }

        public virtual void ChangeTo(Skill skill)
        {
            var index = equipped.FindIndex(e => e != null && e.data == skill);
            ChangeTo(index);
        }

        public virtual void ChangeTo(int index)
        {
            if (index < 0 || index >= equipped.Count || equipped[index] == null) return;

            this.index = index;
            currentInstance = equipped[index];
            onChanged?.Invoke(current);
        }

        public virtual Skill[] GetEquippedSkills() => equipped.Select(e => e?.data).ToArray();

        protected virtual SpacePoint GetCastOrigin()
        {
            var position = transform.position;
            var rotation = transform.rotation;

            switch (current.castingOrigin)
            {
                default:
                case Skill.CastingOrigin.Center:
                    break;
                case Skill.CastingOrigin.Hands:
                    position = hands.transform.position;
                    rotation = hands.transform.rotation;
                    break;
                case Skill.CastingOrigin.Floor:
                    position = GetFloorPoint(transform.position);
                    break;
                case Skill.CastingOrigin.TargetCenter:
                    if (!CanReadTarget()) break;

                    if (m_entity.target)
                    {
                        position = m_entity.target.transform.position;
                        rotation = m_entity.target.transform.rotation;
                    }
                    else
                        position = GetMousePosition();
                    break;
                case Skill.CastingOrigin.TargetFloor:
                    if (!CanReadTarget()) break;

                    if (m_entity.target)
                    {
                        position = GetFloorPoint(m_entity.target.position);
                        rotation = m_entity.target.transform.rotation;
                    }
                    else
                        position = GetFloorPoint(GetMousePosition());
                    break;
            }

            return new(position, rotation);
        }

        protected virtual Vector3 GetFloorPoint(Vector3 from)
        {
            if (Physics.Raycast(from, Vector3.down, out var hit, k_maxFloorDistance))
                return hit.point + Vector3.up * k_floorOffset;

            return from;
        }

        protected virtual Vector3 GetMousePosition()
        {
            if (m_entity.inputs.MouseRaycast(out var hit, skillGroundLayer))
                return hit.point + Vector3.up * k_mouseCenterOffset;

            return m_entity.position;
        }

        protected virtual bool CanReadTarget() => m_entity.target || CompareTag(GameTags.Player);

        protected virtual bool ValidRequiredWeapon()
        {
            if (!IsAttack()) return true;

            switch (current.AsAttack().requiredWeapon)
            {
                default:
                case SkillAttack.RequiredWeapon.None:
                    return true;
                case SkillAttack.RequiredWeapon.Blade:
                    return m_entity.items.IsUsingBlade();
                case SkillAttack.RequiredWeapon.Bow:
                    return m_entity.items.IsUsingBow();
            }
        }

        protected virtual void Awake()
        {
            InitializeEntity();
            InitializeSkills();
        }
    }
}
