using Code.GameApp.Installers.Zenject;
using Code.GamePlay.FinitStateMachine.Domain;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Code.GamePlay.Enemy
{
    public class EnemyDamageDetect : MonoBehaviour
    {
        private EventBus _eventBus;
        
        private PlayerInputActions playerInputActions; 
        private InputAction _attackAction; // Инпут для регистрации удара
        private bool _isAttackActive = false;
        
        [Inject]
        public void Construct(EventBus eventBus)
        {
            _eventBus = eventBus;
            playerInputActions = new PlayerInputActions();
        }

        private void OnEnable()
        {
            _attackAction = playerInputActions.GamePlay.Attack;
            _attackAction.performed += OnAttackPerformed;
            _attackAction.Enable();
        }

        private void OnDisable()
        {
            _attackAction.performed -= OnAttackPerformed;
            _attackAction.Disable();
        }
        
        private void OnAttackPerformed(InputAction.CallbackContext context)
        {
            _isAttackActive = true; // Флаг для регистрации удара
        }
        
        private void OnCollisionEnter(Collision other)
        {
            PlayerFacade player = other.collider.GetComponent<PlayerFacade>();
            if (player != null && _isAttackActive)
            {
                _eventBus.TriggerHealthChanged("Enemy", -10);
                _isAttackActive = false;
            }
        }
    }
}