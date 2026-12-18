using UnityEngine;
using UnityEngine.Events;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Collider))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Waypoint")]
    public class Waypoint : MonoBehaviour
    {
        public UnityEvent onActive;

        [Header("传送点设置")]
        public bool autoActive = true;

        public float activationRadius = 10f;

        public string title = "新传送点";

        protected float m_startTime;
        protected bool m_active = false;
        protected Collider m_collider;

        protected const float k_triggerActivationDelay = 0.1f;

        protected LevelRespawner m_respawner => LevelRespawner.instance;
        protected LevelWaypoints m_waypoints => LevelWaypoints.instance;

        public bool active
        {
            get { return m_active; }

            set
            {
                if (!m_active && value)
                    onActive.Invoke();

                m_active = value;
            }
        }

        protected Entity m_player => Level.instance.player;

        public virtual SpacePoint GetSpacePoint()
        {
            var position = transform.position;
            position += Vector3.up * m_player.controller.height * 0.5f;
            return new(position, transform.rotation);
        }

        protected virtual void Start()
        {
            m_collider = GetComponent<Collider>();
            m_collider.isTrigger = true;
            m_startTime = Time.time;
        }

        protected virtual void Update()
        {
            var distance = Vector3.Distance(m_player.position, transform.position);

            if (distance <= activationRadius)
            {
                m_waypoints.currentWaypoint = this;

                if (!active && autoActive)
                    active = true;
            }
        }

        protected virtual bool CanTrigger() => active && !m_waypoints.traveling &&
            !m_respawner.isRespawning && Time.time > k_triggerActivationDelay;

        protected virtual void OnTriggerEnter(Collider other)
        {
            if (!CanTrigger() || !other.CompareTag(GameTags.Player))
                return;

            m_player.StandStill();
            m_player.inputs.LockMoveDirection();
            m_waypoints.currentWaypoint = this;
            GUIWindowsManager.instance.waypointsWindow.Show();
        }
    }
}
