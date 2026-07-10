using Code.GamePlay.FinitStateMachine.Domain;
using UnityEngine;

namespace Code.GamePlay.FinitStateMachine
{
    public class AiMonoFsmBrain : MonoBehaviour
    {
        [SerializeField] private EnemyFacade _enemyFacade;
        [SerializeField] private PlayerFacade _playerFacade;
        [SerializeField] private AiStateMachine _aiStateMachine;
        private FsmContext _context;
        private float _evalTimer;
        private float _evalInterval = 0.5f;

        private void Start()
        {
            _context = new FsmContext(_enemyFacade, _playerFacade);
            _aiStateMachine.Initialize(_context);
            _aiStateMachine.Enter(AiStateId.Stepforward);
        }

        private void Update()
        {
            _aiStateMachine.Tick(Time.deltaTime);
            
            if (TimerUtils.EvaluateTimer(ref _evalTimer, _evalInterval, Time.deltaTime))
            {
                _aiStateMachine.EvaluateStates();
            }
        }
    }
}