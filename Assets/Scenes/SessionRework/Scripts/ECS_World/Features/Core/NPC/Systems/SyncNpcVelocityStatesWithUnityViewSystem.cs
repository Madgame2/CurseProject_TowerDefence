using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Components.Geometry;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC.Components;
using UnityEngine;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC.Systems
{
    public class SyncNpcVelocityStatesWithUnityViewSystem : ISystem
    {
        public World World { get; set; }

        private Filter _npcFilter;
        private Stash<VelocityComponent> _velocityStash;
        private Stash<NpcViewComponent> _viewStash;
        
        public SyncNpcVelocityStatesWithUnityViewSystem(World world)
        {
            World = world;
        }
        
        public void OnAwake()
        {
            _npcFilter = World.Filter
                .With<NpcTag>()
                .With<VelocityComponent>()
                .With<NpcViewComponent>()
                .Build();
            
            _velocityStash = World.GetStash<VelocityComponent>();
            _viewStash = World.GetStash<NpcViewComponent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var npcEntity in _npcFilter)
            {
                ref var velocityComponent = ref _velocityStash.Get(npcEntity);
                ref var viewComponent = ref _viewStash.Get(npcEntity);

                if (viewComponent.NpcView is IVelocityState velocityState)
                {
                    velocityState.Velocity = velocityComponent.WorldVelocity;
                }
            }
        }
        
        public void Dispose()
        {
        }
    }
}