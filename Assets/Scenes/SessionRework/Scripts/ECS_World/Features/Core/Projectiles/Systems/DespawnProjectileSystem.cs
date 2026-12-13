using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Features.Components;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.DespawnFeature.Components;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.Projectiles.Components;

namespace Scenes.SessionRework.Scripts.ECS_World.Features.Core.Projectiles.Systems
{
    public class DespawnProjectileSystem : ISystem
    {
        public World World { get; set; }

        private Filter _projectileFilter;
        private Stash<ProjectileController> _projectileControllerStash;
        private Stash<NetRequestForDespawn> _netDespawnStash;
        private Stash<RequestForDespawn> _despawnStash;
        
        
        public DespawnProjectileSystem(World world)
        {
            World = world;
        }
        
        public void OnAwake()
        {
            _projectileFilter = World.Filter
                .With<ProjectileTag>()
                .With<ProjectileController>()
                .With<NetRequestForDespawn>()
                .Build();
            
            _projectileControllerStash = World.GetStash<ProjectileController>();
            _netDespawnStash = World.GetStash<NetRequestForDespawn>();
            _despawnStash = World.GetStash<RequestForDespawn>();
        }
        
        public void OnUpdate(float deltaTime)
        {
            foreach (var projectileEntity in _projectileFilter)
            {
                _netDespawnStash.Remove(projectileEntity);
                
                ref var projectileControllerComponent = ref _projectileControllerStash.Get(projectileEntity);

                var controller = projectileControllerComponent.Controller;

                controller.ProcessDespawn(projectileEntity);
                
                _despawnStash.Set(projectileEntity);
            }
            
        }
        
        public void Dispose()
        {
        }
    }
}