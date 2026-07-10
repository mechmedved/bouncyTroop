using System.Collections.Generic;
using UnityEngine;

namespace Code.GamePlay.FinitStateMachine
{
    public class StateMachineCore
    {
        private List<IAiState> _states = new();
        private IAiState _initialState;
        private IAiState _currentState;
        
        private float _evalTimer;
        private float _evalInterval = 0.5f;

        public void AddState(IAiState state, bool isInitial = false)
        {
            _states.Add(state);
            if(isInitial) _initialState = state;
        }

        public void Enter()
        {
            _currentState = _initialState;
            _currentState?.Enter();
        }

        public void Tick(float deltaTime)
        {
            _currentState?.Tick(deltaTime);

            if (TimerUtils.EvaluateTimer(ref _evalTimer, _evalInterval, Time.deltaTime))
            {
                if (_currentState != null && !_currentState.Evaluate())
                {
                    EvaluateTransitions();
                }
            }
        }

        public void Exit()
        {
            _currentState?.Exit();
            _currentState = null;
        }

        public void EvaluateTransitions() // переходы этого уровня
        {
            foreach (IAiState state in _states)
            {
                if (state == _currentState) continue; // пропуск текущего активного состояния
                
                if(state.Evaluate())
                {
                    _currentState?.Exit();
                    _currentState = state;
                    _currentState.Enter();
                    //Debug.Log($"StateMachineCore:EvaluateTransitions{state.GetType().Name}");
                    break;
                }
            }
        }
    }
}