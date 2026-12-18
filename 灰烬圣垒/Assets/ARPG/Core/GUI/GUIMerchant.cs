using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Merchant")]
    public class GUIMerchant : MonoBehaviour
    {
        [Header("常规设置")]
        public UITab tabPrefab;

        public GUIInventory sectionPrefab;

        public ToggleGroup toggleGroup;

        [Header("容器引用")]
        public RectTransform sectionsContainer;

        public RectTransform tabsContainer;

        [Header("音频设置")]
        public AudioClip buyClip;

        public AudioClip sellClip;

        public AudioClip switchTabClip;

        protected Merchant m_merchant;
        protected Dictionary<string, GUIInventory> m_sections;

        protected Inventory m_playerInventory =>
            Level.instance.player.inventory.instance;

        protected GUIInventory m_playerGUIInventory =>
            GUIWindowsManager.instance.GetInventory();

        protected GameAudio m_audio => GameAudio.instance;

        protected virtual void InitializeSections()
        {
            m_sections = new Dictionary<string, GUIInventory>();

            var isFirstSection = true;

            foreach (var section in m_merchant.inventories)
            {
                var tab = Instantiate(tabPrefab, tabsContainer);
                var shopSection = Instantiate(sectionPrefab, sectionsContainer);

                shopSection.SetInventory(section.Value);
                shopSection.InitializeInventory();
                shopSection.gameObject.SetActive(isFirstSection);

                tab.text.text = section.Key;
                tab.toggle.isOn = isFirstSection;
                tab.toggle.group = toggleGroup;

                tab.toggle.onValueChanged.AddListener((value) =>
                {
                    shopSection.gameObject.SetActive(value);
                    m_audio?.PlayUiEffect(switchTabClip);
                });

                if (isFirstSection) isFirstSection = false;

                m_sections.Add(section.Key, shopSection);
            }
        }

        protected virtual void DestroySections()
        {
            foreach (Transform child in sectionsContainer)
                Destroy(child.gameObject);

            foreach (Transform child in tabsContainer)
                Destroy(child.gameObject);
        }

        public virtual void SetMerchant(Merchant merchant)
        {
            if (m_merchant == merchant) return;

            m_merchant = merchant;

            DestroySections();
            InitializeSections();
        }

        public virtual GUIInventory GetActiveSection()
        {
            foreach (var section in m_sections)
            {
                if (section.Value.gameObject.activeSelf)
                    return section.Value;
            }

            return null;
        }

        public virtual GUIInventory GetBuyBackSection()
        {
            if (!m_sections.ContainsKey(m_merchant.buyBackTitle))
                return null;

            return m_sections[m_merchant.buyBackTitle];
        }

        public virtual bool TryBuy(GUIItem item)
        {
            var price = item.item.GetSellPrice();
            var buyBackSection = GetBuyBackSection();

            if (m_playerGUIInventory.Contains(item) &&
                !m_playerGUIInventory.TryRemove(item))
            {
                m_audio.PlayDeniedSound();
                return false;
            }

            if (!buyBackSection ||
                !buyBackSection.TryAutoInsert(item))
                Destroy(item.gameObject);

            m_playerInventory.money += price;
            m_audio.PlayUiEffect(buyClip);
            return true;
        }

        public virtual bool TrySell(GUIItem item)
        {
            var section = GetActiveSection();
            var price = item.item.GetPrice();

            if (m_playerInventory.money < price ||
                !m_playerGUIInventory.TryAutoInsert(item))
            {
                m_audio.PlayDeniedSound();
                return false;
            }

            section.TryRemove(item);
            m_playerInventory.money -= price;
            m_audio.PlayUiEffect(sellClip);
            return true;
        }

        protected virtual void OnDisable() =>
            GUIWindowsManager.instance.inventoryWindow.Hide();
    }
}
