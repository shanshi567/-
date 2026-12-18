using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    public class QuestsManager
    {
        public System.Action<QuestInstance> onQuestAdded;

        public System.Action<QuestInstance> onProgressChanged;

        public System.Action<QuestInstance> onQuestCompleted;

        protected List<QuestInstance> m_quests = new List<QuestInstance>();

        public QuestInstance[] list => m_quests.ToArray();

        public virtual void SetQuests(QuestInstance[] quests)
        {
            m_quests = new List<QuestInstance>(quests);
        }

        public virtual void AddQuest(Quest quest)
        {
            if (ContainsQuest(quest)) return;

            m_quests.Add(new QuestInstance(quest));
            onQuestAdded?.Invoke(m_quests[m_quests.Count - 1]);
        }

      
        public virtual bool TryGetQuest(Quest quest, out QuestInstance instance)
        {
            instance = m_quests.Find(q => q.data == quest);
            return instance != null;
        }

        protected virtual void CompleteQuest(QuestInstance quest)
        {
            if (quest.completed) return;

            if (Level.instance.player)
                quest.Reward(Level.instance.player);

            quest.Complete();
            onQuestCompleted?.Invoke(quest);
        }

        public virtual bool ContainsQuest(Quest quest) =>
            m_quests.Exists((q) => q.data == quest);

        public virtual void ReachedScene(string scene)
        {
            foreach (var quest in m_quests)
            {
                if (quest.CanCompleteOnScene(scene))
                    CompleteQuest(quest);
            }
        }

        public virtual void AddProgress(string key)
        {
            foreach (var quest in m_quests)
            {
                if (quest.CanAddProgress(key))
                {
                    quest.progress++;
                    onProgressChanged?.Invoke(quest);

                    if (quest.progress == quest.data.targetProgress)
                        CompleteQuest(quest);
                }
            }
        }

        public virtual void Trigger(Quest quest)
        {
            if (!TryGetQuest(quest, out var instance)) return;

            if (instance.CanCompleteByTrigger())
                CompleteQuest(instance);
        }
    }
}
