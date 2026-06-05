using Code.GameApp.Boot;
using UnityEngine;
using Zenject;

namespace Code.GameApp.Installers.Zenject
{
    public class BootSystemInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<BootInitializeSystem>().AsSingle().NonLazy();
            Debug.Log("BootSystemInstaller Install");
        }
    }
}