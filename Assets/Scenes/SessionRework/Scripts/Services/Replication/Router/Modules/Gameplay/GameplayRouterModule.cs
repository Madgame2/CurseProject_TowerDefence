using System;
using GameServer.Domain.SessionWorld.Interfaces.ReplicationService.Models.Gameplay.Payload.Projectile;
using GameServer.Domain.SessionWorld.Interfaces.ReplicationService.Models.Gameplay.Payload.Projectile.Meta;
using GameServer.Domain.SessionWorld.Interfaces.ReplicationService.Models.Gameplay.Payload.Projectile.Payload;
using Scellecs.Morpeh;
using Scenes.SessionRework.Characters.Base.Models;
using Scenes.SessionRework.Scripts.ECS_World.Components.Common;
using Scenes.SessionRework.Scripts.ECS_World.Components.Geometry;
using Scenes.SessionRework.Scripts.ECS_World.Components.Players;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.Projectiles.Components;
using Scenes.SessionRework.Scripts.ECS_World.Services.EntityStorage.Interfaces;
using Scenes.SessionRework.Scripts.Services.Replication.Events.Gameplay.Payload.Player;
using Scenes.SessionRework.Scripts.Services.Replication.Models;
using UnityEngine;
using CharacterController = Scenes.SessionRework.Scripts.ECS_World.Features.Core.Characters.Components.CharacterController;
using EventType = Scenes.SessionRework.Scripts.Services.Replication.Events.EventType;

namespace Scenes.SessionRework.Scripts.Services.Replication.Router.Modules.Gameplay
{
    public class GameplayRouterModule : IRouterModule
    {
        public EventType ProcessedType => EventType.GamePlay;
        
        private World _world;
        private Filter _playerFilter;
        private Stash<IDComponent> _idStash;
        private Stash<MyPlayerComponent> _myPlayerStash;
        private Stash<CharacterController.PlayerControllerComponent> _characterControllerStash;
        private Stash<ProjectileController> _projectileControllerStash;
        private Stash<HitTag> _hitStash;
        private Stash<PositionComponent> _positionStash;
        private Stash<RotationComponent> _rotationStash;
        
        private readonly IEntityStorage _entityStorage;
        
        public GameplayRouterModule(World world, IEntityStorage entityStorage)
        {
            _world = world;
            
            _idStash = _world.GetStash<IDComponent>();
            _characterControllerStash = _world.GetStash<CharacterController.PlayerControllerComponent>();
            _myPlayerStash =  _world.GetStash<MyPlayerComponent>();
            _projectileControllerStash = world.GetStash<ProjectileController>();
            _hitStash = world.GetStash<HitTag>();
            _positionStash = world.GetStash<PositionComponent>();
            _rotationStash = world.GetStash<RotationComponent>();
            
            _entityStorage = entityStorage;
        }
        
        
        public void ProcessEvent(ServerEvent serverEvent)
        {
            var gameplayEvent = serverEvent.gameplayEvent;

            switch (gameplayEvent.objectType)
            {
                case ObjectType.Player:
                    ProcessPlayerEvent(gameplayEvent.objectId, gameplayEvent.payload.PlayerEvent);
                    break;
                case ObjectType.Projectile:
                    ProcessProjectileEvent(gameplayEvent.objectId, gameplayEvent.payload.ProjectilePayload);
                    break;
            }
        }

        private void ProcessProjectileEvent(uint projectileId, ProjectileEventPayload payloadProjectilePayload)
        {
            switch (payloadProjectilePayload.EventType)
            {
                case ProjectileEventType.Hit:
                    ProcessProjectileHit(projectileId, payloadProjectilePayload.HitPayload);
                    break;
            }
        }

        private void ProcessProjectileHit(uint projectileId, HitPayload hitPayload)
        {
            try
            {
                var projectileEntity = _entityStorage.Get(projectileId);

                _hitStash.Set(projectileEntity);
                _positionStash.Set(projectileEntity, new PositionComponent{Position =  hitPayload.WorldPosition});
                _rotationStash.Set(projectileEntity, new RotationComponent{Rotation =  hitPayload.WorldRotation});
                

                ref var controllerComponent = ref _projectileControllerStash.Get(projectileEntity);

                var controller = controllerComponent.Controller;

                if (_entityStorage.has(hitPayload.TargetId))
                {
                    var hitedEntity = _entityStorage.Get(hitPayload.TargetId);

                    controller.ProcessHit(projectileEntity, hitedEntity);
                }
                else
                {
                    controller.ProcessHit(projectileEntity);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
            }
        }

        private void ProcessPlayerEvent(
            uint objectId,
            PlayerGameplayEventPayload payload)
        {
            if (_playerFilter == null)
            {
                _playerFilter = _world.Filter
                    .With<PlayerComponent>()
                    .With<CharacterController.PlayerControllerComponent>()
                    .With<IDComponent>()
                    .Build();
            }

            foreach (var playerEntity in _playerFilter)
            {
                ref var idComponent = ref _idStash.Get(playerEntity);

                if (idComponent.NetId != objectId)
                    continue;

                if(_myPlayerStash.Has(playerEntity))
                    continue;
                
                ref var controllerComponent =
                    ref _characterControllerStash.Get(playerEntity);

                var handler = controllerComponent.Handler;

                if (handler == null)
                    return;

                handler.HandleEvent(new CharacterGameplayEvent
                {
                    Source = CharacterEventSource.Network,
                    Kind = CharacterEventKind.Ability,
                    Id = payload.ActionId,
                    EventType = payload.EventType
                });

                return;
            }
        }
    }
}