using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Button))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/GUI/GUI Waypoint")]
    public class GUIWaypoint : MonoBehaviour
    {
        public Text title;

        public Waypoint waypoint { get; protected set; }

        public Button button { get; protected set; }

        protected virtual void InitializeButton()
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(OnClick);
        }

        public virtual void SetWaypoint(Waypoint waypoint)
        {
            if (this.waypoint == waypoint) return;

            this.waypoint = waypoint;
            title.text = this.waypoint.title;
        }

        protected virtual void OnClick()
        {
            if (!waypoint) return;

            LevelWaypoints.instance.TravelTo(waypoint);
        }

        protected virtual void Awake() => InitializeButton();
    }
}
