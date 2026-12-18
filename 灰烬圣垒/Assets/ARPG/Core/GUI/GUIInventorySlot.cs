using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Image))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Inventory Slot")]
    public class GUIInventorySlot : MonoBehaviour
    {
        public enum State { Free, Occupied }

        [Header("颜色设置")]
        public Color regular = Color.white;

        public Color occupied = GameColors.HalfBack;

        public Color invalid = GameColors.LightRed;

        public Color valid = GameColors.LightBlue;

        protected State m_state;
        protected Image m_image;

        public virtual void SetFree() => m_state = State.Free;

        public virtual void SetOccupied() => m_state = State.Occupied;

        public virtual void Reset()
        {
            m_image.color = m_state == State.Occupied ? occupied : regular;
        }

        public virtual void HighlightValid() => m_image.color = valid;

        public virtual void HighlightInvalid() => m_image.color = invalid;

        protected virtual void Awake() => m_image = GetComponent<Image>();
    }
}
