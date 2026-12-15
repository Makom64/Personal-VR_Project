using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class PinController : MonoBehaviour
{
    [SerializeField] private float _knockDownAngle;
    [SerializeField] private float _deactiveTime;
    [SerializeField] private LayerMask _ballLayerMask;

    private GameObject GameObject {get => gameObject;}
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
        ResetMovementAndRotation();
    }

    private void OnDisable()
    {
        ResetMovementAndRotation();
    }

    private void ResetMovementAndRotation()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }

    private void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.layer ==  _ballLayerMask)
        {
            
        }
    }

    private IEnumerator KnockDownCheckRoutine()
    {
        yield return _deactiveDelay;
        
        if ((_currentAngle.Value = Vector3.Angle(Vector3.up, transform.up)) > _knockDownAngle)
        {
            KnockDown(true);
        }
    }

    private void KnockDown(bool knockDown)
    {
        gameObject.SetActive(false);
    }

    public void ResetPosition(Transform pos)
    {
        
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
