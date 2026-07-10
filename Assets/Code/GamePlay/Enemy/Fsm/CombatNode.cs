using System.Collections.Generic;
using Code.GamePlay.FinitStateMachine.Domain;
using UnityEngine;

namespace Code.GamePlay.FinitStateMachine
{
    public class CombatNode : MonoBehaviour, IAiState
    {
        [SerializeField] private StepdistState _stepdistState;
        [SerializeField] private AttackState _attackState;
        private StateMachineCore _fsmCore = new();
        private FsmContext _context;
        
        public void Initialize(FsmContext context)
        {
            _context = context;
            _attackState.Initialize(context);
            _stepdistState.Initialize(context);
            _fsmCore.AddState(_stepdistState, isInitial: true);
            _fsmCore.AddState(_attackState);
        }

        public void Enter()
        {
            //Debug.Log("CombatNode:Enter");
            //Выбрать стейт
            _fsmCore.EvaluateTransitions();
            //Вызвать enter в выбранном стейте
            _fsmCore.Enter();
        }

        public void Exit()
        {
            _fsmCore.Exit();    
        }

        public void Tick(float deltaTime)
        {
            _fsmCore.Tick(deltaTime);
        }

        public bool Evaluate()
        {
            // Условие активации боевой ноды
            float dist = Vector3.Distance(
                _context.EnemyFacade.transform.position,
                _context.PlayerFacade.transform.position);
        
            bool inCombatRange = dist < _stepdistState.maxDistance;

            //Debug.Log($"<color=red>CombatNode:Evaluate</color>({inCombatRange})");

            // Возврат true только если игрок в боевом диапазоне
            return inCombatRange;

        }
    }
}