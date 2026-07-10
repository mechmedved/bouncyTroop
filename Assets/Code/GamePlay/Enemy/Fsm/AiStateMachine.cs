using System.Collections.Generic;
using Code.GamePlay.FinitStateMachine.Domain;
using UnityEngine;
using UnityEngine.Serialization;

namespace Code.GamePlay.FinitStateMachine
{
    public class AiStateMachine : MonoBehaviour
    {
        private StateMachineCore _fsmCore = new();
        [SerializeField] private StepforwardState _stepforwardState;
        [SerializeField] private CombatNode _combatNode;
        
        public void Initialize(FsmContext context)
        {
            _stepforwardState.Initialize(context);
            _combatNode.Initialize(context);
            _fsmCore.AddState(_stepforwardState, isInitial: true);
            _fsmCore.AddState(_combatNode);
        }

        public void Enter(AiStateId stateId)
        {
            _fsmCore.Enter();
        }

        public void Tick(float deltaTime)
        {
            _fsmCore.Tick(deltaTime);
        }

        public void EvaluateStates()
        {
            _fsmCore.EvaluateTransitions();
        }
    }
}