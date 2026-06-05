using UnityEngine;

namespace Code.GamePlay.EnemyMovement
{
    public class BoundController : MonoBehaviour
    {
        private Rigidbody _rigidbody;
        
        private Vector3 _initialPosition;
        [SerializeField] private float slowDownFactor = 0.005f;
        [SerializeField] private float returnForce = 20f;
        
        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            
            
            _rigidbody.constraints = RigidbodyConstraints.FreezeRotation;
            _rigidbody.constraints |= RigidbodyConstraints.FreezePositionY;
            
            
            _initialPosition = transform.position;
        }

        private void Update()
        {
            // Вычисление отдаления от исходного положения в мировых координатах
            Vector3 offset = transform.position - _initialPosition;

            // Записываем локальное отдаление (движение только по локальной оси X)
            float localXOffset = transform.InverseTransformDirection(offset).x;

            // Замедление объекта при удалении в локальных координатах
            float slowDownMultiplier = 1f / (1f + Mathf.Abs(localXOffset) * slowDownFactor);

            // Преобразование линейной скорости в локальные координаты
            Vector3 localVelocity = transform.InverseTransformDirection(_rigidbody.linearVelocity);

            // Замедляем движение только по локальной оси X
            localVelocity.x *= slowDownMultiplier;

            // Запрещаем движение по локальной оси Z
            localVelocity.z = 0;

            // Преобразование обратно в мировую систему координат
            _rigidbody.linearVelocity = transform.TransformDirection(localVelocity);

            // Применяем силу для возвращения объекта к исходной позиции
            // Сначала определяем локальное направление (обратно к исходному положению)
            Vector3 localReturnDirection = new Vector3(-localXOffset, 0, 0).normalized;

            // Преобразуем локальное направление в мировую систему координат
            Vector3 worldReturnDirection = transform.TransformDirection(localReturnDirection);

            // Определяем силу, зависящую от расстояния
            float returnStrength = Mathf.Abs(localXOffset) * returnForce;

            // Применяем силу только по оси X в локальных координатах (минимизируем влияние других осей)
            _rigidbody.AddForce(worldReturnDirection * returnStrength);
        }
    }
}