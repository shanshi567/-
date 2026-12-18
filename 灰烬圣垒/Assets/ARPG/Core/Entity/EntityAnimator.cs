using UnityEngine;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Entity))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/Entity/Entity Animator")]
    public class EntityAnimator : MonoBehaviour
    {
        [Header("默认设置")]
        public AnimatorOverrideController defaultAnimations;

        [Header("姿态覆盖设置")]
        public bool useStanceOverride;

        public AnimatorOverrideController oneHandSword;

        public AnimatorOverrideController twoHandSword;

        public AnimatorOverrideController swordAndShield;

        public AnimatorOverrideController dualWield;

        public AnimatorOverrideController bow;

        public AnimatorOverrideController crossbow;

        [Header("基础动画速度倍率")]
        public float baseAttackSpeed = 1;

        public float baseBlockSpeed = 1;

        public float baseStunSpeed = 1;

        protected Entity m_entity;
        protected Animator m_animator;

        protected AnimatorOverrideController m_overrides;
        protected AnimatorOverrideController m_stanceOverrides;

        protected int m_speedHash;
        protected int m_onAttackHash;
        protected int m_onMagicAttackHash;
        protected int m_onDieHash;
        protected int m_onBlockHash;
        protected int m_onStunnedHash;
        protected int m_attackSpeedHash;
        protected int m_blockSpeedHash;
        protected int m_stunSpeedHash;
        protected int m_comboIndexHash;

        protected const string k_attackClipName = "Attack Combo 1";
        protected const string k_comboBaseClipName = "Attack Combo ";
        protected const string k_skillClipName = "Skill Casting";
        protected const string k_blockClipName = "Blocking";
        protected const string k_stunClipName = "Stunned";

        protected virtual void InitializeEntity() => m_entity = GetComponent<Entity>();
        protected virtual void InitializeAnimator() => m_animator = GetComponentInChildren<Animator>();

        protected virtual void InitializeHashes()
        {
            m_speedHash = Animator.StringToHash("Speed");
            m_onAttackHash = Animator.StringToHash("On Attack");
            m_onMagicAttackHash = Animator.StringToHash("On Magic Attack");
            m_onDieHash = Animator.StringToHash("On Die");
            m_onBlockHash = Animator.StringToHash("On Block");
            m_onStunnedHash = Animator.StringToHash("On Stunned");
            m_attackSpeedHash = Animator.StringToHash("Attack Speed");
            m_blockSpeedHash = Animator.StringToHash("Block Speed");
            m_stunSpeedHash = Animator.StringToHash("Stun Speed");
            m_comboIndexHash = Animator.StringToHash("Combo Index");
        }

        protected virtual void InitializeTriggers()
        {
            m_entity.onAttack.AddListener(TriggerAttack);
            m_entity.onMagicAttack.AddListener(() => m_animator.SetTrigger(m_onMagicAttackHash));
            m_entity.onDie.AddListener(() => m_animator.SetTrigger(m_onDieHash));
            m_entity.onBlock.AddListener(() => m_animator.SetTrigger(m_onBlockHash));
            m_entity.onStunned.AddListener(() => m_animator.SetTrigger(m_onStunnedHash));
        }

        protected virtual void InitializeOverride()
        {
            m_overrides = new AnimatorOverrideController(m_animator.runtimeAnimatorController);
            m_stanceOverrides = new AnimatorOverrideController(m_animator.runtimeAnimatorController);
            m_animator.runtimeAnimatorController = m_overrides;
        }

        protected virtual void InitializeStance() => UpdateStance();
        protected virtual void InitializeSkill() => UpdateSkillOverride(m_entity.skills.current);

        protected virtual void InitializeCallbacks()
        {
            if (m_entity.items)
                m_entity.items.onChanged.AddListener(() =>
                {
                    UpdateStance();
                    UpdateSkillOverride(m_entity.skills.current);
                });

            m_entity.skills.onChanged.AddListener(UpdateSkillOverride);
            m_entity.onRevive.AddListener(ResetStateMachine);
        }

        public virtual void UpdateStance()
        {
            var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();

            defaultAnimations.GetOverrides(overrides);

            if (!useStanceOverride || !m_entity.items)
            {
                SetAnimationOverride(overrides);
                return;
            }

            if (m_entity.items.IsUsingBlade())
            {
                oneHandSword.GetOverrides(overrides);

                if (m_entity.items.GetRightBlade().IsTwoHanded())
                {
                    twoHandSword.GetOverrides(overrides);
                }
                else if (m_entity.items.IsUsingShield())
                {
                    swordAndShield.GetOverrides(overrides);
                }
                else if (m_entity.items.IsUsingBladeLeft())
                {
                    dualWield.GetOverrides(overrides);
                }
            }
            else if (m_entity.items.IsUsingBow())
            {
                if (m_entity.items.GetBow().IsBow())
                {
                    bow.GetOverrides(overrides);
                }
                else if (m_entity.items.GetBow().IsCrossBow())
                {
                    crossbow.GetOverrides(overrides);
                }
            }

            SetAnimationOverride(overrides);
        }

        public virtual void UpdateSkillOverride(Skill skill)
        {
            if (!skill) return;

            if (skill.useRegularAttackClip)
            {
                m_overrides[k_skillClipName] = m_stanceOverrides[k_attackClipName];
            }
            else if (skill.overrideClip)
            {
                m_overrides[k_skillClipName] = skill.overrideClip;
            }
            else
            {
                m_overrides[k_skillClipName] = m_stanceOverrides[k_skillClipName];
            }
        }

        public virtual void ResetStateMachine()
        {
            m_animator.Rebind();
            m_animator.Update(0);
        }

        public virtual void SetAnimationOverride(List<KeyValuePair<AnimationClip, AnimationClip>> overrides)
        {
            m_stanceOverrides.ApplyOverrides(overrides);
            m_overrides.ApplyOverrides(overrides);
        }

        protected virtual float GetAttackSpeed() => baseAttackSpeed + m_entity.stats.GetAnimationAttackSpeed();

        protected virtual float GetBlockSpeed() => baseBlockSpeed + m_entity.stats.GetAnimationBlockSpeed();

        protected virtual float GetStunSpeed() => baseStunSpeed + m_entity.stats.GetStunAnimationSpeed();

        public virtual float GetAttackAnimationLength()
        {
            var comboId = m_entity.comboIndex + 1;
            return m_overrides[k_comboBaseClipName + comboId].length / GetAttackSpeed();
        }

        public virtual float GetBlockAnimationLength() => m_overrides[k_blockClipName].length / GetBlockSpeed();

        public virtual float GetSkillAnimationLength() => m_overrides[k_skillClipName].length / GetAttackSpeed();

        public virtual float GetStunAnimationLength() => m_overrides[k_stunClipName].length / GetStunSpeed();

        protected virtual void HandleParameters()
        {
            m_animator.SetFloat(m_attackSpeedHash, GetAttackSpeed());
            m_animator.SetFloat(m_blockSpeedHash, GetBlockSpeed());
            m_animator.SetFloat(m_stunSpeedHash, GetStunSpeed());
            m_animator.SetFloat(m_speedHash, m_entity.lateralVelocity.magnitude);
        }

        protected virtual void TriggerAttack()
        {
            m_animator.SetTrigger(m_onAttackHash);
            m_animator.SetInteger(m_comboIndexHash, m_entity.comboIndex);
        }

        protected virtual void Start()
        {
            InitializeEntity();
            InitializeAnimator();
            InitializeHashes();
            InitializeTriggers();
            InitializeOverride();
            InitializeStance();
            InitializeSkill();
            InitializeCallbacks();
        }

        protected virtual void LateUpdate()
        {
            HandleParameters();
        }
    }
}
