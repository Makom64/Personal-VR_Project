using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveInput;
    [SerializeField] private float _moveSpeed;
    
    private Rigidbody _rigidbody;
    private Vector3 _moveDirection;

    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        BindInputActions();
    }

    private void FixedUpdate()
    {
        MovePlayer();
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
        _moveDirection.x = ctx.ReadValue< Vector2>().x;
        _moveDirection.z = ctx.ReadValue<Vector2>().y;
    }

    public void OnStopMove(InputAction.CallbackContext ctx)
    {
        _moveDirection = Vector3.zero;
    }

    private void MovePlayer()
    {
        _rigidbody.linearVelocity = _moveDirection * _moveSpeed;
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
