using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody _rigidbody;

    private void Awake()
    {
        CacheComponents();
    }

    public void OnMove(InputAction.CallbackContext ctx)
    {
        
    }

    public void OnStopMove(InputAction.CallbackContext ctx)
    {
        
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
