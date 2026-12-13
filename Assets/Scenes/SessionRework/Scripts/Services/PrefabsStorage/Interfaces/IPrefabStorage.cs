using UnityEngine;

namespace Scenes.SessionRework.Scripts.Services.PrefabsStorage.Interfaces
{
    public interface IPrefabStorage
    {
        GameObject Get(ushort PrefabId);
    }
}