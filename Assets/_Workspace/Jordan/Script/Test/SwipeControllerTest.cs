using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SwipeControllerTest : MonoBehaviour
{
    [Header("Swipe")]
    [SerializeField] private float _minimumSwipeDistance;

    [Header("Inclinaison")]
    [SerializeField] private Transform _tiltPivot;
    [SerializeField] private float _maxRotation;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _tiltDuration;

    [Header("Interface")]
    [SerializeField] private Image _leftIndicator;
    [SerializeField] private Image _rightIndicator;
    [SerializeField] private Color _activeColor = Color.green;
    [SerializeField] private Color _inactiveColor = Color.white;

    private Quaternion _initialRotation;
    private Vector2 _touchStartPosition;
    private float _targetRotation;
    private float _tiltTimer;

    private void Start()
    {
        if (_tiltPivot != null)
        {
            _initialRotation = _tiltPivot.localRotation;
        }

        _leftIndicator.color = _inactiveColor;
        _rightIndicator.color = _inactiveColor;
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

            _leftIndicator.color = _inactiveColor;
            _rightIndicator.color = _inactiveColor;
        }

        // Rotation uniquement si un TiltPivot est assigné
        if (_tiltPivot != null)
        {
            Quaternion targetRotation = _initialRotation *
                Quaternion.Euler(0f, 0f, _targetRotation);

            _tiltPivot.localRotation = Quaternion.Lerp(
                _tiltPivot.localRotation,
                targetRotation,
                Time.deltaTime * _rotationSpeed
            );
        }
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
                if (swipeDistance > 0f)
                {
                    // Swipe vers la droite
                    _targetRotation = -_maxRotation;

                    _rightIndicator.color = _activeColor;
                    _leftIndicator.color = _inactiveColor;
                }
                else
                {
                    // Swipe vers la gauche
                    _targetRotation = _maxRotation;

                    _leftIndicator.color = _activeColor;
                    _rightIndicator.color = _inactiveColor;
                }

                _tiltTimer = _tiltDuration;
            }
        }
    }
}