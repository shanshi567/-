using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Collider))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Portal")]
    public class Portal : MonoBehaviour
    {
        public string scene;

        [Header("出口坐标")]
        public bool setNextSceneCoordinates;

        public Vector3 exitPosition;

        public Vector3 exitRotation;

        protected Collider m_collider;

        protected virtual void Start()
        {
            m_collider = GetComponent<Collider>();
            m_collider.isTrigger = true;
        }

        protected virtual void OnTriggerEnter()
        {
            if (setNextSceneCoordinates)
                GameScenes.instance.SetNextSceneCoordinates(exitPosition, exitRotation);

            GameScenes.instance.LoadScene(scene, true);
        }
    }
}
