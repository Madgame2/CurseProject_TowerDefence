namespace Scenes.SessionRework.Scripts.ECS_World.Services.EntityStorage.Interfaces
{
    public interface IEntityStorage
    {
        void Add(uint objectId, Scellecs.Morpeh.Entity procesingEntity);
        Scellecs.Morpeh.Entity Get(uint entityId);
        bool has(uint projectileId);
        void Remove(uint projectileId);
    }
}