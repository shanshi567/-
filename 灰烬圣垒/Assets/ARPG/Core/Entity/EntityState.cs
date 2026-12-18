namespace PLAYERTWO.ARPGProject
{
    public abstract class EntityState
    {
        public abstract void Enter(Entity entity);

        public abstract void Exit(Entity entity);

        public abstract void Step(Entity entity);
    }
}
