namespace Game.Scripts.States
{
    public interface IEnterStateArgs<in T> : IState
    {
        void Enter(T args);
    }
}