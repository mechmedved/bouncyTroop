using Unity.VisualScripting;
using UnityEngine;

namespace Code.GamePlay.FinitStateMachine
{
    public class PlayerStatesExample
    {
        private PlayerStats _playerStats;
        private PlayerStateMachine _fsm;

        public PlayerStatesExample()
        {
            _playerStats = new PlayerStats();
            _fsm = new PlayerStateMachine(_playerStats);
        }

        private void Update()
        {
            _fsm.Enter(PlayerStateId.Normal);   
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "BerserkerItem")
            {
                _fsm.Enter(PlayerStateId.Berserker);   
            }
        }    
    }

    public enum PlayerStateId
    {
        None = 0,
        Normal = 1,
        Berserker = 2,
        Spy = 3
    }
}