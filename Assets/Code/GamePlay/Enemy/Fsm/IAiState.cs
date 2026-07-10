using Code.GamePlay.FinitStateMachine.Domain;

namespace Code.GamePlay.FinitStateMachine
{
    public interface IAiState
    {
        void Initialize(FsmContext context);
        void Enter();
        void Exit();
        void Tick(float deltaTime);
        bool Evaluate();
    }
}