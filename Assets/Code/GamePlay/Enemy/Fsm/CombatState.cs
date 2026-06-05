using System.Collections.Generic;
using Code.GamePlay.FinitStateMachine.Domain;
using UnityEngine;

namespace Code.GamePlay.FinitStateMachine
{
    public class CombatState : MonoBehaviour, IAiState
    {
        [SerializeField] private StepdistState _stepdistState;
        
        private FsmContext _context;
        
        private Dictionary<AiSubStateId, IAiState> _subStates = new();
        private IAiState _currentSubState;
        public void Initialize(FsmContext context)
        {
            _context = context;
            _subStates.Add(AiSubStateId.Stepdist, _stepdistState);
            
            _stepdistState.Initialize(context);
        }

        public void Enter()
        {
            Debug.Log("CombatState:Enter");     
        }

        public void Exit()
        {
            
        }

        public void Tick()
        {
            
        }

        public bool Evaluate()
        {
            return true;
        }
    }
}