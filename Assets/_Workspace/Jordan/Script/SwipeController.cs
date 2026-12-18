
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class SwipeController : MonoBehaviour
{
    [Header("Swipe")]
    [SerializeField] private float _minimumSwipeDistance;

    //[Header("Inclinaison")]
    //[SerializeField] private Transform _tiltPivot;
    
    

    private PlayerController _playerController;
    private Vector2 _touchStartPosition;
    
    // public bool IsTilting
    // {
    //     // sert de conditions maléable que je peux modifier 
    //     get
    //     {
    //         return _playerController._tiltTimer > 0f || Quaternion.Angle(_tiltPivot.localRotation, _playerController._initialRotation) > 1f;
    //     }
    // }

    private void Awake()
    {
        _playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        HandleSwipe();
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
            PlayerPos swipeTarget;
            swipeTarget = swipeDelta.x > 0f ? PlayerPos.Right : PlayerPos.Left;
            _playerController.TiltPlayer(swipeTarget);
            //_playerController._targetRotation = swipeDelta.x > 0f ? -_maxRotation : _maxRotation;
            //_playerController._tiltTimer = _tiltDuration;
        }

        // Swipe vers le bas : glissade.
        if (swipeDelta.magnitude >= _playerController.MinimumSwipeDistance && Mathf.Abs(swipeDelta.y) > Mathf.Abs(swipeDelta.x) && swipeDelta.y < 0f)
            _playerController.RequestSlide();
    }
}