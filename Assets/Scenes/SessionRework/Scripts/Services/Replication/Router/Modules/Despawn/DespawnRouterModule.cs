using System;
using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Features.Components;
using Scenes.SessionRework.Scripts.ECS_World.Services.EntityStorage.Interfaces;
using Scenes.SessionRework.Scripts.Services.Replication.Models;
using UnityEngine;
using Zenject;
using EventType = Scenes.SessionRework.Scripts.Services.Replication.Events.EventType;

namespace Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Despawn
{
    public class DespawnRouterModule : IRouterModule, IInitializable
    {
        private readonly World _world;
        private readonly IEntityStorage  _entityStorage;
        
        public EventType ProcessedType => EventType.DespawnEvent;
        private Stash<NetRequestForDespawn>  _despawnRequestStash;
        

        public DespawnRouterModule(World world,  IEntityStorage entityStorage)
        {
            _world = world;
            _entityStorage = entityStorage;
        }
        
        public void Initialize()
        {
            _despawnRequestStash = _world.GetStash<NetRequestForDespawn>();
        }
        
        public void ProcessEvent(ServerEvent serverEvent)
        {
            var despawnEvent = serverEvent.despawnEvent;

            try
            {
                var entity = _entityStorage.Get(despawnEvent.objectId);

                _despawnRequestStash.Set(entity);
            }
            catch (Exception ex)
            {
                Debug.LogError(ex.Message);
            }
        }
    }
}