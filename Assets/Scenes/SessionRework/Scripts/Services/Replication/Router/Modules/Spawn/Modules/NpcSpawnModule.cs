using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Components.Common;
using Scenes.SessionRework.Scripts.ECS_World.Components.Geometry;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.NPC.Components;
using Scenes.SessionRework.Scripts.ECS_World.Services.EntityStorage.Interfaces;
using Scenes.SessionRework.Scripts.Services.PrefabsStorage.Interfaces;
using Scenes.SessionRework.Scripts.Services.Replication.Events.Spawn.Payload;
using Scenes.SessionRework.Scripts.Services.Replication.Models;
using Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Spawn.Modules.Base;
using Scenes.SessionRework.Scripts.Services.Spawn.Interface;
using UnityEngine;
using Zenject;

namespace Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Spawn.Modules
{
    public class NpcSpawnModule : ISpawnModule, IInitializable
    {
        public ObjectType ObjectType => ObjectType.Npc;

        [Inject] private World _world;
        [Inject] private IEntityStorage _entityStorage;

        private Stash<NpcTag> _npcTagStash;
        private Stash<IDComponent> _idStash;
        private Stash<NpcPrefabComponent>  _npcPrefabStash;
        private Stash<HpComponent> _hpStash;
        private Stash<RotationComponent> _rotationStash;
        private Stash<PositionComponent> _positionStash;
        private Stash<NpcBehaviorType> _npcBehaviorStash;
        
        
        public void Initialize()
        {
            _npcTagStash = _world.GetStash<NpcTag>();
            _idStash =  _world.GetStash<IDComponent>();
            _npcPrefabStash =  _world.GetStash<NpcPrefabComponent>();
            _hpStash =  _world.GetStash<HpComponent>();
            _rotationStash =  _world.GetStash<RotationComponent>();
            _positionStash =  _world.GetStash<PositionComponent>();
            _npcBehaviorStash = _world.GetStash<NpcBehaviorType>();
        }
        
        public void Spawn(uint objectId, SpawnPayload payload)
        {
            if (_entityStorage.has(objectId))
            {
                Debug.LogWarning("applyed ID already exist, desinchonozed");
                return;
            }
            
            var npcSpawnPayload = payload.npcPayload;

            var newNpcEntity = _world.CreateEntity();
            
            _npcTagStash.Set(newNpcEntity);
            _idStash.Set(newNpcEntity, new IDComponent{NetId =  objectId});
            _npcPrefabStash.Set(newNpcEntity, new  NpcPrefabComponent{PrefabId = npcSpawnPayload.PrefabId});
            _hpStash.Set(newNpcEntity, new HpComponent{MaxHp = npcSpawnPayload.HP, CurrentHp =  npcSpawnPayload.HP});
            _rotationStash.Set(newNpcEntity, new RotationComponent{Rotation = npcSpawnPayload.Rotation});
            _positionStash.Set(newNpcEntity, new PositionComponent{Position =  npcSpawnPayload.Position});
            _npcBehaviorStash.Set(newNpcEntity, new NpcBehaviorType{npcType =  npcSpawnPayload.RelationshipType});
            
            _entityStorage.Add(objectId, newNpcEntity);
        }
    }
}