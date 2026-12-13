using UnityEngine;

namespace Scenes.SessionRework.Scripts.Services.Spawn.Interface
{
    public interface ISpawner
    {
        GameObject Spawn(GameObject prefab);
        
        T Spawn<T>() where T : Component;
        T Spawn<T, TArgs>(TArgs args) where T : Component, IInitializable<TArgs>;

        T Spawn<T>(T prefab) where T : Component;
        T Spawn<T, TArgs>(T prefab, TArgs args) where T : Component, IInitializable<TArgs>;
    }
}