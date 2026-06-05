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
            //Container.Bind<PlayerFacade>().FromInstance(_playerFacade).AsSingle();
            //Container.BindInterfacesAndSelfTo<SaveLoadSystem>().AsSingle();
            Debug.Log("SceneInstaller Install");
        }
    }
}