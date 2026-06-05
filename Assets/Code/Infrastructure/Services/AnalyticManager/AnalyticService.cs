using System;
using UnityEngine;
using Zenject;

namespace Code.Infrastructure.Services.AnalyticManager
{
    public class AnalyticService : IAnalyticService, IInitializable, IDisposable
    {
        private int _counter = 1;

        public void Warmup()
        {
            //AppMetrica.Activate();
        }

        public void Log(string message)
        {
            Debug.Log(message);
        }

        public void Initialize()
        {
            Debug.Log(GetType().Name + " Initialize");    
        }

        public void Dispose()
        {
            Debug.Log(GetType().Name + "Dispose");
        }
    }
}