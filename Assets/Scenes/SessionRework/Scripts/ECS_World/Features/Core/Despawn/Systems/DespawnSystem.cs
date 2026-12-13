using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Components.Common;
using Scenes.SessionRework.Scripts.ECS_World.Features.Coponents;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.DespawnFeature.Components;
using Scenes.SessionRework.Scripts.ECS_World.Services.EntityStorage.Interfaces;
using Scenes.SessionRework.Scripts.Services.Despawner.Interfaces;
using Scenes.SessionRework.Scripts.Services.Spawn.Interface;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Core.Despawn.Systems
{
    public class DespawnSystem : ISystem
    {
        public World World { get; set; }

        private Filter _delayedDespawnFilter;
        private Filter _instantDespawnFilter;

        private Stash<UnityViewComponent> _unityViewStash;
        private Stash<TTLComponent> _tTLComponentStash;
        private Stash<IDComponent> _idStash;

        private readonly IDespawner _despawner;
        private readonly IEntityStorage _storage;

        public DespawnSystem(World world, IDespawner despawner, IEntityStorage storage)
        {
            World = world;
            _despawner = despawner;
            _storage = storage;
        }

        public void OnAwake()
        {
            _delayedDespawnFilter = World.Filter
                .With<TTLComponent>()
                .Build();

            _instantDespawnFilter = World.Filter
                .With<IDComponent>()
                .With<RequestForDespawn>()
                .Without<TTLComponent>()
                .Build();

            _tTLComponentStash = World.GetStash<TTLComponent>();
            _unityViewStash = World.GetStash<UnityViewComponent>();
            _idStash = World.GetStash<IDComponent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in _instantDespawnFilter)
            {
                DespawnEntity(entity);
            }

            foreach (var entity in _delayedDespawnFilter)
            {
                ref var ttlComponent = ref _tTLComponentStash.Get(entity);

                if (ttlComponent.TTL > 0)
                    continue;

                DespawnEntity(entity);
            }
        }

        private void DespawnEntity(Scellecs.Morpeh.Entity entity)
        {
            if (_unityViewStash.Has(entity))
            {
                ref var unityViewComponent = ref _unityViewStash.Get(entity);
                try
                {
                    _despawner.Despawn(unityViewComponent.GameObject);
                }
                catch
                {
                    //ignore
                }
            }

            if (_idStash.Has(entity))
            {
                ref var idComponent = ref _idStash.Get(entity);

                _storage.Remove(idComponent.NetId);
            }

            World.RemoveEntity(entity);
        }

        public void Dispose()
        {
        }
    }
}