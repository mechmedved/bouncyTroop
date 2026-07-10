using Code.GameApp.Installers.Zenject;
using Code.GamePlay.Feature;
using Code.GamePlay.FinitStateMachine;
using Code.GamePlay.FinitStateMachine.Domain;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using Zenject;

namespace Code.GamePlay.Player
{
    public class PlayerHealth: MonoBehaviour
    {
        [SerializeField] private GameObject _enemyCount;
        
        private TextMeshProUGUI _enemyCountText;
        private int _currentHealth = 100;
        private int _pullCount = 0;
        private EventBus _eventBus;
        private BlinkWhite _blinker;
        
        [Inject]
        public void Construct(EventBus eventBus)
        {
            _eventBus = eventBus;
            _blinker = GetComponent<BlinkWhite>();
            _enemyCountText = _enemyCount.GetComponent<TextMeshProUGUI>();
        }
        
        private void OnEnable()
        {
            // Подписываемся на событие изменения здоровья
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
                
                if (_enemyCountText != null)
                {
                    _enemyCountText.text = $"Enemy: {_pullCount}";
                }

                Debug.Log("<color=cyan>PlayerHealth:Triggered</color>");
                _blinker.TriggerFlash(Color.orange);
            }
        }
    }
}