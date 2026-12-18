using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    public class SkillInstance
    {
        public Skill data { get; protected set; }

        protected float m_lastPerformTime;

        public SkillInstance(Skill data)
        {
            this.data = data;
        }

        public virtual void Perform() => m_lastPerformTime = Time.time;

        public virtual bool CanPerform() =>
            m_lastPerformTime == 0 ||
            Time.time >= m_lastPerformTime + data.coolDown;
    }
}
