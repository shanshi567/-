using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Entity/Entity Stats Manager")]
    public partial class EntityStatsManager : MonoBehaviour
    {
        public UnityEvent onLevelUp;
        public UnityEvent onRecalculate;
        public UnityEvent onHealthChanged;
        public UnityEvent onManaChanged;
        public UnityEvent onExperienceChanged;

        [Header("常规设置")]
        public int level = 1;

        public int strength = 20;

        public int dexterity = 15;

        public int vitality = 15;

        public int energy = 10;

        [Header("连招设置")]
        public bool alwaysUseBaseComboStats;

        public int baseMaxCombos = 1;

        public float baseTimeToStopCombo = 1f;

        public float baseNextComboDelay = 0.1f;

        [Header("机器人设置")]
        public bool canGainExperience = true;

        public bool infiniteHealth;

        public bool infiniteMana;

        public bool immuneToStun;

        protected int m_health;
        protected int m_mana;
        protected int m_experience;

        public bool initialized { get; protected set; }

        public int nextLevelExp { get; protected set; }

        public int availablePoints { get; protected set; }

        public int maxHealth { get; protected set; }

        public int maxMana { get; protected set; }

        public int minDamage { get; protected set; }

        public int maxDamage { get; protected set; }

        public int minMagicDamage { get; protected set; }

        public int maxMagicDamage { get; protected set; }

        public int maxCombos { get; protected set; }

        public float timeToStopCombo { get; protected set; }

        public float nextComboDelay { get; protected set; }

        public int defense { get; protected set; }

        public int attackSpeed { get; protected set; }

        public float criticalChance { get; protected set; }

        public float chanceToBlock { get; protected set; }

        public int blockSpeed { get; protected set; }

        public float stunChance { get; protected set; }

        public int stunSpeed { get; protected set; }

        public int experience
        {
            get { return m_experience; }

            protected set
            {
                m_experience = value;
                onExperienceChanged?.Invoke();
            }
        }

        public int health
        {
            get
            {
                if (infiniteHealth)
                    return maxHealth;
                return m_health;
            }

            set
            {
                m_health = Mathf.Clamp(value, 0, maxHealth);
                onHealthChanged?.Invoke();
            }
        }

        public int mana
        {
            get
            {
                if (infiniteMana)
                    return maxMana;

                return m_mana;
            }

            set
            {
                m_mana = Mathf.Clamp(value, 0, maxMana);
                onManaChanged?.Invoke();
            }
        }

        protected EntityItemManager m_items;
        protected EntitySkillManager m_skills;
        protected ItemFinalAttributes m_additionalAttributes;
        protected List<Entity> m_defeatedEntities = new();

        protected bool m_isUsingWeapon => m_items && m_items.IsUsingWeapon();

        public virtual void Initialize()
        {
            if (initialized) return;

            InitializeItems();
            InitializeSkills();
            Recalculate();
            Revitalize();

            initialized = true;
        }

        protected virtual void InitializeItems()
        {
            m_items = GetComponent<EntityItemManager>();

            if (m_items)
                m_items.onChanged.AddListener(Recalculate);
        }

        protected virtual void InitializeSkills() => m_skills = GetComponent<EntitySkillManager>();

        public virtual void BulkUpdate(int level, int strength, int dexterity,
            int vitality, int energy, int availablePoints, int experience)
        {
            this.level = level;
            this.strength = strength;
            this.dexterity = dexterity;
            this.vitality = vitality;
            this.energy = energy;
            this.availablePoints = availablePoints;
            this.experience = experience;
            Recalculate();
        }

        public virtual void BulkDistribute(int strength, int dexterity, int vitality, int energy)
        {
            this.strength += strength;
            this.dexterity += dexterity;
            this.vitality += vitality;
            this.energy += energy;
            this.availablePoints -= strength + dexterity + vitality + energy;
            Recalculate();
        }

        public virtual float GetHealthPercent() => health / (float)maxHealth;

        public virtual float GetManaPercent() => mana / (float)maxMana;

        public virtual float GetExperiencePercent() => experience / (float)nextLevelExp;

        public virtual int GetDamage(out bool critical) =>
            (int)(GetCriticalMultiplier(out critical) * GetFinalDamage());

        public virtual int GetSkillDamage(Skill skill, out bool critical) =>
            (int)(GetCriticalMultiplier(out critical) * GetSkillDamage(skill));

        public virtual float GetAnimationAttackSpeed() =>
            attackSpeed / (float)Game.instance.maxAttackSpeed;

        public virtual float GetAnimationBlockSpeed() =>
            blockSpeed / (float)Game.instance.maxBlockSpeed;

        public virtual float GetStunAnimationSpeed() => stunSpeed / (float)Game.instance.maxStunSpeed;

        protected virtual int GetFinalDamage() =>
            (int)(Random.Range(minDamage, maxDamage) * m_additionalAttributes.damageMultiplier);

        protected virtual int GetFinalMagicDamage() =>
            (int)(Random.Range(minMagicDamage, maxMagicDamage) * m_additionalAttributes.damageMultiplier);

        protected virtual int GetSkillDamage(Skill skill)
        {
            if (!skill || !skill.IsAttack()) return 0;

            var damage = skill.AsAttack().GetDamage();

            switch (skill.AsAttack().damageMode)
            {
                default:
                case SkillAttack.DamageMode.Regular:
                    damage += GetFinalDamage();
                    break;
                case SkillAttack.DamageMode.Magic:
                    damage += GetFinalMagicDamage();
                    break;
            }

            return damage;
        }

        protected virtual int GetItemsMaxCombos()
        {
            if (alwaysUseBaseComboStats || !m_isUsingWeapon)
                return baseMaxCombos;

            return m_items.GetWeapon().maxCombos;
        }

        protected float GetTimeToStopCombo()
        {
            if (alwaysUseBaseComboStats || !m_isUsingWeapon)
                return baseTimeToStopCombo;

            return m_items.GetWeapon().timeToStopCombo;
        }

        protected float GetNextComboDelay()
        {
            if (alwaysUseBaseComboStats || !m_isUsingWeapon)
                return baseNextComboDelay;

            return m_items.GetWeapon().nextComboDelay;
        }

        protected virtual MinMax GetItemsDamage()
        {
            if (!m_items) return MinMax.Zero;

            return m_items.GetDamage();
        }

        protected virtual int GetItemsDefense()
        {
            if (!m_items) return 0;

            return m_items.GetDefense();
        }

        protected virtual int GetItemsAttackSpeed()
        {
            if (!m_items) return 0;

            return m_items.GetAttackSpeed();
        }

        protected virtual float GetItemsChanceToBlock()
        {
            if (!m_items)
                return 0;

            return m_items.GetChanceToBlock();
        }

        protected virtual void SetAdditionalAttributes()
        {
            m_additionalAttributes = m_items ? m_items.GetFinalAttributes() : new();
        }

        protected virtual float GetCriticalMultiplier(out bool success)
        {
            success = Random.value > 1 - criticalChance;
            return success ? Game.instance.criticalMultiplier : 1;
        }

        public virtual void Recalculate()
        {
            SetAdditionalAttributes();

            var magicDamage = CalculateMagicDamage();
            var damage = CalculateDamage();

            nextLevelExp = CalculateNextLevelExperience();
            maxHealth = CalculateMaxHealth();
            maxMana = CalculateMaxMana();
            minDamage = damage.min;
            maxDamage = damage.max;
            maxCombos = GetItemsMaxCombos();
            timeToStopCombo = GetTimeToStopCombo();
            nextComboDelay = GetNextComboDelay();
            attackSpeed = CalculateAttackSpeed();
            minMagicDamage = magicDamage.min;
            maxMagicDamage = magicDamage.max;
            criticalChance = CalculateCriticalChance();
            chanceToBlock = CalculateChanceToBlock();
            blockSpeed = CalculateBlockSpeed();
            defense = CalculateDefense();
            stunChance = CalculateStunChance();
            stunSpeed = CalculateStunSpeed();
            health = Mathf.Min(health, maxHealth);
            mana = Mathf.Min(mana, maxMana);
            onRecalculate?.Invoke();
        }

        public virtual void Revitalize()
        {
            ResetHealth();
            ResetMana();
        }

        public virtual void ResetHealth() => health = maxHealth;

        public virtual void ResetMana() => mana = maxMana;

        public virtual void LevelUp()
        {
            while (experience >= nextLevelExp)
            {
                level++;
                experience -= nextLevelExp;
                availablePoints += Game.instance.levelUpPoints;
                nextLevelExp = CalculateNextLevelExperience();
            }

            Recalculate();
            Revitalize();

            onLevelUp?.Invoke();
        }

        public virtual void AddExperience(int amount)
        {
            if (!canGainExperience) return;

            experience += amount;

            if (experience >= nextLevelExp)
                LevelUp();
        }

        public virtual void ResetExperience() => experience = 0;

        public virtual void OnDefeatEntity(Entity other)
        {
            if (m_defeatedEntities.Contains(other))
                return;

            m_defeatedEntities.Add(other);
            AddExperience(Game.instance.baseEnemyDefeatExperience * other.stats.level);
        }

        protected virtual void Start() => Initialize();
    }
}
