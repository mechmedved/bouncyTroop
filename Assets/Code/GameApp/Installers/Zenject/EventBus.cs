using System;
using UnityEngine;

namespace Code.GameApp.Installers.Zenject
{
    public class EventBus : IEventBus
    {
        public event Action<string, int> OnHealthChanged;

        public void Warmup()
        {
            Debug.Log("EventBus:Warmup");
        }
        
        public void TriggerHealthChanged(string targetTag, int damage)
        {
            OnHealthChanged?.Invoke(targetTag, damage);
        }
    }
}