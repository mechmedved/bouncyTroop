namespace Code.GamePlay.FinitStateMachine
{
    public interface IPlayerState
    {
        void Enter();
        void Tick();
        void Exit();
    }
}