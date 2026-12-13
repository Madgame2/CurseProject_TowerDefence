using Scenes.SessionRework.Scripts.Services.ObjectsPool.Interfaces;
using Scenes.SessionRework.Scripts.Services.ObjectsPool.Providers;
using Scenes.SessionRework.Scripts.Services.Spawn.Interface;
using UnityEngine;
using Zenject;

namespace Scenes.SessionRework.Scripts.Services.Spawn.Implementation
{
    public class Spawner : ISpawner
    {
        [Inject] private readonly DiContainer _container;
        [Inject] private readonly IObjectsPool _objectsPool;

        public T Spawn<T>(T prefab) where T : Component
        {
            GameObject prefabObject = prefab.gameObject;
            RegisterPools(prefabObject);
            
            if (_objectsPool.Has(prefabObject))
            {
                GameObject instance = _objectsPool.Get(prefabObject);
                return instance.GetComponent<T>();
            }

            return _container.InstantiatePrefabForComponent<T>(prefab);
        }

        public GameObject Spawn(GameObject prefab)
        {
            GameObject prefabObject = prefab.gameObject;
            RegisterPools(prefabObject);
            
            if (_objectsPool.Has(prefabObject))
            {
                GameObject instance = _objectsPool.Get(prefabObject);
                return instance;
            }

            return _container.InstantiatePrefab(prefab);
        }

        public T Spawn<T>() where T : Component
        {
            throw new System.NotImplementedException();
        }

        public T Spawn<T, TArgs>(TArgs args) where T : Component, IInitializable<TArgs>
        {
            throw new System.NotImplementedException();
        }
        

        public T Spawn<T, TArgs>(T prefab, TArgs args) where T : Component, IInitializable<TArgs>
        {
            throw new System.NotImplementedException();
        }
        
        private void RegisterPools(GameObject prefab)
        {
            var provider = prefab.GetComponent<ObjectPoolProvider>();

            if (provider == null)
                return;

            foreach (var config in provider.PoolConfigs)
            {
                if (!_objectsPool.Has(config.Prefab))
                    _objectsPool.Register(config);
            }
        }
    }
}