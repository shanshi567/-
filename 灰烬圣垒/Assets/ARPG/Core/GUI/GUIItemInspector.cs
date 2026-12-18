using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Item Inspector")]
    public class GUIItemInspector : GUIInspector<GUIItemInspector>
    {
        [Header("容器")]
        public GameObject attributesContainer;

        public GameObject additionalAttributesContainer;

        public GameObject potionDescriptionContainer;

        [Header("文本")]
        public Text itemPriceText;

        public Text itemName;

        public Text potionDescription;

        public Text attributesText;

        public Text additionalAttributesText;

        [Header("颜色设置")]
        public Color regularColor = new Color(1, 1, 1, 1);

        public Color invalidColor = new Color(1, 0, 0, 1);

        public Color attentionColor = new Color(1, 1, 0, 1);

        public Color specialColor = GameColors.LightBlue;

        protected CanvasGroup m_group;
        protected ItemInstance m_item;
        protected GUIItem m_guiItem;

        protected Entity m_entity;

        protected System.Action updateHandler;

        protected virtual void InitializeEntity() => m_entity = Level.instance.player;

        protected virtual void InitializeCanvasGroup()
        {
            m_group = GetComponent<CanvasGroup>();
            m_group.blocksRaycasts = false;
        }

        protected virtual void InitializeInstance()
        {
            updateHandler = () => UpdateAll();
            Hide();
        }

        public virtual void Show(GUIItem item)
        {
            if (item == null || gameObject.activeSelf) return;

            m_guiItem = item;
            m_item = item.item;
            m_item.onChanged += updateHandler;
            gameObject.SetActive(true);
            m_rect.SetAsLastSibling();
            UpdateAll();
            FadIn();
        }

        public virtual void Hide()
        {
            if (m_item != null)
                m_item.onChanged -= updateHandler;

            gameObject.SetActive(false);
        }

        protected virtual void UpdateAll()
        {
            UpdatePriceText();
            UpdateItemName();
            UpdatePotionDescription();
            UpdateAttributes();
            UpdateAdditionalAttributes();
        }

        protected virtual void UpdatePriceText()
        {
            itemPriceText.gameObject.SetActive(
                GUIWindowsManager.instance.merchantWindow.isOpen);

            if (itemPriceText.gameObject.activeSelf)
            {
                var buying = m_guiItem.onMerchant;
                var price = buying ? m_item.GetPrice() : m_item.GetSellPrice();
                var prefix = buying ? "购买" : "出售";
                itemPriceText.text = $"{prefix}:  {price.ToString()}";
            }
        }

        protected virtual void UpdateItemName()
        {
            itemName.text = m_item.data.name;
            itemName.color = regularColor;

            if (m_item.IsSkill() || m_item.GetAttributesCount() > 0)
                itemName.color = specialColor;
        }

        protected virtual void UpdateAttributes()
        {
            attributesContainer.SetActive(m_item.IsEquippable() || m_item.IsSkill());

            if (attributesContainer.activeSelf)
                attributesText.text = m_item.Inspect(m_entity.stats, attentionColor, invalidColor);
        }

        protected virtual void UpdatePotionDescription()
        {
            potionDescriptionContainer.SetActive(m_item.IsPotion());

            if (potionDescriptionContainer.activeSelf)
            {
                potionDescription.text = "";

                if (m_item.GetPotion().healthAmount > 0)
                    potionDescription.text += $"增加生命值 {m_item.GetPotion().healthAmount} 点。";

                if (m_item.GetPotion().manaAmount > 0)
                {
                    if (potionDescription.text.Length > 0)
                        potionDescription.text += "\n";

                    potionDescription.text += $"增加法力值 {m_item.GetPotion().manaAmount} 点。";
                }
            }
        }

        protected virtual void UpdateAdditionalAttributes()
        {
            var text = m_item.attributes?.Inspect();

            if (text == null || text.Length == 0)
            {
                additionalAttributesContainer.SetActive(false);
                return;
            }

            additionalAttributesContainer.SetActive(true);
            additionalAttributesText.text = text;
        }

        protected virtual void Start()
        {
            InitializeEntity();
            InitializeCanvasGroup();
            InitializeInstance();
        }
    }
}
