using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Button))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/UI/UI Character")]
    public class UICharacterButton : MonoBehaviour
    {
        public Text nameText;

        public Text levelText;
        public UnityEvent<CharacterInstance> onSelect;

        [Header("选中颜色")]
        public Color normalBackgroundColor = new Color(0.45f, 0.45f, 0.45f, 0.72f);
        public Color highlightedBackgroundColor = new Color(0.75f, 0.64f, 0.55f, 0.95f);
        public Color selectedBackgroundColor = Color.white;
        public Color pressedBackgroundColor = new Color(0.9f, 0.25f, 0.18f, 1f);
        public Color normalNameColor = new Color(0.78f, 0.78f, 0.78f, 1f);
        public Color normalLevelColor = new Color(0.64f, 0.64f, 0.64f, 1f);
        public Color selectedTextColor = Color.white;

        protected Button m_button;
        protected bool m_selected;

        public CharacterInstance character { get; protected set; }

        protected virtual void InitializeButton()
        {
            m_button = GetComponent<Button>();
            m_button.onClick.AddListener(() => onSelect.Invoke(character));
            ApplySelectionState();
        }

        public virtual void SetCharacter(CharacterInstance character)
        {
            this.character = character;
            nameText.text = this.character.name;
            levelText.text = $"等级 {this.character.stats.initialLevel.ToString()}";
        }

        public virtual void SetInteractable(bool value) => SetSelected(!value);

        public virtual void SetSelected(bool value)
        {
            m_selected = value;
            ApplySelectionState();
        }

        protected virtual void ApplySelectionState()
        {
            if (!m_button)
                m_button = GetComponent<Button>();

            m_button.interactable = true;

            var colors = m_button.colors;
            colors.normalColor = m_selected ? selectedBackgroundColor : normalBackgroundColor;
            colors.highlightedColor = m_selected ? selectedBackgroundColor : highlightedBackgroundColor;
            colors.pressedColor = m_selected ? selectedBackgroundColor : pressedBackgroundColor;
            colors.selectedColor = m_selected ? selectedBackgroundColor : highlightedBackgroundColor;
            colors.disabledColor = normalBackgroundColor;
            m_button.colors = colors;

            if (m_button.targetGraphic)
                m_button.targetGraphic.color = colors.normalColor;

            if (nameText)
                nameText.color = m_selected ? selectedTextColor : normalNameColor;

            if (levelText)
                levelText.color = m_selected ? selectedTextColor : normalLevelColor;
        }

        protected virtual void Awake() => InitializeButton();
    }
}
