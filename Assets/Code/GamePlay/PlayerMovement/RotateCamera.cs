using Code.GamePlay.FinitStateMachine;
using Code.GamePlay.FinitStateMachine.Domain;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace Code.GamePlay.PlayerMovement
{
    public class RotateCamera : MonoBehaviour
    {
        [SerializeField] private EnemyFacade _enemyFacade;
        [SerializeField] private PlayerFacade _playerFacade;
        [SerializeField] private float rotationSpeed = 100f;
        [SerializeField] private float smoothTransitionTime = 3f;
        [SerializeField] private float smoothDirectionSpeed = 0.2f;
        
        private float smoothInternalMultiplier = 0f; // Внутренний множитель от 0 до 1
        private float smoothTimeCounter = 0f; // Таймер для интерполяции
        private bool isInputActive = false;  // Флаг для активности ввода игроком

        
        private PlayerInputActions playerInputActions;

        private InputAction rotateAction;

        private void Awake()
        {
            playerInputActions = new PlayerInputActions();
        }

        private void OnEnable()
        {
            rotateAction = playerInputActions.GamePlay.Move;
            rotateAction.Enable();
        }

        private void OnDisable()
        {
            rotateAction.Disable();
        }

        private void Update()
        {
            Vector2 inputVector = rotateAction.ReadValue<Vector2>();
            
            float horizontalInput = -inputVector.x;
            
            float currentYAngle = transform.eulerAngles.y;
            
            // Приоритет на ввод игрока
            if (Mathf.Abs(horizontalInput) > 0.01f)
            {
                isInputActive = true;// Устанавливаем активность ввода
                smoothInternalMultiplier = 0f;// Сброс внутреннего множителя (чтобы начать заново)
                smoothTimeCounter = 0f;// Сброс таймера
                
                float targetYAngle = currentYAngle + horizontalInput * rotationSpeed * Time.deltaTime;
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, targetYAngle, transform.eulerAngles.z);
            }
            else
            {
                // Если ввод завершён, плавно увеличиваем внутренний множитель автодоворота от 0 до 1
                if (isInputActive)
                {
                    smoothTimeCounter += Time.deltaTime; // Увеличиваем таймер
                    smoothInternalMultiplier = Mathf.Clamp01(smoothTimeCounter / smoothTransitionTime); // Плавное увеличение
                    if (smoothInternalMultiplier >= 1f)
                    {
                        isInputActive = false; // Сбрасываем флаг по завершении плавного перехода
                    }
                }

                // Плавное доворачивание в сторону игрока (_playerFacade)
                Vector3 directionToPlayer = (_enemyFacade.transform.position - _playerFacade.transform.position).normalized;
                float angleToPlayer = Mathf.Atan2(directionToPlayer.x, directionToPlayer.z) * Mathf.Rad2Deg;

                // Домножаем переданное smoothDirectionSpeed на наш плавный множитель
                float effectiveSpeed = smoothDirectionSpeed * smoothInternalMultiplier;

                float targetYAngle = Mathf.LerpAngle(currentYAngle, angleToPlayer, rotationSpeed * Time.deltaTime * effectiveSpeed);
                transform.eulerAngles = new Vector3(transform.eulerAngles.x, targetYAngle, transform.eulerAngles.z);
            }
        }
    }
}