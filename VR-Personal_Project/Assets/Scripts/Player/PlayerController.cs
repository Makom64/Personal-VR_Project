using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private InputActionReference _gripInput;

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
        // 좌측 그립 버튼
        _gripInput.action.Enable();
        _gripInput.action.performed += OnLeftGrip;
        _gripInput.action.canceled += OnLeftGripStop;
    }

    private void UnbindInputActions()
    {
        // 좌측 그립 버튼
        _gripInput.action.performed -= OnLeftGrip;
        _gripInput.action.canceled -= OnLeftGripStop;
        _gripInput.action.Disable();
    }

    private void OnLeftGrip(InputAction.CallbackContext ctx)
    {
        
    }
    
    private void OnLeftGripStop(InputAction.CallbackContext ctx)
    {
        
    }
}
