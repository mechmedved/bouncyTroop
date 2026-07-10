using Code.Infrastructure.Services.SceneLoad;
using UnityEngine;
using Zenject;

namespace Code.GameApp.Installers.Zenject
{
    public class SceneInstaller : MonoInstaller
    {
        //[SerializeField] private PlayerFacade _playerFacade;

        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<EventBus>().AsSingle();  
            //Container.Bind<PlayerFacade>().FromInstance(_playerFacade).AsSingle();
            //Container.BindInterfacesAndSelfTo<SaveLoadSystem>().AsSingle();
            Debug.Log("SceneInstaller Install");
        }
    }
}