using UnityEngine;
using System.Collections;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Shaker")]
    public class Shaker : MonoBehaviour
    {
        [Header("常规设置")]
        public Transform target;

        public float shakeDuration = 0.1f;

        public float shakeMagnitude = 0.15f;

        protected Vector3 originalPosition;

        protected virtual void Awake()
        {
            originalPosition = target.localPosition;
        }

        public virtual void Shake()
        {
            if (!gameObject.activeSelf) return;

            StopAllCoroutines();
            StartCoroutine(ShakeCoroutine());
        }

        protected IEnumerator ShakeCoroutine()
        {
            float elapsedTime = 0f;

            while (elapsedTime < shakeDuration)
            {
                Vector3 shakeOffset = Random.insideUnitSphere * shakeMagnitude;
                target.localPosition = originalPosition + shakeOffset;

                elapsedTime += Time.deltaTime;
                yield return null;
            }

            target.localPosition = originalPosition;
        }
    }
}
