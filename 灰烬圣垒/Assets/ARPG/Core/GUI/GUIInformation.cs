using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(GUIWindow))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Information")]
    public class GUIInformation : MonoBehaviour
    {
        public Text title;

        public Text text;

        public virtual void SetInformation(string title, string text)
        {
            this.title.text = title.ToUpper();
            this.text.text = text;
        }
    }
}
