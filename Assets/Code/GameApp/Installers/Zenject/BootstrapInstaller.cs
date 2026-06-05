using Code.Infrastructure.Services.AnalyticManager;
using Code.Infrastructure.Services.SceneLoad;
using UnityEngine;
using Zenject;

namespace Code.GameApp.Installers.Zenject
{
    public class BootstrapInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<AnalyticService>().AsSingle();
            Container.Bind<ISceneLoader>().To<SceneLoader>().AsSingle();
            Debug.Log("ProjectInstaller Install");
        }
    }
}