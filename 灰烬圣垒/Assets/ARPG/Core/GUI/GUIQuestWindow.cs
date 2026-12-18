using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(GUIWindow))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Quest Window")]
    public class GUIQuestWindow : MonoBehaviour
    {
        [Header("文本引用")]
        public Text title;

        public Text description;

        public Text objective;

        public Text rewards;

        [Header("操作引用")]
        public Button accept;

        public Button decline;

        protected GUIWindow m_window;

        public GUIWindow window
        {
            get
            {
                if (!m_window)
                    m_window = GetComponent<GUIWindow>();

                return m_window;
            }
        }

        public Quest quest { get; protected set; }

        protected bool m_callbacksInitialized;

        protected virtual void InitializeCallbacks()
        {
            if (m_callbacksInitialized) return;

            if (accept)
                accept.onClick.AddListener(Accept);
            else
                Debug.LogWarning($"{nameof(GUIQuestWindow)} is missing an Accept button reference.", this);

            if (decline)
                decline.onClick.AddListener(Decline);
            else
                Debug.LogWarning($"{nameof(GUIQuestWindow)} is missing a Decline button reference.", this);

            m_callbacksInitialized = true;
        }

        protected virtual void ClearCallbacks()
        {
            if (!m_callbacksInitialized) return;

            if (accept)
                accept.onClick.RemoveListener(Accept);

            if (decline)
                decline.onClick.RemoveListener(Decline);

            m_callbacksInitialized = false;
        }

        public virtual void Accept()
        {
            if (!quest) return;

            var manager = Game.instance.quests;

            if (manager == null)
            {
                Debug.LogWarning("Cannot accept quest because the current character quest manager is not initialized.", this);
                return;
            }

            if (!manager.ContainsQuest(quest))
                manager.AddQuest(quest);

            UpdateButtons();
            window.Hide();
        }

        public virtual void Decline() => window.Toggle();

        public virtual void SetQuest(Quest quest)
        {
            if (!quest) return;

            InitializeCallbacks();
            this.quest = quest;
            UpdateButtons();
            window.Show();
            UpdateTexts();
            UpdateButtons();
        }

        protected virtual void UpdateTexts()
        {
            title.text = quest.title;
            description.text = quest.description;
            objective.text = quest.objective;
            rewards.text = quest.GetRewardText();
        }

        protected virtual void UpdateButtons()
        {
            var canAccept = quest &&
                Game.instance.quests != null &&
                !Game.instance.quests.ContainsQuest(quest);

            if (accept)
                accept.interactable = canAccept;

            if (decline)
                decline.interactable = quest;
        }

        protected virtual void Awake() => InitializeCallbacks();
        protected virtual void Start() => InitializeCallbacks();
        protected virtual void OnEnable() => UpdateButtons();
        protected virtual void OnDestroy() => ClearCallbacks();
    }
}
