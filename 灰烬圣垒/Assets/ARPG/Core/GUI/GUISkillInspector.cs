using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Skill Inspector")]
    public class GUISkillInspector : GUIInspector<GUISkillInspector>
    {
        public Text skillName;

        public Text manaCost;

        public Text bloodCost;

        public Text damage;

        public Text damageMode;

        public Text effectDescription;

        protected bool m_visible = true;

        protected CanvasGroup m_group;
        protected Skill m_skill;

        protected virtual string GetDamageModeText(SkillAttack.DamageMode mode)
        {
            switch (mode)
            {
                default:
                case SkillAttack.DamageMode.Regular:
                    return "物理";
                case SkillAttack.DamageMode.Magic:
                    return "魔法";
            }
        }

        protected virtual void InitializeCanvasGroup()
        {
            if (!TryGetComponent(out m_group))
                m_group = gameObject.AddComponent<CanvasGroup>();

            m_group.blocksRaycasts = false;
        }

        public virtual void Show(Skill skill)
        {
            if (!skill || gameObject.activeSelf) return;

            m_skill = skill;
            gameObject.SetActive(true);
            UpdateAll();
            FadIn();
        }

        public virtual void Hide()
        {
            if (!gameObject.activeSelf) return;

            gameObject.SetActive(false);
        }

        protected virtual void UpdateAll()
        {
            UpdateSkillName();
            UpdateManaCost();
            UpdateBloodCost();
            UpdateDamage();
            UpdateEffect();
        }

        protected virtual void UpdateSkillName() => skillName.text = m_skill.name;

        protected virtual void UpdateManaCost()
        {
            manaCost.gameObject.SetActive(m_skill.useMana);

            if (manaCost.gameObject.activeSelf)
                manaCost.text = $"法力消耗：{m_skill.manaCost.ToString()}";
        }

        protected virtual void UpdateBloodCost()
        {
            bloodCost.gameObject.SetActive(m_skill.useBlood);

            if (bloodCost.gameObject.activeSelf)
                bloodCost.text = $"生命消耗：{m_skill.bloodCost}";
        }

        protected virtual void UpdateDamage()
        {
            damage.gameObject.SetActive(m_skill.IsAttack());
            damageMode.gameObject.SetActive(m_skill.IsAttack());

            if (damage.gameObject.activeSelf)
                damage.text = $"伤害：{m_skill.AsAttack().minDamage} ~ {m_skill.AsAttack().maxDamage}";

            if (damageMode.gameObject.activeSelf)
                damageMode.text = $"伤害类型：{GetDamageModeText(m_skill.AsAttack().damageMode)}";
        }

        protected virtual void UpdateEffect()
        {
            effectDescription.gameObject.SetActive(m_skill.useHealing);

            if (effectDescription.gameObject.activeSelf)
                effectDescription.text = $"恢复生命 {m_skill.healingAmount} 点";
        }

        protected virtual void Start()
        {
            InitializeCanvasGroup();
            Hide();
        }
    }
}
