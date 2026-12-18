using System;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    public class EntityStateMachine
    {
        protected Entity m_entity;
        protected EntityState m_current;

        protected Dictionary<Type, EntityState> m_states = new Dictionary<Type, EntityState>();

        public EntityState current => m_current;

        public EntityStateMachine(Entity entity)
        {
            m_entity = entity;
        }

        public virtual void AddState(EntityState state)
        {
            var type = state.GetType();

            if (!m_states.ContainsKey(type))
            {
                m_states.Add(type, state);
            }
        }

        public virtual void ChangeTo<T>(bool changeToSelf = false) where T : EntityState
        {
            if (!changeToSelf && m_current is T) return;

            var type = typeof(T);

            if (!m_states.ContainsKey(type))
            {
                m_states.Add(type, (EntityState)Activator.CreateInstance(type));
            }

            m_current?.Exit(m_entity);
            m_current = m_states[type];
            m_current.Enter(m_entity);
        }

        public virtual bool IsCurrent<T>() where T : EntityState => m_current is T;

        public virtual void HandleStep()
        {
            if (m_current != null)
            {
                m_current.Step(m_entity);
            }
        }
    }
}
