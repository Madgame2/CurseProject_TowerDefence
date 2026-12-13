using System;
using UnityEngine;

[ExecuteAlways]
public class DefoultNpcHelthBar : NpcHelthBarViewBase
{
    private void Start()
    {
        Initialize(Camera.main);
    }
}
