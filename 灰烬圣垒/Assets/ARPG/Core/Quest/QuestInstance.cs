using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    public class QuestInstance
    {
        public Quest data;

        protected int m_progress;

        public int progress
        {
            get { return m_progress; }

            set
            {
                if (!data.IsProgress()) return;

                m_progress = Mathf.Clamp(value, 0, data.targetProgress);
            }
        }

        public bool completed { get; protected set; }

        public QuestInstance(Quest data)
        {
            this.data = data;
        }

        public QuestInstance(Quest data, int progress, bool completed)
        {
            this.data = data;
            this.completed = completed;
            this.progress = progress;
        }

        public virtual void Complete()
        {
            if (completed) return;

            completed = true;
        }

        public virtual bool CanCompleteOnScene(string scene) =>
            !completed && data.IsProgress() && data.IsDestinationScene(scene);

        public virtual bool CanAddProgress(string key) =>
            !completed && data.IsProgress() && data.IsProgressKey(key);

        public virtual bool CanCompleteByTrigger() => !completed && data.IsTrigger();

        public virtual bool HasProgress() => data.IsProgress();

        public virtual string GetProgressText() => $"{progress} / {data.targetProgress}";

        public virtual void Reward(Entity entity)
        {
            if (!entity) return;

            if (entity.stats)
                entity.stats.AddExperience(data.experience);

            if (entity.inventory)
            {
                entity.inventory.instance.money += data.coins;

                foreach (var item in data.items)
                {
                    entity.inventory.instance.TryAddItem(item.CreateItemInstance());
                }
            }
        }
    }
}
