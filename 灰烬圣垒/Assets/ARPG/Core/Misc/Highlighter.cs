using UnityEngine;
using UnityEngine.Events;
using System.Collections.Generic;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Highlighter")]
    public class Highlighter : MonoBehaviour
    {
        public UnityEvent<bool> onSetHighlight;

        [Header("高亮设置")]
        [Range(0f, 1f)]
        public float maxIntensity = 1f;

        public string propertyName = "_Emission";

        public bool highlighted { get; protected set; }

        protected List<Renderer> m_renderers;
        protected MaterialPropertyBlock m_properties;

        protected virtual void InitializeRenderers()
        {
            m_renderers = new List<Renderer>(GetComponentsInChildren<Renderer>());
            m_properties = new MaterialPropertyBlock();
        }

        protected virtual void SetMaterialsEmission(float value)
        {
            foreach (var renderer in m_renderers)
            {
                renderer.GetPropertyBlock(m_properties);

                if (m_properties != null)
                {
                    m_properties.SetFloat(propertyName, value);
                    renderer.SetPropertyBlock(m_properties);
                }
            }
        }

        public virtual void SetHighlight(bool value)
        {
            if (highlighted == value || m_renderers == null) return;

            SetMaterialsEmission(value ? maxIntensity : 0);
            highlighted = value;
            onSetHighlight.Invoke(value);
        }

        protected virtual void Start() => InitializeRenderers();
    }
}
