using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Button))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Quest Button")]
    public class GUIQuestButton : MonoBehaviour
    {
        public Text title;

        public Text progress;

        public GameObject completed;

        [Header("音频设置")]
        public AudioClip clickClip;

        protected Button m_button;
        protected QuestInstance m_quest;

        protected virtual void InitializeButton()
        {
            m_button = GetComponent<Button>();

            m_button.onClick.AddListener(() =>
            {
                ShowQuestWindow();
                GameAudio.instance.PlayUiEffect(clickClip);
            });
        }

        protected virtual void InitializeCallbacks()
        {
            LevelQuests.instance.onProgressChanged.AddListener(OnProgressChanged);
            LevelQuests.instance.onQuestCompleted.AddListener(OnQuestCompleted);
        }

        protected virtual void ShowQuestWindow() =>
            GUIWindowsManager.instance.quest.SetQuest(m_quest.data);

        protected virtual void UpdateProgress()
        {
            if (m_quest == null) return;

            progress.gameObject.SetActive(m_quest.HasProgress());

            if (progress.gameObject.activeSelf)
                progress.text = $"Progress: {m_quest.GetProgressText()}";
        }

        public virtual void SetQuest(QuestInstance quest)
        {
            if (quest == null) return;

            m_quest = quest;
            title.text = m_quest.data.title;
            completed.gameObject.SetActive(quest.completed);

            UpdateProgress();
        }

        protected virtual void OnProgressChanged(QuestInstance quest)
        {
            if (m_quest != quest) return;

            UpdateProgress();
        }

        protected virtual void OnQuestCompleted(QuestInstance quest)
        {
            if (m_quest != quest) return;

            completed.gameObject.SetActive(true);
        }

        protected virtual void Start()
        {
            InitializeButton();
            InitializeCallbacks();
        }
    }
}
