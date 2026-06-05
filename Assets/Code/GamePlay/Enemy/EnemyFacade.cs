using UnityEngine;

namespace Code.GamePlay.FinitStateMachine
{
    public class EnemyFacade : MonoBehaviour
    {
        [SerializeField] private EnemyHealth _enemyHealth;

        public EnemyHealth EnemyHealth => _enemyHealth;

    }
}