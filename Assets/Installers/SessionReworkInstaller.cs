using Common.systems.GameStates;
using Common.systems.SceneStates;
using Common.systems.SceneStates.Graph;
using Common.systems.UI;
using Installers.Lifecycles;
using Scenes.SessionRework;
using Scenes.SessionRework.Scripts.Cameras;
using Scenes.SessionRework.Scripts.Common.Installers;
using Scenes.SessionRework.Scripts.ECS_World.Factories.Interfaces;
using Scenes.SessionRework.Scripts.ECS_World.Factories.Player;
using Scenes.SessionRework.Scripts.Network.Controllers;
using Scenes.SessionRework.Scripts.Network.Parsers;
using Scenes.SessionRework.Scripts.Network.Parsers.Interfaces;
using Scenes.SessionRework.Scripts.Player;
using Scenes.SessionRework.Scripts.Services.Sync;
using Scenes.SessionRework.Scripts.GameWorld.Core;
using Scenes.SessionRework.Scripts.GameWorld.Core.Meta;
using Scenes.SessionRework.Scripts.GameWorld.Entities;
using Scenes.SessionRework.Scripts.GameWorld.Entities.Chunk;
using Scenes.SessionRework.Scripts.GameWorld.Graph.Builder;
using Scenes.SessionRework.Scripts.GameWorld.Graph.Nodes.Factory;
using Scenes.SessionRework.Scripts.GameWorld.Pool;
using Scenes.SessionRework.Scripts.GameWorld.View;
using Scenes.SessionRework.Scripts.Player.View;
using Scenes.SessionRework.Scripts.Services.Despawner.Implementation;
using Scenes.SessionRework.Scripts.Services.Despawner.Interfaces;
using Scenes.SessionRework.Scripts.Services.ObjectsPool.Implementation;
using Scenes.SessionRework.Scripts.Services.ObjectsPool.Interfaces;
using Scenes.SessionRework.Scripts.Services.PrefabsStorage.Interfaces;
using Scenes.SessionRework.Scripts.Services.PrefabsStorage.Meta;
using Scenes.SessionRework.Scripts.Services.Spawn.Implementation;
using Scenes.SessionRework.Scripts.Services.Spawn.Interface;
using UnityEngine;
using Zenject;

namespace Installers
{
    public class SessionReworkInstaller : MonoInstaller
    {
        [SerializeField] private UIManager _uiManager;
        [SerializeField] private ChunkReader ChunkReaderPrefab;
        [SerializeField] private PlayerView _playerView;
        [SerializeField] private CameraView _cameraView;
        [SerializeField] private StateMachineConfig _cameraStateMachineConfig;
        [SerializeField] private ProjectileView _projectileView;
        [SerializeField] private PrefabsConfigDefenition _prefabsConfig;
        
        
        public override void InstallBindings()
        {
            Container.BindInstance(_uiManager);
            Container.BindInstance(ChunkReaderPrefab);
            Container.BindInstance(_playerView);
            Container.BindInstance(_cameraView);
            Container.BindInstance(_cameraStateMachineConfig);
            Container.BindInstance(_projectileView);
            Container.Bind<IPrefabStorage>()
                .FromInstance(_prefabsConfig)
                .AsSingle();

            
            Container.Bind<GraphReader>().AsSingle();
            Container.BindInterfacesAndSelfTo<SceneStateMachine<SessionReworkScene>>().AsSingle().NonLazy();
            
#if UNITY_EDITOR
            var gameStatemachine = Container.Resolve<GameStateMachine>();
            gameStatemachine.SetStartState<SessionReworkState>();

#endif
            //Container.Bind<IPlayerInputHandler>().To<Scenes.SessionRework.Scripts.Player.PlayerInputHandler>().FromComponentInHierarchy().AsSingle();
            
            //Container.Bind<MouseLookSettings>().AsSingle().WithArguments(15f, -90f, 90f);

            //Container.BindInterfacesAndSelfTo<PlayerInputController>().FromNewComponentOnNewGameObject()
            //    .WithGameObjectName("PlayerInputController")
            //    .AsSingle()
            //    .NonLazy();

            //Container.Bind<CameraController>().FromComponentInHierarchy().AsSingle();
            
            Container.BindInterfacesAndSelfTo<SyncController>().AsSingle();
            Container.BindInterfacesAndSelfTo<SyncService>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<NodeDirectory>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<NodeFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<NetGraphBuilder>().AsSingle();
            
            Container.BindInstance(ChunkReaderPrefab).WhenInjectedInto<ChunkReaderPool>();

            Container.BindInterfacesTo<BackendParamStorage>().AsSingle();
            
            Container.Bind<WorldHolder>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<DecorationGraphBuilder>().AsTransient();

            Container.Bind<IDecorationRulesParser>().To<DecorationRulesParser>().AsTransient();
            Container.Bind<IWorldInitializer>().To<WorldInitializer>().AsTransient();
            
            Container.BindInterfacesAndSelfTo<GameObjectsPool>().AsSingle().NonLazy();
            Container.Bind<ISpawner>().To<Spawner>().AsSingle();
            Container.Bind<IDespawner>().To<GameobjectDespawner>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<WorldContainerLifecycle>()
                .AsSingle()
                .NonLazy();
        }
    }
}
