using System;
using System.Collections.Generic;
using Scenes.SessionRework.Scripts.Services.ObjectsPool.Interfaces;
using Scenes.SessionRework.Scripts.Services.ObjectsPool.Meta;
using UnityEngine;
using UnityEngine.Pool;
using Zenject;
using Object = UnityEngine.Object;

namespace Scenes.SessionRework.Scripts.Services.ObjectsPool.Implementation
{
    public class GameObjectsPool : IObjectsPool, IInitializable
    {
        [Inject]private readonly DiContainer _container;
        
        private readonly Dictionary<GameObject,
            UnityEngine.Pool.ObjectPool<GameObject>> _pools = new();

        private readonly Dictionary<GameObject, UnityEngine.Pool.ObjectPool<GameObject>>
            _instanceToPool = new();
        
        private readonly Dictionary<GameObject, Transform> _roots = new();
        private Transform _root;

        public void Initialize()
        {
            var root = new GameObject("[ObjectPools]");
            _root = root.transform;
        }

        public void Register(PoolConfig config)
        {
            if (_pools.ContainsKey(config.Prefab))
                return;

            Transform poolRoot = new GameObject(
                $"{config.Prefab.name}Pool").transform;

            poolRoot.SetParent(_root);
            
            UnityEngine.Pool.ObjectPool<GameObject> pool = null;

            pool = new UnityEngine.Pool.ObjectPool<GameObject>(
                createFunc: () =>
                {
                    GameObject instance = _container.InstantiatePrefab(config.Prefab);
                    instance.transform.SetParent(poolRoot);

                    _instanceToPool.Add(instance, pool);

                    return instance;
                },
                actionOnGet: instance =>
                {
                    instance.SetActive(true);
                    instance.transform.SetParent(null);
                },
                actionOnRelease: instance =>
                {
                    instance.SetActive(false);
                    instance.transform.SetParent(poolRoot);
                },
                actionOnDestroy: Object.Destroy,
                defaultCapacity: config.InitialCapacity
            );

            // Pool warmup
            var prewarmedObjects = new List<GameObject>(config.InitialCapacity);

            for (int i = 0; i < config.InitialCapacity; i++)
            {
                prewarmedObjects.Add(pool.Get());
            }

            foreach (var instance in prewarmedObjects)
            {
                pool.Release(instance);
            }

            _pools.Add(config.Prefab, pool);
            _roots.Add(config.Prefab, poolRoot);
        }
        
        public bool Has(GameObject prefab)
        {
            return _pools.ContainsKey(prefab);
        }

        public GameObject Get(GameObject prefab)
        {
            return _pools[prefab].Get();
        }

        public void Return(GameObject gameObject)
        {
            if (gameObject == null)
                return;

            if (!_instanceToPool.TryGetValue(gameObject, out var pool))
                throw new InvalidOperationException(
                    $"GameObject '{gameObject.name}' does not belong to any pool.");

            pool.Release(gameObject);
        }

        public bool Belong(GameObject gameObject)
        {
            return gameObject != null &&
                   _instanceToPool.ContainsKey(gameObject);
        }
    }
}