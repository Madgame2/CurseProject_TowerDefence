using Scellecs.Morpeh;
using Scenes.SessionRework.Characters.Skadi.CharacterController;
using Scenes.SessionRework.Scripts.ECS_World.Components.Addition;
using Scenes.SessionRework.Scripts.ECS_World.Components.Common;
using Scenes.SessionRework.Scripts.ECS_World.Components.Geometry;
using Scenes.SessionRework.Scripts.ECS_World.Components.Movement;
using Scenes.SessionRework.Scripts.ECS_World.Components.Players;
using Scenes.SessionRework.Scripts.ECS_World.Components.Simulation;
using Scenes.SessionRework.Scripts.ECS_World.Factories.Interfaces;
using Scenes.SessionRework.Scripts.ECS_World.Factories.Player.Model;
using Scenes.SessionRework.Scripts.ECS_World.Services.EntityStorage.Interfaces;
using Scenes.SessionRework.Scripts.GameWorld.Core;
using Scenes.SessionRework.Scripts.Player.Enums;
using Scenes.SessionRework.Scripts.Player.Interfaces;
using Scenes.SessionRework.Scripts.Player.View;
using Scenes.SessionRework.Scripts.Services.Spawn.Interface;
using UnityEngine;
using Zenject;

namespace Scenes.SessionRework.Scripts.ECS_World.Factories.Player
{
    public class PlayerFactory : IPlayerFactory
    {
        private readonly Scellecs.Morpeh.World _world;
        [Inject] private PlayerView _playerView;
        [Inject] private IPlayableCharacterView _characterView;
        [Inject] private DiContainer _diContainer;
        [Inject] private ISpawner _spawner;
        [Inject] private IEntityStorage _entityStorage;
        
        private readonly Stash<IDComponent> _idStash;
        private readonly Stash<PositionComponent> _positionStash;
        private readonly Stash<PlayerComponent> _playerStash;
        private readonly Stash<UnityViewComponent> _viewStash;
        private readonly Stash<InputComponent> _inputStash;
        //private readonly Stash<PlayerStateHistoryComponent> _inputHistoryStash;
        private readonly Stash<MyPlayerComponent> _myPlayerStash;
        private readonly Stash<RotationComponent>  _rotationStash;
        private readonly Stash<VelocityComponent> _velocityStash;
        private readonly Stash<MovementStateComponent> _stateStash;
        private readonly Stash<CharacterState>  _characterStateStash;
        //private readonly Stash<HealthComponent> _healthStash;

        
        public PlayerFactory(World world)
        {
            _world = world;

            _idStash = _world.GetStash<IDComponent>();
            _positionStash = _world.GetStash<PositionComponent>();
            _playerStash = _world.GetStash<PlayerComponent>();
            _viewStash = _world.GetStash<UnityViewComponent>();
            _inputStash = _world.GetStash<InputComponent>();
            //_inputHistoryStash = _world.GetStash<PlayerStateHistoryComponent>();
            _myPlayerStash = world.GetStash<MyPlayerComponent>();
            _rotationStash = world.GetStash<RotationComponent>();
            _velocityStash = world.GetStash<VelocityComponent>();
            _stateStash =  world.GetStash<MovementStateComponent>();
            _characterStateStash = world.GetStash<CharacterState>();
            //_healthStash = _world.GetStash<HealthComponent>();
        }

        public Scellecs.Morpeh.Entity CreatePlayer(PlayerData data)
        {
            var entity = _world.CreateEntity();
            _entityStorage.Add(data.ObjectId, entity);
            
            InitializeBaseComponents(entity, data);
            var playerView = InitializeView(entity,data);

            if (data.IsPlaying)
            {
                _characterView.PlayerView = playerView;
                InitializePlayerComponents(entity);
            }

            _world.Commit();

            return entity;
        }

        private void InitializeBaseComponents(Scellecs.Morpeh.Entity entity, PlayerData data)
        {
            _idStash.Set(entity, new IDComponent{NetId = data.ObjectId});

            _positionStash.Set(entity, new PositionComponent
            {
                Position = data.Position
            });
            
            _rotationStash.Set(entity, new RotationComponent
            {
                Rotation = data.Rotation
            });
            
            _velocityStash.Set(entity);
            
            _stateStash.Set(entity, new MovementStateComponent
            {
                MovementState = MovementState.Grounded
            });
            
            _characterStateStash.Set(entity);
        }

        private void InitializePlayerComponents(Scellecs.Morpeh.Entity entity)
        {
            _myPlayerStash.Set(entity, new MyPlayerComponent());

            _inputStash.Set(entity);
        }

        private PlayerView InitializeView(Scellecs.Morpeh.Entity entity, PlayerData data)
        {
            var viewObject = _spawner.Spawn(_playerView);

            _playerStash.Set(entity, new PlayerComponent
            {
                PlayerId = data.PlayerId,
                PlayerView = viewObject
            });
            
            _viewStash.Set(entity, new UnityViewComponent
            {
                GameObject = viewObject.gameObject,
                PositionTransform = viewObject.transform,
                RotationTransform = viewObject.CharacterFacing,
                Animator =  viewObject.Animator,
            });
            
            return viewObject;
        }
    }
}