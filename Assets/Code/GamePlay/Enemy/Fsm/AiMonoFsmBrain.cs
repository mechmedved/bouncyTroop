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
        private float _timer;
        private float _stateDuration = 0.5f;

        private void Start()
        {
            _context = new FsmContext(_enemyFacade, _playerFacade);
            _aiStateMachine.Initialize(_context);
            _aiStateMachine.Enter(AiStateId.Stepforward);
        }

        private void Update()
        {
            _aiStateMachine.Tick(Time.deltaTime);
            
            _timer += Time.deltaTime;
            if (_timer >= _stateDuration)
            {
                _timer = 0f;
                _aiStateMachine.EvaluateStates();
                Debug.Log("FsmFink:Timer");
            }
        }
    }
}