using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Quest/Quest Giver")]
    public class QuestGiver : Interactive
    {
        public Quest[] quests;

        public virtual Quest CurrentQuest()
        {
            foreach (var quest in quests)
            {
                if (!Game.instance.quests
                    .TryGetQuest(quest, out var instance) ||
                    !instance.completed)
                    return quest;
            }

            return null;
        }

        protected override void OnInteract(object _)
        {
            var current = CurrentQuest();

            if (!current) return;

            GUIWindowsManager.instance.quest.SetQuest(current);
        }
    }
}
