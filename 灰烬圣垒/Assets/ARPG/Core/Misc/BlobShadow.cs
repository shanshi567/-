using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Blob Shadow")]
    public class BlobShadow : MonoBehaviour
    {
        [Header("圆形投影设置")]
        public Transform source;

        public float maxGroundDistance = 10f;

        public float groundOffset = 0.01f;

        public LayerMask groundLayer = 1 << 0;

        protected virtual void LateUpdate()
        {
            if (source == null)
                return;

            var colliding = Physics.Raycast(source.position, Vector3.down,
                out RaycastHit hit, maxGroundDistance, groundLayer);

            if (colliding)
            {
                transform.position = hit.point + Vector3.up * groundOffset;

                if (!gameObject.activeSelf)
                    gameObject.SetActive(true);
            }
            else if (gameObject.activeSelf)
                gameObject.SetActive(false);
        }
    }
}
