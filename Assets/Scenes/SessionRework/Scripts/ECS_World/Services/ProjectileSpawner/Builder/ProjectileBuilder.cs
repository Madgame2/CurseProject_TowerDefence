using Scellecs.Morpeh;
using Scenes.SessionRework.Characters.Skadi.Projectiles.Controllers;
using Scenes.SessionRework.Scripts.ECS_World.Components.Common;
using Scenes.SessionRework.Scripts.ECS_World.Components.Geometry;
using Scenes.SessionRework.Scripts.ECS_World.Features.Core.Projectiles.Components;
using Scenes.SessionRework.Scripts.ECS_World.Services.EntityStorage.Interfaces;
using Zenject;

namespace Scenes.SessionRework.Scripts.ECS_World.Services.ProjectileSpawner.Builder
{
    public struct ProjectileBuilder
    {
        private World _world;
        private Scellecs.Morpeh.Entity procesingEntity;
        private IEntityStorage _entityStorage;
        
        //TEMP
        private BaseArrowControllerStateless _arrowController;
        
        public ProjectileBuilder(World world, BaseArrowControllerStateless arrowController, IEntityStorage entityStorage)
        {
            _world = world;
            procesingEntity = default;
            _arrowController =  arrowController;
            _entityStorage = entityStorage;
        }

        public ProjectileBuilder With<T>(T component) where T: struct,IComponent
        {
            _world.GetStash<T>().Set(procesingEntity, component);
            
            return this;
        }

        public ProjectileBuilder Begin(uint objectId, uint prefabId)
        {
            procesingEntity = _world.CreateEntity();
            
            _world.GetStash<IDComponent>().Set(procesingEntity, new IDComponent{NetId = objectId});
            _world.GetStash<ProjectileTag>().Set(procesingEntity);
            _world.GetStash<ProjectilePrefabComponent>().Set(procesingEntity, new ProjectilePrefabComponent{PrefabID = prefabId});
            _world.GetStash<ProjectileController>().Set(procesingEntity, new ProjectileController{Controller = _arrowController});

            _entityStorage.Add(objectId, procesingEntity);
            
            return this;
        }
    }
}