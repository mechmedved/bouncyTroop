using Code.GamePlay.FinitStateMachine.Domain;
using UnityEngine;

namespace Code.GamePlay.FinitStateMachine
{
    public class StepdistState : MonoBehaviour, IAiState
    {
        private FsmContext _context;
        
        public float moveSpeed = 3.0f; // Базовая скорость
        public float minDistance = 5.0f; // Минимальное расстояние от игрока
        public float maxDistance = 7.0f; // Максимальное расстояние от игрока
        
        private Rigidbody enemyRigidbody;
        private Vector3 lookDirection;

        public void Initialize(FsmContext context)
        {
            _context = context;
            enemyRigidbody = GetComponent<Rigidbody>();
        }
        
        public void Enter()
        {
            Debug.Log("StepdistState:Enter");    
        }

        public void Exit()
        {
            
        }

        public void Tick()
        {
            Vector3 playerPosition = _context.PlayerFacade.transform.position;
            Vector3 enemyPosition = _context.EnemyFacade.transform.position;
    
            float distance = Vector3.Distance(playerPosition, enemyPosition);
            
            // Если враг слишком близко к игроку
            if (distance < minDistance)
            {
                lookDirection = (enemyPosition - playerPosition).normalized;
                enemyRigidbody.AddForce(lookDirection * moveSpeed, ForceMode.Force);
            }
            // Если враг слишком далеко от игрока
            else if (distance > maxDistance)
            {
                lookDirection = (playerPosition - enemyPosition).normalized;
                enemyRigidbody.AddForce(lookDirection * moveSpeed, ForceMode.Force);
            }
            else
            {
                // В рамках допустимого расстояния - не применяем силу
                enemyRigidbody.linearVelocity = Vector3.zero;
            }

            //Debug.Log("KeepdistState:Tick");     
        }
        
        public bool Evaluate()
        {
            return true;    
        }
    }
}