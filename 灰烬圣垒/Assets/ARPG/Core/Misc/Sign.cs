using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Sign")]
    public class Sign : Interactive
    {
        public string title = "新告示标题";

        [TextArea(5, 5)]
        public string text = "这里是文字说明。";

        protected GUIWindowsManager m_manager => GUIWindowsManager.instance;

        protected override void OnInteract(object other)
        {
            if (!(other is Entity)) return;

            ((Entity)other).StandStill();
            m_manager.informationWindow.Show();
            m_manager.GetInformation().SetInformation(title, text);
        }
    }
}
