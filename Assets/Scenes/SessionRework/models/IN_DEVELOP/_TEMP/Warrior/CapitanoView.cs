using System;
using UnityEngine;

public class CapitanoView : NpcView, IVelocityState
{
    private static readonly int VelocityCode = Animator.StringToHash("Velocity");
    public Vector3 Velocity { get; set; }

    private void Update()
    {
        animator.SetFloat(VelocityCode, Velocity.magnitude);
    }
}
