using Scenes.SessionRework.Scripts.Services.Despawner.Interfaces;
using Scenes.SessionRework.Scripts.Services.ObjectsPool.Interfaces;
using UnityEngine;
using Zenject;

public class AttachedProjectile : MonoBehaviour
{
    [Inject] private readonly IDespawner _despawner;

    public void ReturnToPool()
    {
        _despawner.Despawn(this.gameObject);
    }
}
