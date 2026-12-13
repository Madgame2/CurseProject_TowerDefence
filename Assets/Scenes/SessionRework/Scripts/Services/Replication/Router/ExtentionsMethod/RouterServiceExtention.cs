using Scenes.SessionRework.Scripts.Services.Replication.Router.Implementation;
using Scenes.SessionRework.Scripts.Services.Replication.Router.Interfaces;
using Scenes.SessionRework.Scripts.Services.Replication.Router.Modules;
using Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Despawn;
using Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Gameplay;
using Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Spawn;
using Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Spawn.Modules;
using Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Spawn.Modules.Base;
using Zenject;

namespace Scenes.SessionRework.Scripts.Services.Replication.Router.ExtentionsMethod
{
    public static class RouterServiceExtention
    {
        public static void AddReplicationRouterService(this DiContainer container)
        {
            container.BindInterfacesAndSelfTo<PlayerSpawnModule>().AsSingle();
            container.BindInterfacesAndSelfTo<ProjectileSpawnModule>().AsSingle();
            container.BindInterfacesAndSelfTo<NpcSpawnModule>().AsSingle();
            
            container.BindInterfacesAndSelfTo<DespawnRouterModule>().AsSingle();
            container.BindInterfacesAndSelfTo<GameplayRouterModule>().AsSingle();
            container.BindInterfacesAndSelfTo<SpawnRouterModule>().AsSingle();
            
            container.Bind<IReplicationRouter>().To<ReplicationRouter>().AsSingle();
        }
    }
}