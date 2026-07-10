using Code.GameApp.Installers.Zenject;
using Code.GamePlay.FinitStateMachine.Domain;
using Code.GamePlay.Player;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace Code.GamePlay.FinitStateMachine
{
    public class AttackState : MonoBehaviour, IAiState
    {
        private FsmContext _context;

        public float moveSpeed = 3.0f; // Базовая скорость
        public float minDistance = 5.0f; // Минимальное расстояние от игрока
        public float maxDistance = 7.0f; // Максимальное расстояние от игрока

        public float StateDuration = 1.0f; // Максимальная длительность состояния в секундах

        private Rigidbody enemyRigidbody;
        private Vector3 lookDirection;

        private float stateTimer = 0.0f; // Таймер состояния

        //Блок для нанесения ударов противника//

        public float pushForce = 70f;

        public float dampingForce = 10f;
        public float dampingDuration = 0.2f; // Время действия linearDamping
        private float dampingTimer = 0f; // Таймер для отслеживания длительности linearDamping
        private bool isDampingActive = false; // Флаг для управления linearDamping

        public float backwardImpulseDelay = 0.1f; // Задержка перед импульсом назад
        private bool isBackwardImpulseScheduled = false; // Флаг для отслеживания импульса назад
        private float backwardImpulseTimer; // Таймер для отсчёта до импульса назад

        private bool isFirstPushPerformed = false;
        private bool isSecondPushScheduled = false;
        private float pushTimer = 0f;

        private EventBus _eventBus;
        private bool _isAttackActive = false; //Флаг для регистрации удара

        [Inject]
        public void Construct(EventBus eventBus)
        {
            _eventBus = eventBus;
            Debug.Log("AttackState:Construct");
        }

        public void Initialize(FsmContext context)
        {
            _context = context;
            enemyRigidbody = GetComponent<Rigidbody>();

            enemyRigidbody.useGravity = true;
            enemyRigidbody.mass = 1.0f;
            enemyRigidbody.constraints = RigidbodyConstraints.FreezePositionY;
        }

        public void Enter()
        {
            //Debug.Log("<color=cyan>AttackState:Enter</color>");
            stateTimer = 0.0f; // Сброс таймера при входе в состояние  
            pushTimer = 0.0f;
            isFirstPushPerformed = false; // Сбросим флаг для первого вызова
            isSecondPushScheduled = false;
        }

        public void Exit()
        {
            //Debug.Log("<color=cyan>AttackState:Exit</color>");
        }

        public void Tick(float deltaTime)
        {
            // Обновляем таймер
            stateTimer += deltaTime;
            pushTimer += deltaTime;

            // Первый вызов OnPushPerformed через 0.1 секунды
            if (!isFirstPushPerformed && pushTimer >= 0.1f)
            {
                OnPushPerformed();
                isFirstPushPerformed = true;
                isSecondPushScheduled = true; // Планируем второй вызов
                pushTimer = 0; // Сбрасываем таймер перед следующим вызовом
            }

            // Второй вызов OnPushPerformed через 0.5 секунд после первого
            if (isSecondPushScheduled && pushTimer >= 0.3f)
            {
                OnPushPerformed();
                isSecondPushScheduled = false; // Второй вызов завершён
            }

            // Обратный импульс
            if (isBackwardImpulseScheduled)
            {
                backwardImpulseTimer -= Time.deltaTime;

                if (backwardImpulseTimer <= 0f)
                {
                    ApplyBackwardImpulse(); // Применяем импульс назад
                    isBackwardImpulseScheduled = false; // Сбрасываем флаг
                    Invoke(nameof(ResetLinearDamping), 0.1f); // Сбрасываем Linear Drag через 0.1 секунды
                }
            }
            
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
                enemyRigidbody.linearVelocity = Vector3.zero; // Исправлено с linearVelocity на velocity
            }
        }

        public bool Evaluate()
        {
            if (stateTimer > StateDuration)
            {
                stateTimer = 0.0f;
                //Debug.Log("<color=cyan>AttackState:Exit(TimeOut)</color>");
                return false;
            }

            return true;
        }

        private void OnPushPerformed()
        {
            _isAttackActive = true; //Флаг для регистрации удара
            
            enemyRigidbody.linearDamping = dampingForce;
            isDampingActive = true;
            dampingTimer = dampingDuration;

            Vector3 playerPosition = _context.PlayerFacade.transform.position;
            Vector3 enemyPosition = _context.EnemyFacade.transform.position;

            Vector3 force = (playerPosition - enemyPosition).normalized * pushForce;

            enemyRigidbody.AddForce(force, ForceMode.Impulse);

            //Данный для обратного импульса
            isBackwardImpulseScheduled = true;
            backwardImpulseTimer = backwardImpulseDelay;
        }

        // обратный импульс
        private void ApplyBackwardImpulse()
        {
            enemyRigidbody.linearDamping = dampingForce * 2;
            Vector3 playerPosition = _context.PlayerFacade.transform.position;
            Vector3 enemyPosition = _context.EnemyFacade.transform.position;

            Vector3 backwardForce = -(playerPosition - enemyPosition).normalized * pushForce;

            enemyRigidbody.AddForce(backwardForce, ForceMode.Impulse);
        }

        private void ResetLinearDamping()
        {
            enemyRigidbody.linearDamping = 0f;
        }

        private void OnCollisionEnter(Collision other)
        {
            PlayerFacade player = other.collider.GetComponent<PlayerFacade>();
            if (player != null && _isAttackActive)
            {
                _eventBus.TriggerHealthChanged("Player", -10);
                _isAttackActive = false;
            }
        }
    }
}