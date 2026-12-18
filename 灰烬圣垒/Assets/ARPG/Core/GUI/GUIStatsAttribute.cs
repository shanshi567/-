using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Stats Attribute")]
    public class GUIStatsAttribute : MonoBehaviour
    {
        public Text pointsText;

        public Button addButton;

        public Button removeButton;

        [Header("音频设置")]
        public AudioClip addPointClip;

        public AudioClip removePointClip;

        protected GUIStatsManager m_stats;

        public GUIStatsManager stats
        {
            get
            {
                if (!m_stats)
                    m_stats = GetComponentInParent<GUIStatsManager>();

                return m_stats;
            }
        }

        public int distributedPoints { get; set; }

        public int currentPoints { get; set; }

        protected GameAudio m_audio => GameAudio.instance;

        public virtual void Reset(int currentPoints)
        {
            distributedPoints = 0;
            this.currentPoints = currentPoints;

            if (stats.availablePoints > 0)
                addButton.interactable = true;

            removeButton.interactable = false;
            UpdateText();
        }

        public virtual void AddPoint()
        {
            distributedPoints += 1;
            stats.availablePoints -= 1;
            removeButton.interactable = true;
            m_audio.PlayUiEffect(addPointClip);

            if (this.stats.availablePoints == 0)
                addButton.interactable = false;

            UpdateText();
        }

        public virtual void SubPoint()
        {
            distributedPoints -= 1;
            stats.availablePoints += 1;
            addButton.interactable = true;
            m_audio.PlayUiEffect(removePointClip);

            if (distributedPoints == 0)
                removeButton.interactable = false;

            UpdateText();
        }

        public virtual void SetCurrentPoints(int points)
        {
            currentPoints = points;
        }

        public virtual void UpdateText()
        {
            pointsText.text = (currentPoints + distributedPoints).ToString();
        }

        protected virtual void Start()
        {
            stats.onPointsChanged += (availablePoints) =>
            {
                addButton.interactable = availablePoints > 0;
            };

            addButton.onClick.AddListener(AddPoint);
            removeButton.onClick.AddListener(SubPoint);

            if (stats.availablePoints == 0)
                addButton.interactable = false;

            if (distributedPoints == 0)
                removeButton.interactable = false;

            UpdateText();
        }
    }
}
