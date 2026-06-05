using UnityEngine;

namespace Code.Infrastructure.Services.AnalyticManager
{
    public class AnalyticManager : MonoBehaviour
    {
        public static AnalyticManager Instance { get; private set; }
    
    
        private void Awake()
        {
            Instance = this;
        }

        public void Log(string message)
        {
      
        }
    }
}