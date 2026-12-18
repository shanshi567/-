using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Level/Level Waypoints")]
    public class LevelWaypoints : Singleton<LevelWaypoints>
    {
        public List<Waypoint> waypoints;

        [Header("音频设置")]
        public AudioClip travelClip;

        protected WaitForSeconds m_waitForFadeInDelay;

        protected const float k_fadeInDelay = 0.2f;

        public bool traveling { get; protected set; }

        public Waypoint currentWaypoint { get; set; }

        protected Entity m_player => Level.instance.player;

        protected GUIWindow m_waypointWindow =>
            GUIWindowsManager.instance.waypointsWindow;

        public int currentWaypointIndex => currentWaypoint ? waypoints.IndexOf(currentWaypoint) : -1;

        protected virtual void InitializeWaits()
        {
            m_waitForFadeInDelay = new WaitForSeconds(k_fadeInDelay);
        }

        public virtual void TravelTo(Waypoint waypoint)
        {
            var spacePoint = waypoint.GetSpacePoint();

            traveling = true;
            m_player.controller.enabled = false;
            m_player.inputs.enabled = false;
            currentWaypoint = waypoint;
            m_waypointWindow.gameObject.SetActive(false);
            GameAudio.instance.PlayEffect(travelClip);

            StopAllCoroutines();

            Fader.instance.FadeOut(() =>
                StartCoroutine(TravelRoutine(spacePoint.position, spacePoint.rotation)));
        }

        protected IEnumerator TravelRoutine(Vector3 position, Quaternion rotation)
        {
            m_player.Teleport(position, rotation);

            yield return m_waitForFadeInDelay;

            m_waypointWindow.gameObject.SetActive(false);

            Fader.instance.FadeIn(() =>
            {
                m_player.controller.enabled = true;
                m_player.inputs.enabled = true;
                traveling = false;
            });
        }

        protected virtual void Start()
        {
            InitializeWaits();
        }
    }
}
