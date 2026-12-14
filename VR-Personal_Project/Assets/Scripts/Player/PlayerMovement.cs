using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveInput;
    
    private Rigidbody _rigidbody;

    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        BindInputActions();
    }

    private void OnDisable()
    {
        UnbindInputActions();
    }

    private void BindInputActions()
    {
        // 우측 엄지 스틱
        _moveInput.action.Enable();
        _moveInput.action.performed += OnMove;
        _moveInput.action.canceled += OnStopMove;
    }

    private void UnbindInputActions()
    {
        // 우측 엄지 스틱
        _moveInput.action.performed -= OnMove;
        _moveInput.action.canceled -= OnStopMove;
        _moveInput.action.Disable();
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
