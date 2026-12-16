
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class SwipeController : MonoBehaviour
{
    [Header("Swipe")]
    [SerializeField] private float _minimumSwipeDistance;

    [Header("Inclinaison")]
    [SerializeField] private Transform _tiltPivot;
    [SerializeField] private float _maxRotation;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _tiltDuration;

    private PlayerController _playerController;

    private Quaternion _initialRotation;
    private Vector2 _touchStartPosition;
    private float _targetRotation;
    private float _tiltTimer;

    public bool IsTilting
    {
        // sert de conditions maléable que je peux modifier 
        get
        {
            return _tiltTimer > 0f || Quaternion.Angle(_tiltPivot.localRotation, _initialRotation) > 1f;
        }
    }

    private void Awake()
    {
        _playerController = GetComponent<PlayerController>();
    }

    private void Start()
    {
        _initialRotation = _tiltPivot.localRotation;
    }

    private void Update()
    {
        HandleSwipe();
        UpdateTilt();
    }

    // Gère le retour du personnage à sa rotation initiale.
    private void UpdateTilt()
    {
        if (_tiltTimer > 0f)
            _tiltTimer -= Time.deltaTime;
        else
            _targetRotation = 0f;

        Quaternion targetRotation = _initialRotation * Quaternion.Euler(0f, 0f, _targetRotation);

        _tiltPivot.localRotation = Quaternion.Lerp(_tiltPivot.localRotation, targetRotation, Time.deltaTime * _rotationSpeed);
    }

    // Détecte les swipes et déclenche l'action correspondante.
    private void HandleSwipe()
    {
        if (Touchscreen.current == null)
            return;

        TouchControl touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
            _touchStartPosition = touch.position.ReadValue();

        if (!touch.press.wasReleasedThisFrame)
            return;

        Vector2 touchEndPosition = touch.position.ReadValue();
        Vector2 swipeDelta = touchEndPosition - _touchStartPosition;

        // Swipe horizontal : inclinaison du personnage.
        if (Mathf.Abs(swipeDelta.x) >= _minimumSwipeDistance)
        {
            if (_playerController.CanTilt && !IsTilting)
            {
                _targetRotation = swipeDelta.x > 0f ? -_maxRotation : _maxRotation;

                _tiltTimer = _tiltDuration;
            }
        }

        // Swipe vers le bas : glissade.
        if (swipeDelta.magnitude >= _playerController.MinimumSwipeDistance && Mathf.Abs(swipeDelta.y) > Mathf.Abs(swipeDelta.x) && swipeDelta.y < 0f)
            _playerController.RequestSlide();
    }
}