using Scellecs.Morpeh;
using Scenes.SessionRework.Scripts.ECS_World.Services.ProjectileSpawner.Builder;
using Scenes.SessionRework.Scripts.ECS_World.Services.ProjectileSpawner.Interfaces;
using Zenject;

namespace Scenes.SessionRework.Scripts.ECS_World.Services.ProjectileSpawner.Implementation
{
    public class ProjectileSpawner : IProjectileSpawner
    {
        private World _world;
        private DiContainer _container;

        public ProjectileSpawner(World world, DiContainer container)
        {
            _world = world;
            _container = container;
        }
        public ProjectileBuilder SpawnProjectile(uint objectId, uint prefabId)
        {
            return _container.Instantiate<ProjectileBuilder>().Begin(objectId, prefabId);
        }
    }
}