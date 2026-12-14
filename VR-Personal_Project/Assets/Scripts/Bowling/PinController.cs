using UnityEngine;

public class PinController : MonoBehaviour
{
    private Rigidbody _rigidbody;

    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
    }

    private void OnDisable()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
    }

    public void KnockDown(bool knockDown)
    {
        gameObject.SetActive(false);
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
