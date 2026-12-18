using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [CreateAssetMenu(fileName = "New Quest", menuName = "PLAYER TWO/ARPG Project/Quest/Quest")]
    public class Quest : ScriptableObject
    {
        public enum CompletingMode { ReachScene, Progress, Trigger }

        [Header("主要设置")]
        public string title;

        [TextArea(5, 5)]
        public string description;

        public string objective;

        public int targetProgress;

        public CompletingMode completingMode;

        [Header("奖励设置")]
        public int experience;

        public int coins;

        public QuestItemReward[] items;

        [Header("成长设置")]
        public string destinationScene;

        public string progressKey;

        public bool hasReward => experience > 0 || coins > 0 || items.Length > 0;

        public bool IsReachScene() => completingMode == CompletingMode.ReachScene;

        public bool IsProgress() => completingMode == CompletingMode.Progress;

        public bool IsTrigger() => completingMode == CompletingMode.Trigger;

        public bool IsDestinationScene(string scene) => scene.CompareTo(destinationScene) == 0;

        public bool IsProgressKey(string key) => progressKey.CompareTo(key) == 0;

        public string GetRewardText()
        {
            var text = "";

            if (!hasReward) return "无";
            if (experience > 0) text += $"{experience} 经验";
            if (coins > 0) text += $"\n{coins} 金币";

            foreach (var item in items)
                if (item.data)
                    text += $"\n{item.data.name}";

            return text;
        }
    }
}
