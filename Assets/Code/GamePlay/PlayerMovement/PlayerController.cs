using UnityEngine;
using UnityEngine.InputSystem;

namespace Code.GamePlay.PlayerMovement
{
    public class PlayerController : MonoBehaviour
    {
        private Rigidbody playerRigidbody;
        private GameObject focalPoint;
        public float moveSpeed = 5f;
        public float pushForce = 50f;
        
        private PlayerInputActions playerInputActions;

        private InputAction forwardAction;
        private InputAction pushAction;
        private InputAction shiftAction;


        public float dampingForce = 10f;
        public float dampingDuration = 0.2f; // Время действия linearDamping
        private float dampingTimer = 0f; // Таймер для отслеживания длительности linearDamping
        private bool isDampingActive = false; // Флаг для управления linearDamping
        
        public float backwardImpulseDelay = 0.1f; // Задержка перед импульсом назад
        private bool isBackwardImpulseScheduled = false; // Флаг для отслеживания импульса назад
        private float backwardImpulseTimer; // Таймер для отсчёта до импульса назад

        
        void Awake()
        {
            playerRigidbody = GetComponent<Rigidbody>();
            playerRigidbody.useGravity = true;
            playerRigidbody.mass = 1.0f;

            focalPoint = GameObject.Find("CameraPivot");
            if (focalPoint == null) Debug.LogError("CameraPivot not found");

            playerInputActions = new PlayerInputActions();
            playerRigidbody.constraints |= RigidbodyConstraints.FreezePositionY;
        }
        
        private void OnEnable()
        {
            // Включаем действия
            forwardAction = playerInputActions.GamePlay.Move;
            forwardAction.Enable();

            shiftAction = playerInputActions.GamePlay.ShiftMove;
            shiftAction.Enable();
            shiftAction.performed += OnShiftPerformed;
            
            pushAction = playerInputActions.GamePlay.Attack; // Используем действие Attack вместо Jump
            pushAction.Enable();
            pushAction.performed += OnPushPerformed; // Подписываемся на событие

        }
        
        private void OnDisable()
        {
            // Выключаем действия
            forwardAction.Disable();
            
            shiftAction.performed -= OnShiftPerformed;
            shiftAction.Disable();

            pushAction.performed -= OnPushPerformed; // Отписываемся от события
            pushAction.Disable();
        }

        private void Update()
        {
            // Движение вперед назад
            Vector2 inputVector = forwardAction.ReadValue<Vector2>();
            
            float forwardInput = inputVector.y;
            
            playerRigidbody.AddForce(focalPoint.transform.forward * forwardInput * moveSpeed, ForceMode.Force);
            
            

            // Обратный импульс
            if (isBackwardImpulseScheduled)
            {
                backwardImpulseTimer -= Time.deltaTime;

                if (backwardImpulseTimer <= 0f)
                {
                    ApplyBackwardImpulse(); // Применяем импульс назад
                    isBackwardImpulseScheduled = false; // Сбрасываем флаг
                }
            }
            
            // Демпинг для ограничения импульса вперед и назад
            if (isDampingActive)
            {
                dampingTimer -= Time.deltaTime;

                if (dampingTimer <= 0f)
                {
                    playerRigidbody.linearDamping = 0f;
                    isDampingActive = false;
                }
            }
        }
        
        private void OnShiftPerformed(InputAction.CallbackContext context)
        {
            Vector2 direction = forwardAction.ReadValue<Vector2>();
            Debug.Log("ShiftPerformed" );
            // Логика обработки комбинаций с модификатором Left Shift
            if (Keyboard.current.leftShiftKey.isPressed)
            {
                playerRigidbody.linearDamping = dampingForce;
                isDampingActive = true;
                dampingTimer = dampingDuration;
                
                float forwardInput = direction.x;   
                
                // Проверяем направление (влево или вправо)
                if (forwardInput < 0) // Рывок влево
                {
                    Vector3 leftForce = -focalPoint.transform.right * pushForce; // Сила влево
                    playerRigidbody.AddForce(leftForce, ForceMode.Impulse);
                }
                else if (forwardInput > 0) // Рывок вправо
                {
                    Vector3 rightForce = focalPoint.transform.right * pushForce; // Сила вправо
                    playerRigidbody.AddForce(rightForce, ForceMode.Impulse);
                }
            }
        }
        
        private void OnPushPerformed(InputAction.CallbackContext context)
        {
            //Debug.Log("<color=lime>Push performed</color>");

            playerRigidbody.linearDamping = dampingForce;
            isDampingActive = true;
            dampingTimer = dampingDuration;
            
            Vector3 force = focalPoint.transform.forward.normalized * pushForce;
            
            playerRigidbody.AddForce(force, ForceMode.Impulse);
            
            //Данный для обратного импулься
            isBackwardImpulseScheduled = true;
            backwardImpulseTimer = backwardImpulseDelay;
        }
        
        // обратный импульс
        private void ApplyBackwardImpulse()
        {
            //Debug.Log("<color=red>Backward impulse applied</color>");
            
            Vector3 backwardForce = -focalPoint.transform.forward.normalized * pushForce;
            
            playerRigidbody.AddForce(backwardForce, ForceMode.Impulse);
        }

    }
}