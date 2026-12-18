using UnityEngine;

namespace PLAYERTWO.ARPGProject
{
    [RequireComponent(typeof(Collider))]
    public abstract class Collectible : Interactive
    {
        [Header("界面名称设置")]
        public GUICollectibleName guiName;

        public Color nameColor = Color.white;

        protected virtual void InitializeCanvas()
        {
            var gui = Instantiate(guiName);
            gui.SetCollectible(this, nameColor);
        }

        protected override void InitializeTag() => tag = GameTags.Collectible;

        public virtual void Collect(object other) => Destroy(gameObject);

        protected override void OnInteract(object other)
        {
            if (other is Entity && TryCollect((other as Entity).inventory.instance))
                Collect(other);
        }

        public abstract string GetName();

        protected abstract bool TryCollect(Inventory inventory);

        protected override void Start()
        {
            base.Start();
            InitializeCanvas();
        }
    }
}
