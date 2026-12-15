using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class PinController : MonoBehaviour
{
    [SerializeField] private float _knockDownAngle;
    [SerializeField] private float _deactiveTime;
    [SerializeField] private LayerMask _ballLayerMask;

    private Transform _initialPosition;
    private WaitForSeconds _deactiveDelay;
    private Coroutine _knockDownRoutine;
    private Rigidbody _rigidbody;
    private ObservableProperty<float> _currentAngle = new(0.0f);

    private void Awake()
    {
        CacheComponents();
        _deactiveDelay = new WaitForSeconds(_deactiveTime);
    }

    private void OnEnable()
    {
        _initialPosition = transform;
        ResetMovementAndRotation();
    }

    private void OnDisable()
    {
        ResetMovementAndRotation();
    }

    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Balls") || col.gameObject.CompareTag("Pins"))
        {
            _knockDownRoutine = StartCoroutine(KnockDownCheckRoutine());
        }
    }

    private IEnumerator KnockDownCheckRoutine()
    {
        yield return _deactiveDelay;
        if ((_currentAngle.Value = Vector3.Angle(Vector3.up, transform.up)) > _knockDownAngle)
        {
            KnockDown(true);
        }
        else
        {
            ResetMovementAndRotation();
            ResetPosition(_initialPosition);
        }
    }
    
    private void ResetMovementAndRotation()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }

    private void KnockDown(bool knockDown)
    {
        gameObject.SetActive(false);
    }

    public void ResetPosition(Transform pos)
    {
        transform.position = pos.position;
        StopCoroutine(_knockDownRoutine);
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
