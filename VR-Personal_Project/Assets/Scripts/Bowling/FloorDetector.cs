using System;
using UnityEngine;

public class FloorDetector : MonoBehaviour
{
    private PinController _pinController;

    private void Awake()
    {
        CacheComponents();
    }
    
    private void CacheComponents()
    {
        _pinController = GetComponentInParent<PinController>();
    }
}
