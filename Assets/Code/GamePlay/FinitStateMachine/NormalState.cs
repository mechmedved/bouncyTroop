namespace Code.GamePlay.FinitStateMachine
{
    public class NormalState : IPlayerState
    {
        private readonly PlayerStats _playerStats;

        public NormalState(PlayerStats playerStats)
        {
            _playerStats = playerStats;
        }
        public void Enter()
        {
           
        }

        public void Tick()
        {
           
        }

        public void Exit()
        {
            
        }
    }
}