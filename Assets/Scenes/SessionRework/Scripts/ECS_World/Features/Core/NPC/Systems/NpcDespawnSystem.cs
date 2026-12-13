using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Components.Common;
using Scenes.SessionRework.Scripts.ECS_World.Features.Components;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC.Components;
using Scenes.SessionRework.Scripts.ECS_World.Services.EntityStorage.Interfaces;
using Scenes.SessionRework.Scripts.Services.Despawner.Interfaces;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC.Systems
{
    public class NpcDespawnSystem : ISystem
    {
        public World World { get; set; }

        private readonly IDespawner _despawner;
        private Filter _npcFilter;
        
        private Stash<UnityViewComponent> _viewStash;
        
        public NpcDespawnSystem(World world, IDespawner despawner)
        {
            World = world;
            _despawner = despawner;
        }
        
        public void OnAwake()
        {
            _npcFilter = World.Filter
                .With<NpcTag>()
                .With<IDComponent>()
                .With<UnityViewComponent>()
                .With<NetRequestForDespawn>()
                .Build();
            
            _viewStash = World.GetStash<UnityViewComponent>();
        }
        
        public void OnUpdate(float deltaTime)
        {
            foreach (var entity in _npcFilter)
            {
                ref var viewComponent = ref _viewStash.Get(entity);

                _despawner.Despawn(viewComponent.GameObject);
                
                World.RemoveEntity(entity);
            }
        }
        
        public void Dispose()
        {
            
        }
    }
}