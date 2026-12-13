using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Components.Common;
using Scenes.SessionRework.Scripts.ECS_World.Components.Geometry;
using Scenes.SessionRework.Scripts.ECS_World.Features.Coponents;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.CommonComponents;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.Projectiles.Services.ProjectileController.Base.Stateless;
using Scenes.SessionRework.Scripts.Services.Spawn.Interface;
using UnityEngine.UIElements;
using Zenject;

namespace Scenes.SessionRework.Characters.Skadi.Projectiles.Controllers
{
    public class BaseArrowControllerStateless : StatelessProjectileController, IInitializable
    {
        
        private const float _TEMP_PROJECTILE_TTL = 30;
        
        private readonly World _world;
        private readonly ISpawner _spawner;
        
        private Stash<UnityViewComponent> _unityViewStash;
        private Stash<TTLComponent> _ttlStash;
        private Stash<DetachedFromUnityWorldTag>  _detachedFromUnityWorldStash;
        private Stash<RequestForDetatch>  _requestStash;
        private Stash<PositionComponent> _positionStash;
        private Stash<RotationComponent> _rotationStash;
        
        public BaseArrowControllerStateless(World world, ISpawner spawner)
        {
            _world = world;
            _spawner = spawner;
        }
        
        public void Initialize()
        {
            _unityViewStash = _world.GetStash<UnityViewComponent>();
            _ttlStash = _world.GetStash<TTLComponent>();
            _detachedFromUnityWorldStash =  _world.GetStash<DetachedFromUnityWorldTag>();
            _requestStash = _world.GetStash<RequestForDetatch>();
            _positionStash = _world.GetStash<PositionComponent>();
            _rotationStash = _world.GetStash<RotationComponent>();
        }
        
        public override void ProcessHit(Entity projectileEntity, Entity hitEntity)
        {
            CreateStackedArrow(projectileEntity,hitEntity);
        }

        public override void ProcessHit(Entity projectileEntity)
        {
            CreateStackedArrow(projectileEntity);
        }

        public override void ProcessDespawn(Entity projectileEntity)
        {
            
        }

        private void CreateStackedArrow(Entity projectileEntity)
        {
            CreateStackedArrowInternal(projectileEntity,default );
        }

        private void CreateStackedArrow(Entity projectileEntity, Entity hitEntity)
        {
            CreateStackedArrowInternal(projectileEntity, hitEntity);
        }

        private void CreateStackedArrowInternal(Entity projectileEntity, Entity hitEntity)
        {
            var stuckArrowEntity = _world.CreateEntity();

            _ttlStash.Set(stuckArrowEntity, new TTLComponent { TTL = _TEMP_PROJECTILE_TTL });

            if (!_unityViewStash.Has(projectileEntity))
                return;

            ref var unityView = ref _unityViewStash.Get(projectileEntity);
            ref var sourcePosition = ref _positionStash.Get(projectileEntity);
            ref var sourceRotation = ref _rotationStash.Get(projectileEntity);

            var newGameObject = _spawner.Spawn(unityView.GameObject);

            newGameObject.transform.SetPositionAndRotation(sourcePosition.Position, sourceRotation.Rotation);

            _unityViewStash.Set(stuckArrowEntity, new UnityViewComponent { GameObject = newGameObject });

            if (hitEntity == default || !_unityViewStash.Has(hitEntity))
                return;

            ref var hitObjectComponent = ref _unityViewStash.Get(hitEntity);

            newGameObject.transform.SetParent(hitObjectComponent.GameObject.transform);
        }
    }
}