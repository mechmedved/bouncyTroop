using System.Collections.Generic;
using Code.GamePlay.FinitStateMachine.Domain;
using UnityEngine;
using UnityEngine.Serialization;

namespace Code.GamePlay.FinitStateMachine
{
    public class AiStateMachine : MonoBehaviour
    {
        [SerializeField] private StepforwardState _stepforwardState;
        [SerializeField] private CombatState _combatState;

        private Dictionary<AiStateId, IAiState> _states = new();
        private IAiState _currentState;
        public void Initialize(FsmContext context)
        {
            _states.Add(AiStateId.Stepforward, _stepforwardState);
            _states.Add(AiStateId.Combat, _combatState);
            _stepforwardState.Initialize(context);
            _combatState.Initialize(context);
        }

        public void Enter(AiStateId stateId)
        {
            if (_states.TryGetValue(stateId, out IAiState state))
            {
                _currentState?.Exit(); 
                //Выходим из состояния, которое было до текущего момента
                //(Если состояние не пустое, то присвоить Exit)
                _currentState = state;
                //(Присвоить состоянию значение, которое достали по ключу)
                state.Enter();
            }
        }

        public void Tick(float deltaTime)
        {
            if (_currentState != null)
            {
                _currentState.Tick();
            }    
        }

        public void EvaluateStates()
        {
            //kvp - key value pair (ключ значение пара)
            foreach (KeyValuePair<AiStateId, IAiState> kvp in _states)
            {
                if (kvp.Value.Evaluate())
                {
                    _currentState?.Exit();
                    _currentState = kvp.Value;
                    _currentState.Enter();
                    Debug.Log($"<color=orange>Switching to state:</color> {kvp.Key}");
                    break;
                }
            }
        }
    }
}