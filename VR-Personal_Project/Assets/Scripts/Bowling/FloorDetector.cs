using System;
using UnityEngine;

public class FloorDetector : MonoBehaviour
{
    private PinController _pinController;

    private void Awake()
    {
        CacheComponents();
    }
    
    private void OnTriggerEnter(Collider col)
    {
        if (col.CompareTag("Ground"))
        {
            _pinController.KnockDown(true);
        }
    }
    
    private void CacheComponents()
    {
        _pinController = GetComponentInParent<PinController>();
    }
}
