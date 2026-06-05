namespace Code.GamePlay.FinitStateMachine.Domain
{
    public class FsmContext
    {
        private EnemyFacade _enemyFacade;
        private PlayerFacade _playerFacade;
        private int _hitCount;

        public FsmContext(EnemyFacade enemyFacade, PlayerFacade playerFacade)
        {
            _playerFacade = playerFacade;
            _enemyFacade = enemyFacade;
        }

        public EnemyFacade EnemyFacade => _enemyFacade;
        public PlayerFacade PlayerFacade => _playerFacade;
    }
}