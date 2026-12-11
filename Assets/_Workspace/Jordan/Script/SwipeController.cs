using UnityEngine;
using UnityEngine.InputSystem;

public class SwipeController : MonoBehaviour
{
    [Header("Swipe")]
    [SerializeField] private float _minimumSwipeDistance;

    [Header("Inclinaison")]
    [SerializeField] private Transform _tiltPivot;
    [SerializeField] private float _maxRotation;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _tiltDuration;

    private Quaternion _initialRotation;
    private Vector2 _touchStartPosition;
    private float _targetRotation;
    private float _tiltTimer;

    private void Start()
    {
        _initialRotation = _tiltPivot.localRotation;
    }

    private void Update()
    {
        HandleSwipe();

        if (_tiltTimer > 0f)
        {
            _tiltTimer -= Time.deltaTime;
        }
        else
        {
            _targetRotation = 0f;
        }
        Quaternion targetRotation = _initialRotation * Quaternion.Euler(0f, 0f, _targetRotation);

        _tiltPivot.localRotation = Quaternion.Lerp(_tiltPivot.localRotation, targetRotation, Time.deltaTime * _rotationSpeed);
    }

    private void HandleSwipe()
    {
        if (Touchscreen.current == null)
            return;

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            _touchStartPosition = touch.position.ReadValue();
        }

        if (touch.press.wasReleasedThisFrame)
        {
            Vector2 touchEndPosition = touch.position.ReadValue();

            float swipeDistance = touchEndPosition.x - _touchStartPosition.x;

            if (Mathf.Abs(swipeDistance) >= _minimumSwipeDistance)
            {
                _targetRotation = swipeDistance > 0f ? -_maxRotation : _maxRotation;

                _tiltTimer = _tiltDuration;
            }
        }
    }
}