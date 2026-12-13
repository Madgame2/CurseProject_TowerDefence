using System;
using System.Collections.Generic;
using Scenes.SessionRework.Scripts.Services.PrefabsStorage.Interfaces;
using UnityEngine;

namespace Scenes.SessionRework.Scripts.Services.PrefabsStorage.Meta
{
    [CreateAssetMenu(menuName = "Game/Prefabs/PrefabsConfig")]
    public class PrefabsConfigDefenition : ScriptableObject, IPrefabStorage
    {
        [Serializable]
        public struct  Entry
        {
            public ushort Id;
            public GameObject Prefab;
        }
        
        [SerializeField]
        private List<Entry> _prefabsDefinitions;
        
        private Dictionary<ushort,GameObject> _prefabsStorage = new Dictionary<ushort,GameObject>();


        private void OnValidate()
        {
            _prefabsStorage.Clear();
            foreach (var entry in _prefabsDefinitions)
            {
                _prefabsStorage.Add(entry.Id, entry.Prefab);
            }
        }

        public GameObject Get(ushort PrefabId)
        {
            return _prefabsStorage[PrefabId];
        }
    }
}