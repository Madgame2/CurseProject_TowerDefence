using System;
using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Components.Common;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC.Components;
using Scenes.SessionRework.Scripts.Services.HelthPoints;
using Scenes.SessionRework.Scripts.Services.PrefabsStorage.Interfaces;
using Scenes.SessionRework.Scripts.Services.Spawn.Interface;
using UnityEngine;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC.Systems
{
    public class SpawnUnityViewSystem : ISystem
    {
        public World World { get; set; }

        private Filter _unSpawnedNpcFilter;

        private Stash<NpcPrefabComponent> _npcPrefabStash;
        private Stash<UnityViewComponent> _unityViewStash;
        private Stash<HpUnityViewComponent>  _hpStash;
        private Stash<NpcViewComponent> _npcViewStash;
        
        private IPrefabStorage _prefabStorage;
        private ISpawner _spawner;
        
        public SpawnUnityViewSystem(World world, IPrefabStorage prefabStorage, ISpawner spawner)
        {
            World = world;
            _prefabStorage = prefabStorage;
            _spawner = spawner;
        }
        
        public void OnAwake()
        {
            _unSpawnedNpcFilter = World.Filter
                .With<NpcTag>()
                .With<NpcPrefabComponent>()
                .Without<UnityViewComponent>()
                .Without<NpcViewComponent>()
                .Build();
            
            _hpStash =World.GetStash<HpUnityViewComponent>();
            _npcPrefabStash = World.GetStash<NpcPrefabComponent>();
            _unityViewStash = World.GetStash<UnityViewComponent>();
            _npcViewStash = World.GetStash<NpcViewComponent>();
        }

        public void OnUpdate(float deltaTime)
        {
            foreach (var unSpawnedEntity in _unSpawnedNpcFilter)
            {
                ref var npcPrefabComponent = ref _npcPrefabStash.Get(unSpawnedEntity);
                
                var prefabId = npcPrefabComponent.PrefabId;

                try
                {
                    var prefab = _prefabStorage.Get(prefabId);
                    var spawnedNpc = _spawner.Spawn(prefab);
                    
                    _unityViewStash.Set(unSpawnedEntity, new UnityViewComponent{GameObject =  spawnedNpc});

                    if (spawnedNpc.TryGetComponent<IHealthPointView>(out var component))
                    {
                        _hpStash.Set(unSpawnedEntity, new HpUnityViewComponent{HealthPointView =  component});
                    }

                    if (spawnedNpc.TryGetComponent<NpcView>(out var npcView))
                    {
                        _npcViewStash.Set(unSpawnedEntity, new NpcViewComponent{NpcView = npcView});
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError(ex);
                }
            }
        }
        
        public void Dispose()
        {
        }
    }
}