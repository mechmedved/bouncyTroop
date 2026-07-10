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
        
        public float stateDuration = 5.0f; // Продолжительность состояния в секундах
        
        private Rigidbody enemyRigidbody;
        private Vector3 lookDirection;
        
        private float stateTimer = 0.0f; // Таймер состояния
        
        public void Initialize(FsmContext context)
        {
            _context = context;
            enemyRigidbody = GetComponent<Rigidbody>();
        }
        
        public void Enter()
        {
            //Debug.Log("<color=magenta>StepdistState:Enter</color>");
            stateTimer = 0.0f; // Сбрасываем таймер при входе в состояние
        }

        public void Exit()
        {
            //Debug.Log("<color=magenta>StepdistState:Exit</color>");    
        }

        public void Tick(float deltaTime)
        {
            // Обновляем таймер
            stateTimer += deltaTime;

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

            //Debug.Log("StepdistState:Tick");     
        }
        
        public bool Evaluate()
        {
            // Возвращаем false, если состояние длится дольше stateDuration
            if (stateTimer > stateDuration)
            {
                stateTimer = 0.0f; // Сбрасываем таймер
                //Debug.Log("<color=magenta>StepdistState:Exit(TimeOut)</color>");
                return false;
            }

            return true;    
        }
    }
}