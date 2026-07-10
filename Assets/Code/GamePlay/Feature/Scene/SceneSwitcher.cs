using Code.Infrastructure.Services.SceneLoad;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

namespace Code.GamePlay.Feature.Scene
{
    public class SceneSwitcher : MonoBehaviour
    {
        [SerializeField] private string _sceneName;
        [SerializeField] private Button _loadSceneButton;
        [SerializeField] private TextMeshProUGUI _text;
        private ISceneLoader _sceneLoader;
        
        [Inject]
        public void Construct(ISceneLoader sceneLoader)
        {
            _sceneLoader = sceneLoader;
            //_text.SetText(_sceneName);
            _loadSceneButton.onClick.AddListener(LoadScene);
        }
        
        public void LoadScene()
        {
            _sceneLoader.LoadScene(_sceneName);
        }
    }
}