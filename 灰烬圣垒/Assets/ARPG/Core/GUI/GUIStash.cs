using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Stash")]
    public class GUIStash : GUIInventory
    {
        [Header("储物箱设置")]
        public int stashIndex;

        [Header("存入设置")]
        public Button depositButton;

        public InputField depositField;

        public GUIWindow depositWindow;

        [Header("取出设置")]
        public Button withdrawButton;

        public InputField withdrawField;

        public GUIWindow withdrawWindow;

        [Header("音频设置")]
        public AudioClip showClip;

        public AudioClip depositClip;

        public AudioClip withdrawClip;

        protected GUIWindow m_window;

        protected EntityInventory m_playerInventory => Level.instance.player.inventory;
        protected GUIInventory m_playerInventoryGUI => GUIWindowsManager.instance.GetInventory();

        protected virtual void InitializeWindow()
        {
            m_window = GetComponentInParent<GUIWindow>();
        }

        protected virtual void InitializeActions()
        {
            depositButton.onClick.AddListener(OnDeposit);
            withdrawButton.onClick.AddListener(OnWithdraw);
        }

        protected virtual void OnDeposit()
        {
            var amount = int.Parse(depositField.text);

            if (m_playerInventory.instance.money < amount) return;

            m_playerInventory.instance.money -= amount;
            m_inventory.money += amount;
            depositWindow.Hide();
            PlayAudio(depositClip);
        }

        protected virtual void OnWithdraw()
        {
            var amount = int.Parse(withdrawField.text);

            if (m_inventory.money < amount) return;

            m_inventory.money -= amount;
            m_playerInventory.instance.money += amount;
            withdrawWindow.Hide();
            PlayAudio(withdrawClip);
        }

        protected virtual void Start()
        {
            SetInventory(GameStash.instance.GetInventory(stashIndex));
            InitializeWindow();
            InitializeInventory();
            InitializeActions();
        }

        protected virtual void OnEnable()
        {
            m_audio.PlayUiEffect(showClip);
            m_playerInventoryGUI.GetComponent<GUIWindow>()?.Show();
        }

        protected virtual void OnDisable()
        {
            depositWindow.Hide();
            withdrawWindow.Hide();

            if (!m_window.isOpen)
                m_playerInventoryGUI.GetComponent<GUIWindow>()?.Hide();
        }
    }
}
