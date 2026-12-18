using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Quest HUD")]
    public class GUIQuestHUD : MonoBehaviour
    {
        [Header("文本引用")]
        public Text status;

        public Text title;

        public Text objective;

        [Header("显示设置")]
        public float showDuration = 0.25f;

        public float hideDuration = 1f;

        public float hideDelay = 3f;

        [Header("状态提示")]
        public string newQuestStatus = "新任务";

        public string questCompletedStatus = "任务完成";

        [Header("音频设置")]
        public AudioClip questAccepted;

        public AudioClip questCompleted;

        protected CanvasGroup m_group;

        protected WaitForSeconds m_waitForHideDelay;

        protected GameAudio m_audio => GameAudio.instance;

        protected virtual void InitializeWaits()
        {
            m_waitForHideDelay = new WaitForSeconds(hideDelay);
        }

        protected virtual void InitializeCanvasGroup()
        {
            if (!TryGetComponent(out m_group))
                m_group = gameObject.AddComponent<CanvasGroup>();

            m_group.alpha = 0;
        }

        protected virtual void InitializeCallbacks()
        {
            LevelQuests.instance.onQuestAdded.AddListener(OnQuestAdded);
            LevelQuests.instance.onQuestCompleted.AddListener(onQuestCompleted);
        }

        protected virtual void OnQuestAdded(QuestInstance quest)
        {
            m_audio.PlayUiEffect(questAccepted);
            UpdateTexts(quest, newQuestStatus);
            StopAllCoroutines();
            StartCoroutine(ShowRoutine());
        }

        protected virtual void onQuestCompleted(QuestInstance quest)
        {
            m_audio.PlayUiEffect(questCompleted);
            UpdateTexts(quest, questCompletedStatus);
            StopAllCoroutines();
            StartCoroutine(ShowRoutine());
        }

        protected virtual void UpdateTexts(QuestInstance quest, string status)
        {
            this.status.text = status;
            title.text = quest.data.title;
            objective.text = quest.data.objective;
        }

        protected IEnumerator ShowRoutine()
        {
            for (float timer = 0; timer < showDuration;)
            {
                timer += Time.deltaTime;
                m_group.alpha = Mathf.Lerp(0, 1, timer / showDuration);
                yield return null;
            }

            yield return m_waitForHideDelay;

            for (float timer = 0; timer < hideDuration;)
            {
                timer += Time.deltaTime;
                m_group.alpha = Mathf.Lerp(1, 0, timer / hideDuration);
                yield return null;
            }

            m_group.alpha = 0;
        }

        protected virtual void Start()
        {
            InitializeWaits();
            InitializeCanvasGroup();
            InitializeCallbacks();
        }
    }
}
