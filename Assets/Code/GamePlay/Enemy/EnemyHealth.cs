using UnityEngine;

namespace Code.GamePlay.FinitStateMachine
{
    public class EnemyHealth : MonoBehaviour
    {
        private int _currentHealth = 10;

        public int GetCurrentHealth()
        {
            return _currentHealth;
        }
    }
}