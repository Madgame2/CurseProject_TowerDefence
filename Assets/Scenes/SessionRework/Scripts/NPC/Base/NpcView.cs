using System;
using UnityEngine;

public abstract class NpcView : MonoBehaviour
{
    [SerializeField] protected Animator animator;
    
    private void OnDestroy()
    {
        ReturnAllProjectilesToPool();
    }
    
    private void ReturnAllProjectilesToPool()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);

            if (child.TryGetComponent<AttachedProjectile>(out var projectile))
            {
                projectile.ReturnToPool();
            }
        }
    }
}
