using System.Collections.Generic;
using Scenes.SessionRework.Scripts.Services.ObjectsPool.Meta;
using UnityEngine;

namespace Scenes.SessionRework.Scripts.Services.ObjectsPool.Providers
{
    public class ObjectPoolProvider : MonoBehaviour
    {
        [SerializeField] private PoolConfig[] _poolConfigs;

        public IReadOnlyList<PoolConfig> PoolConfigs => _poolConfigs;
    }
}