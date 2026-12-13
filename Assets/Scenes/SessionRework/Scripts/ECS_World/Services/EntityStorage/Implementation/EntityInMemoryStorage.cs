using System.Collections.Generic;
using Scenes.SessionRework.Scripts.ECS_World.Services.EntityStorage.Interfaces;

namespace Scenes.SessionRework.Scripts.ECS_World.Services.EntityStorage.Implementation
{
    public class EntityInMemoryStorage : IEntityStorage
    {
        private readonly Dictionary<uint,Scellecs.Morpeh.Entity> _entityStorage = new Dictionary<uint,Scellecs.Morpeh.Entity>();
        
        public void Add(uint objectId, Scellecs.Morpeh.Entity procesingEntity)
        {
            _entityStorage.Add(objectId, procesingEntity);
        }

        public Scellecs.Morpeh.Entity Get(uint entityId)
        {
            return  _entityStorage[entityId];
        }

        public bool has(uint entityId)
        {
            return _entityStorage.ContainsKey(entityId);
        }

        public void Remove(uint projectileId)
        {
            _entityStorage.Remove(projectileId);
        }
    }
}