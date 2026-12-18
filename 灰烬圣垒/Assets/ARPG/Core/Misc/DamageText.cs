using UnityEngine;
using UnityEngine.UI;

namespace PLAYERTWO.ARPGProject
{
    [AddComponentMenu("PLAYER TWO/ARPG Project/Misc/Damage Text")]
    public class DamageText : MonoBehaviour
    {
        [Header("文本设置")]
        public Text damageText;

        public string missText = "未命中";

        [Header("颜色设置")]
        public Color missColor = Color.white;

        public Color regularColor = Color.yellow;

        public Color criticalColor = Color.red;

        protected float m_lifeTime;

        public Transform target { get; set; }

        public virtual void SetText(int damage, bool critical)
        {
            damageText.text = damage > 0 ? damage.ToString() : missText;
            damageText.color = GetColor(damage, critical);
        }

        protected virtual Color GetColor(int damage, bool critical)
        {
            if (damage <= 0) return missColor;

            return critical ? criticalColor : regularColor;
        }

        protected virtual void LateUpdate()
        {
            if (m_lifeTime > 0.5f)
            {
                Destroy(this.gameObject);
            }

            m_lifeTime += Time.deltaTime;
            transform.position += Vector3.up * Time.deltaTime;
        }
    }
}
