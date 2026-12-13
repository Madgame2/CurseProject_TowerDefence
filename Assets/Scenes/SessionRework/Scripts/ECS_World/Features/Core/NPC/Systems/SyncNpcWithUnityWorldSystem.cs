using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Components.Common;
using Scenes.SessionRework.Scripts.ECS_World.Components.Geometry;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC.Components;
using UnityEngine;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC.Systems
{
    public class SyncNpcWithUnityWorldSystem : IFixedSystem
    {
        public World World { get; set; }
        private Filter _npcFilter;

        private Stash<UnityViewComponent> _unityViewStash;
        private Stash<PositionComponent> _positionStash;
        private Stash<RotationComponent> _rotationStash;
        private Stash<HpUnityViewComponent> _hpUnityViewStash;
        private Stash<HpComponent> _hpStash;
        
        public SyncNpcWithUnityWorldSystem(World world)
        {
            World = world;
        }
        
        public void OnAwake()
        {
            _npcFilter = World.Filter
                .With<NpcTag>()
                .With<UnityViewComponent>()
                .With<PositionComponent>()
                .With<RotationComponent>()
                .Build();
            
            _unityViewStash = World.GetStash<UnityViewComponent>();
            _positionStash = World.GetStash<PositionComponent>();
            _rotationStash = World.GetStash<RotationComponent>();
            _hpUnityViewStash = World.GetStash<HpUnityViewComponent>();
            _hpStash =  World.GetStash<HpComponent>();
        }
        
        public void OnUpdate(float deltaTime)
        {
            foreach (var npcEntity in _npcFilter)
            {
                ref var npcViewComponent = ref _unityViewStash.Get(npcEntity);
                ref var positionComponent = ref _positionStash.Get(npcEntity);
                ref var rotationComponent = ref _rotationStash.Get(npcEntity);

                var gameObject = npcViewComponent.GameObject;
                
                gameObject.transform.position = positionComponent.Position;
                gameObject.transform.rotation = rotationComponent.Rotation;


                if (_hpStash.Has(npcEntity)&&
                    _hpUnityViewStash.Has(npcEntity))
                {
                    ref var hpComponent = ref _hpStash.Get(npcEntity);
                    ref var hpViewComponent = ref _hpUnityViewStash.Get(npcEntity);

                    var maxHp = hpComponent.MaxHp;
                    var currentHp = hpComponent.CurrentHp;

                    hpViewComponent.HealthPointView.CurrentHpPresent = Mathf.Max(currentHp / maxHp, 0);
                }
            }
        }
        
        public void Dispose()
        {
        }
    }
}