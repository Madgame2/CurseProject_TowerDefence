using Scenes.SessionRework.Scripts.Services.ObjectsPool.Meta;
using UnityEngine;

namespace Scenes.SessionRework.Scripts.Services.ObjectsPool.Interfaces
{
    public interface IObjectsPool
    {
        void Register(PoolConfig config);
        bool Has(GameObject prefab);
        GameObject Get(GameObject prefab);
        void Return(GameObject gameObject);
        bool Belong(GameObject gameObject);
    }
}