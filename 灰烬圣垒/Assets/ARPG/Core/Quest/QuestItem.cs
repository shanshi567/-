using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Quest/Quest Item")]
    public class QuestItem : Interactive
    {
        [Header("任务物品设置")]
        public bool showOnlyWhenQuestIsActive = true;

        public string itemKey;

        protected virtual void InitializeCallbacks()
        {
            Game.instance.quests.onQuestAdded += _ => HandleActive();
        }

        protected virtual void HandleActive()
        {
            if (!showOnlyWhenQuestIsActive) return;

            gameObject.SetActive(false);

            if (!interactive) return;

            foreach (var quest in Game.instance.quests.list)
            {
                if (!quest.HasProgress()) continue;
                if (!quest.CanAddProgress(itemKey)) continue;

                gameObject.SetActive(true);
            }
        }

        protected override void OnInteract(object other)
        {
            if (!(other is Entity)) return;

            gameObject.SetActive(false);
            Game.instance.quests.AddProgress(itemKey);
        }

        protected override void Start()
        {
            base.Start();
            InitializeCallbacks();
            HandleActive();
        }
    }
}
