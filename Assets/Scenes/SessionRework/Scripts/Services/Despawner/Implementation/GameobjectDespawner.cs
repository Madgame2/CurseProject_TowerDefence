using Scenes.SessionRework.Scripts.Services.Despawner.Interfaces;
using Scenes.SessionRework.Scripts.Services.ObjectsPool.Interfaces;
using UnityEngine;

namespace Scenes.SessionRework.Scripts.Services.Despawner.Implementation
{
    public class GameobjectDespawner: IDespawner
    {
        private readonly IObjectsPool _objectsPools;

        public GameobjectDespawner(IObjectsPool objectsPools)
        {
            _objectsPools = objectsPools;
        }
        
        public void Despawn(GameObject gameObject)
        {
            if (_objectsPools.Belong(gameObject))
            {
                _objectsPools.Return(gameObject);
                return;
            }
            
            Object.Destroy(gameObject);
        }
    }
}