using UnityEngine;

public class SpriteMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed;
    
    private RectTransform _rectTransform;
    private Vector2 _moveDirection;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _moveDirection = _rectTransform.offsetMin;
    }

    private void Update()
    {
        _moveDirection.x -= _moveSpeed * Time.deltaTime;
    }
}
