using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    public abstract class GUISlot : MonoBehaviour
    {
        [Header("槽位属性")]
        public Text keyText;

        protected virtual void Awake()
        {
#if UNITY_ANDROID || UNITY_IOS
            keyText?.gameObject.SetActive(false);
#endif
        }
    }
}
