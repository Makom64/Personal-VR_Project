using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class PinController : MonoBehaviour
{
    [Header("넘어짐 기준 각도")][SerializeField] private float _knockDownAngle;
    [Header("넘어짐 판정 시간")][SerializeField] private float _deactiveTime;

    private Transform _initialPosition; // 초기 위치
    private Rigidbody _rigidbody;
    private float _elapsedTime; // 경과시간 변수
    private float _currentAngle; // 현재 각도
    private bool _isBumped; // 부딪혔는가

    private bool _isKnockDowned
    {
        get => (_currentAngle = Vector3.Angle(Vector3.up, transform.up)) > _knockDownAngle;
    }

    private void Awake()
    {
        CacheComponents();
    }

    private void OnEnable()
    {
        _initialPosition = transform;
        ResetMovementAndRotation();
    }

    private void Update()
    {
        // 넘어짐 판정 시작
        if (_isBumped)
        {
            _elapsedTime += Time.deltaTime;
        }
        // 현재 각도가 넘어짐 판정 각도를 만족하는 경우
        if (_elapsedTime >= _deactiveTime && _isKnockDowned)
        {
            _isBumped = false;
            KnockDown(true);
        }
        // 아니라면 운동량을 초기화하고 처음 위치로 되돌림
        else if (_elapsedTime >= _deactiveTime && !_isKnockDowned)
        {
            _isBumped = false;
            ResetMovementAndRotation();
            ResetPosition(_initialPosition);
            _elapsedTime = 0.0f;
        }
    }

    private void OnDisable()
    {
        ResetMovementAndRotation();
    }

    private void OnCollisionEnter(Collision col)
    {
        // 공이나 핀이 충돌하면 bool 값을 트루로
        if (col.gameObject.CompareTag("Balls") || col.gameObject.CompareTag("Pins"))
        {
            _isBumped = true;
        }
    }
    
    // 핀의 운동량과 회전을 초기화한다
    private void ResetMovementAndRotation()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }

    // 넘어진 핀을 비활성화한다.
    // 점수를 쌓는다.
    private void KnockDown(bool knockDown)
    {
        _elapsedTime = 0.0f;
        gameObject.SetActive(false);
        BowlingManager.Instance.AddScore(10);
    }

    // 초기 위치로 되돌리고
    // 넘어짐 판정 코루틴을 멈춘다.
    public void ResetPosition(Transform pos)
    {
        transform.position = pos.position;
    }

    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }
}
