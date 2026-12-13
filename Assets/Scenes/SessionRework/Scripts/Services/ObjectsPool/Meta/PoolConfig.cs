using UnityEngine;

namespace Scenes.SessionRework.Scripts.Services.ObjectsPool.Meta
{
    [CreateAssetMenu(menuName = "Game/Pooling/Pool Config")]
    public class PoolConfig : ScriptableObject
    {
        public GameObject Prefab;

        public int InitialCapacity;
    }
}