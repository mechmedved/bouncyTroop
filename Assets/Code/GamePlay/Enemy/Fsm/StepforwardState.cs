using Code.GamePlay.FinitStateMachine.Domain;
using Unity.VisualScripting;
using UnityEngine;

namespace Code.GamePlay.FinitStateMachine
{
    public class StepforwardState : MonoBehaviour, IAiState
    {
        private FsmContext _context;
        
        [SerializeField] private float _attatckRange = 8f; //Дистанция для перехода
                                                           //в наступление
        public float moveSpeed = 1f; //Скорость наступления
        private Rigidbody enemyRigidbody;
        private Vector3 lookDirection;

        public void Initialize(FsmContext context)
        {
            _context = context;
            enemyRigidbody = GetComponent<Rigidbody>();
        }
        
        public void Enter()
        {
            //Debug.Log("<color=yellow>StepforwardState:Enter</color>");
        }

        public void Exit()
        {
            //Debug.Log("<color=yellow>StepforwardState:Exit</color>");   
        }

        public void Tick(float deltaTime)
        {
            lookDirection = (_context.PlayerFacade.transform.position - _context.EnemyFacade.transform.position).normalized;
            enemyRigidbody.AddForce(lookDirection * moveSpeed, ForceMode.Force);
            //Debug.Log("StepforwardState:Tick");  
        }

        public bool Evaluate()
        {
            float dist = Vector3.Distance(
                _context.EnemyFacade.transform.position,
                _context.PlayerFacade.transform.position);
            //if(dist >= _attatckRange) Debug.Log($"<color=yellow>StepforwardState:Active</color>({dist})");
            return dist >= _attatckRange;
        }
    }
}