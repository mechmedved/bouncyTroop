using UnityEngine;

namespace Code.GamePlay.Feature
{
    public class BlinkWhite : MonoBehaviour
    {
        private Color _originalColor;
        private bool _isFlashActive = false;
        private float _flashTimer = 0f;

        private MeshRenderer _meshRenderer;

        private void Awake()
        {
            _meshRenderer = GetComponent<MeshRenderer>(); // Кэшируем MeshRenderer
        }

        private void Update()
        {
            if (_isFlashActive)
            {
                _flashTimer -= Time.deltaTime;

                if (_flashTimer <= 0f)
                {
                    if (_meshRenderer != null)
                    {
                        // Возвращаем исходный цвет
                        _meshRenderer.material.color = _originalColor;
                    }

                    _isFlashActive = false; // Сбрасываем флаг
                }
            }
        }

        public void TriggerFlash(Color flashColor, float duration = 0.1f)
        {
            if (_meshRenderer != null)
            {
                if (_isFlashActive)
                {
                    // Если эффект уже активен, сбрасываем цвет
                    _meshRenderer.material.color = _originalColor;
                }

                // Сохраняем оригинальный цвет
                _originalColor = _meshRenderer.material.color;

                // Устанавливаем цвет мигания
                _meshRenderer.material.color = flashColor;

                // Устанавливаем параметры мигания
                _isFlashActive = true;
                _flashTimer = duration; // Время мигания
            }
        }
    }
}