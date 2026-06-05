using System.Collections.Generic;

namespace Code.GamePlay.FinitStateMachine
{
    public class PlayerStateMachine
    {
        private Dictionary<PlayerStateId, IPlayerState> _playerStates = new();

        public PlayerStateMachine(PlayerStats playerStats)
        {
            
            _playerStates.Add(PlayerStateId.Normal, new NormalState(playerStats));
            _playerStates.Add(PlayerStateId.Berserker, new BerserkerState(playerStats));
        }

        public void Enter(PlayerStateId playerStateId)
        {
            if (_playerStates.TryGetValue(playerStateId, out var playerState))
            {
                playerState.Enter();
            }
        }
    }
}