using Code.GameApp.Installers.Zenject;
using Code.GamePlay.Feature;
using Code.GamePlay.FinitStateMachine.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Code.GamePlay.FinitStateMachine
{
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private GameObject _playerCount;

        private TextMeshProUGUI _playerCountText;
        private int _currentHealth = 100;
        private int _pullCount = 0;
        private EventBus _eventBus;
        private BlinkWhite _blinker;
        
        [Inject]
        public void Construct(EventBus eventBus)
        {
            _eventBus = eventBus;
            _blinker = GetComponent<BlinkWhite>();
            _playerCountText = _playerCount.GetComponent<TextMeshProUGUI>();
        }

        private void OnEnable()
        {
            _eventBus.OnHealthChanged += OnHealthChanged;
        }
        private void OnDisable()
        {
            _eventBus.OnHealthChanged -= OnHealthChanged;
        }
        
        public int GetCurrentHealth()
        {
            return _currentHealth;
        }
        
        
        private void OnHealthChanged(string targetTag, int damage)
        {
            if (targetTag == gameObject.tag)
            {
                _pullCount++;
                
                if (_playerCountText != null)
                {
                    _playerCountText.text = $"Player: {_pullCount}";
                }
                
                Debug.Log("<color=yellow>EnemyHealth:Triggered</color>");
                _blinker.TriggerFlash(Color.orange);
            }
        }
    }
}