using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Windows Manager")]
    public class GUIWindowsManager : Singleton<GUIWindowsManager>
    {
        public GUISkillsManager skills;

        public GUIStatsManager stats;

        public GUIWindow inventoryWindow;

        public GUIQuestWindow quest;

        public GUIQuestLog questLog;

        public GUIBlacksmith blacksmith;

        public GUIWindow stashWindow;

        public GUIWindow merchantWindow;

        public GUIWindow waypointsWindow;

        public GUIWindow informationWindow;

        [Header("音频设置")]
        public AudioClip openClip;

        public AudioClip closeClip;

        protected GameAudio m_audio => GameAudio.instance;

        public GUIPlayerInventory GetInventory()
        {
            if (!inventoryWindow) return null;

            return inventoryWindow.GetComponent<GUIPlayerInventory>();
        }

        public GUIMerchant GetMerchant()
        {
            if (!merchantWindow) return null;

            return merchantWindow.GetComponent<GUIMerchant>();
        }

        public GUIInformation GetInformation()
        {
            if (!informationWindow) return null;

            return informationWindow.GetComponent<GUIInformation>();
        }

        protected virtual void Start()
        {
            var windows = GetComponentsInChildren<GUIWindow>(true);

            foreach (var window in windows)
            {
                window.onOpen.AddListener(() => m_audio?.PlayUiEffect(openClip));
                window.onClose.AddListener(() => m_audio?.PlayUiEffect(closeClip));
            }
        }
    }
}
