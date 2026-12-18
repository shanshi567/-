using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Stats Manager")]
    public class GUIStatsManager : MonoBehaviour
    {
        [Header("界面文本")]
        public Text levelText;

        public Text availablePointsText;

        public Text currentExpText;

        public Text nextLevelExp;

        public Text damageText;

        public Text defenseText;

        public Text attackSpeedText;

        public Text maxHealthText;

        public Text maxManaText;

        public Text magicDamageText;

        [Header("界面属性")]
        public GUIStatsAttribute strength;

        public GUIStatsAttribute dexterity;

        public GUIStatsAttribute vitality;

        public GUIStatsAttribute energy;

        protected Entity m_entity;

        public event System.Action<int> onPointsChanged;

        protected int m_availablePoints;

        public int availablePoints
        {
            get
            {
                return m_availablePoints;
            }

            set
            {
                m_availablePoints = Mathf.Max(0, value);
                onPointsChanged?.Invoke(m_availablePoints);
                availablePointsText.text = m_availablePoints.ToString();
            }
        }

        protected virtual void InitializeEntity() => m_entity = Level.instance.player;

        protected virtual void InitializeCallbacks()
        {
            m_entity.stats.onLevelUp.AddListener(Refresh);
            m_entity.stats.onRecalculate.AddListener(Refresh);
            m_entity.stats.onExperienceChanged.AddListener(() =>
                currentExpText.text = m_entity.stats.experience.ToString());
        }

        protected virtual void InitializeTexts()
        {
            levelText.text = m_entity.stats.level.ToString();
            availablePointsText.text = m_availablePoints.ToString();
        }

        public virtual void Apply() => m_entity.stats.BulkDistribute(strength.distributedPoints,
            dexterity.distributedPoints, vitality.distributedPoints, energy.distributedPoints);

        public virtual void Refresh()
        {
            levelText.text = m_entity.stats.level.ToString();
            currentExpText.text = m_entity.stats.experience.ToString();
            nextLevelExp.text = m_entity.stats.nextLevelExp.ToString();
            damageText.text = $"{m_entity.stats.minDamage} - {m_entity.stats.maxDamage}";
            defenseText.text = m_entity.stats.defense.ToString();
            attackSpeedText.text = $"{m_entity.stats.attackSpeed.ToString()} / {Game.instance.maxAttackSpeed}";
            maxHealthText.text = m_entity.stats.maxHealth.ToString();
            maxManaText.text = m_entity.stats.maxMana.ToString();
            magicDamageText.text = $"{m_entity.stats.minMagicDamage} - {m_entity.stats.maxMagicDamage}";
            availablePoints = m_entity.stats.availablePoints;
            strength.Reset(m_entity.stats.strength);
            dexterity.Reset(m_entity.stats.dexterity);
            vitality.Reset(m_entity.stats.vitality);
            energy.Reset(m_entity.stats.energy);
        }

        protected virtual void Start()
        {
            InitializeEntity();
            InitializeCallbacks();
            InitializeTexts();
            Refresh();
        }
    }
}
