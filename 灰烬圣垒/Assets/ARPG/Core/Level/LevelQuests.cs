using UnityEngine;
using UnityEngine.Events;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Game/Level Quests")]
    public class LevelQuests : Singleton<LevelQuests>
    {
        public UnityEvent<QuestInstance> onQuestAdded;
        public UnityEvent<QuestInstance> onProgressChanged;
        public UnityEvent<QuestInstance> onQuestCompleted;

        public QuestsManager quests => Game.instance.quests;

        protected QuestsManager m_quests;
        protected bool m_callbacksInitialized;

        protected virtual void InitializeCallbacks()
        {
            if (m_callbacksInitialized) return;

            if (onQuestAdded == null)
                onQuestAdded = new UnityEvent<QuestInstance>();

            if (onProgressChanged == null)
                onProgressChanged = new UnityEvent<QuestInstance>();

            if (onQuestCompleted == null)
                onQuestCompleted = new UnityEvent<QuestInstance>();

            m_quests = quests;

            if (m_quests == null) return;

            m_quests.onQuestAdded += onQuestAdded.Invoke;
            m_quests.onProgressChanged += onProgressChanged.Invoke;
            m_quests.onQuestCompleted += onQuestCompleted.Invoke;

            m_callbacksInitialized = true;
        }

        protected virtual void ClearCallbacks()
        {
            if (!m_callbacksInitialized || m_quests == null) return;

            m_quests.onQuestAdded -= onQuestAdded.Invoke;
            m_quests.onProgressChanged -= onProgressChanged.Invoke;
            m_quests.onQuestCompleted -= onQuestCompleted.Invoke;

            m_quests = null;
            m_callbacksInitialized = false;
        }

        protected virtual void Start() => InitializeCallbacks();
        protected virtual void OnDestroy() => ClearCallbacks();
    }
}
