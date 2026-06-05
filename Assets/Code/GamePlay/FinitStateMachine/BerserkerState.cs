namespace Code.GamePlay.FinitStateMachine
{
    public class BerserkerState : IPlayerState
    {
        private readonly PlayerStats _playerStats;

        public BerserkerState(PlayerStats playerStats)
        {
            _playerStats = playerStats;
        }
        public void Enter()
        {
            _playerStats.AttackState += 10;
            _playerStats.MoveSpeed += 10;
            _playerStats.ShieldAmount += 10;
        }

        public void Tick()
        {
            
        }

        public void Exit()
        {
               
        }
    }
}