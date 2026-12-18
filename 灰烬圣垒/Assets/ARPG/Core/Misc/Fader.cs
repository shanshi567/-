using UnityEngine;
using System.Collections;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(CanvasGroup))]
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Fader")]
    public class Fader : Singleton<Fader>
    {
        public float duration = 0.5f;

        protected CanvasGroup m_group;

        public virtual void FadeOut() => FadeOut(() => { });

        public virtual void FadeIn() => FadeIn(() => { });

        public virtual void FadeOut(System.Action onFinished)
        {
            m_group.blocksRaycasts = true;
            StopAllCoroutines();
            StartCoroutine(AlphaRoutine(0, 1, onFinished));
        }

        public virtual void FadeIn(System.Action onFinished)
        {
            StopAllCoroutines();

            StartCoroutine(AlphaRoutine(1, 0, () =>
            {
                m_group.blocksRaycasts = false;
                onFinished.Invoke();
            }));
        }

        protected IEnumerator AlphaRoutine(float from, float to, System.Action onFinished)
        {
            var time = 0f;

            m_group.alpha = from;

            while (time < duration)
            {
                time += Time.deltaTime;
                m_group.alpha = Mathf.Lerp(from, to, time / duration);
                yield return null;
            }

            m_group.alpha = to;
            onFinished?.Invoke();
        }

        protected override void Awake()
        {
            m_group = GetComponent<CanvasGroup>();
            m_group.alpha = 0;
            m_group.blocksRaycasts = false;
        }
    }
}
