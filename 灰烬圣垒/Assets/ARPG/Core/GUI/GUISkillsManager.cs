using UnityEngine;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Skill Manager")]
    public class GUISkillsManager : MonoBehaviour
    {
        public GameObject availableSkillsContainer;

        public GameObject equippedSkillsContainer;

        protected GUISkillSlot[] m_availableSkillsSlots;
        protected GUISkillSlot[] m_equippedSkillsSlots;

        protected List<Skill> m_availableSkills;
        protected List<Skill> m_equippedSkills;

        protected Entity m_entity;

        protected virtual void InitializeEntity() => m_entity = Level.instance.player;

        protected virtual void InitializeSlots()
        {
            m_availableSkillsSlots = availableSkillsContainer.GetComponentsInChildren<GUISkillSlot>();
            m_equippedSkillsSlots = equippedSkillsContainer.GetComponentsInChildren<GUISkillSlot>();
        }

        protected virtual void InitializeLists()
        {
            m_availableSkills = new List<Skill>(new Skill[m_availableSkillsSlots.Length]);
            m_equippedSkills = new List<Skill>(new Skill[m_equippedSkillsSlots.Length]);

            for (int i = 0; i < m_equippedSkillsSlots.Length; i++)
            {
                var index = i;
                m_equippedSkillsSlots[i].OnDropSKill += (skill) => EquipSkill(index, skill);
            }
        }

        protected virtual void InitializeCallbacks()
        {
            m_entity.skills.onUpdatedSkills.AddListener(_ => Refresh());
            m_entity.skills.onUpdatedEquippedSkills.AddListener(_ => Refresh());

            for (int i = 0; i < m_availableSkillsSlots.Length; i++)
            {
                var index = i;

                if (i < m_equippedSkillsSlots.Length)
                {
                    m_equippedSkillsSlots[i].onIconDoubleClick.AddListener(() =>
                        RemoveSkill(index));
                }

                m_availableSkillsSlots[i].onIconDoubleClick.AddListener(() =>
                    EquipSkill(m_availableSkillsSlots[index].skill));
            }
        }

        public virtual void SetAvailableSkills(Skill[] skills)
        {
            for (int i = 0; i < m_availableSkillsSlots.Length; i++)
            {
                if (i >= skills.Length)
                {
                    m_availableSkills[i] = null;
                    m_availableSkillsSlots[i].SetSkill(null);
                    continue;
                }

                m_availableSkills[i] = skills[i];
                m_availableSkillsSlots[i].SetSkill(m_availableSkills[i], true);
            }
        }

        public virtual void SetEquippedSkills(Skill[] skills)
        {
            for (int i = 0; i < m_equippedSkillsSlots.Length; i++)
            {
                if (i >= skills.Length)
                {
                    m_equippedSkills[i] = null;
                    m_equippedSkillsSlots[i].SetSkill(null);
                    continue;
                }

                m_equippedSkills[i] = skills[i];
                m_equippedSkillsSlots[i].SetSkill(m_equippedSkills[i], true);
            }
        }

        public virtual void EquipSkill(Skill skill)
        {
            if (m_equippedSkills.Contains(skill)) return;

            for (int i = 0; i < m_equippedSkillsSlots.Length; i++)
            {
                if (!m_equippedSkills[i])
                {
                    EquipSkill(i, skill);
                    break;
                }
            }
        }

        public virtual void RemoveSkill(int index)
        {
            if (index < 0 || index >= m_equippedSkills.Count) return;

            m_equippedSkills[index] = null;
            RefreshEquippedSkills();
        }

        public virtual void EquipSkill(int index, Skill skill)
        {
            if (m_equippedSkills.Contains(skill))
            {
                var i = m_equippedSkills.IndexOf(skill);

                if (m_equippedSkills[index])
                {
                    m_equippedSkills[i] = m_equippedSkills[index];
                }
                else
                {
                    m_equippedSkills[i] = null;
                }
            }

            m_equippedSkills[index] = skill;
            RefreshEquippedSkills();
        }

        public virtual void RefreshEquippedSkills()
        {
            for (int i = 0; i < m_equippedSkillsSlots.Length; i++)
            {
                if (i >= m_equippedSkills.Count)
                {
                    m_equippedSkillsSlots[i].SetSkill(null);
                    continue;
                }

                m_equippedSkillsSlots[i].SetSkill(m_equippedSkills[i], true);
            }
        }

        public virtual void Refresh()
        {
            SetAvailableSkills(m_entity.skills.ToArray());
            SetEquippedSkills(m_entity.skills.GetEquippedSkills());
        }

        public virtual void Apply()
        {
            m_entity.skills.SetEquippedSkills(m_equippedSkills.ToArray());
        }

        protected virtual void Start()
        {
            InitializeEntity();
            InitializeSlots();
            InitializeLists();
            InitializeCallbacks();
            Refresh();
        }
    }
}
