using System;
using UnityEngine;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [Inject]
    private Settings settings;

    public override void InstallBindings() {
        this.installHelpers();
        this.installInvaders();
        this.installTank();    
    }

    private void installInvaders() {
        Container.BindInterfacesAndSelfTo<InvaderManager>().AsSingle();
        Container.BindFactory<InvaderType, Invader, Invader.Factory>()
            .FromFactory<Invader.TypeFactory>();
    }

    private void installTank() {
        Container.Bind<Tank>()
            .FromComponentInNewPrefab(this.settings.tankPrefab)
            //.FromNewComponentOnNewPrefab(this.settings.tankPrefab)
            .WithGameObjectName("Tank")
            .AsSingle();
    }

    private void installHelpers() {
        Container.Bind<Camera>().WithId("MainCamera").FromInstance(Camera.main);
        Container.Bind<WorldHelper>().AsSingle();
    }

    [Serializable]
    public class Settings {
        public GameObject tankPrefab;
    }
}