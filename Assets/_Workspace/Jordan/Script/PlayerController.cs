
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference _jump;

    [Header("Jump")]
    [SerializeField] private float _jumpForce = 7f;

    [Header("Ground Check")]
    [SerializeField] private float _groundNormalThreshold = 0.5f;

    [Header("Slide")]
    [SerializeField] private float _slideDuration = 1f;
    [SerializeField] private float _slideHeight = 1f;
    [SerializeField] private float _slideRadius = 0.25f;
    [SerializeField] private float _slideSpeed = 8f;
    [SerializeField] private float _cameraSlideHeight = 0.5f;
    
    [Header("Touch Input")]
    [SerializeField] private float _minimumSwipeDistance = 50f;

    private Vector2 _touchStartPosition;

    private bool _isGrounded;
    private bool _jumpRequested;
    private bool _isDead;
    private bool _isSliding;
    private Transform _tiltPivot;

    private float _slideTimer;

    private float _originalColliderHeight;
    private float _originalColliderRadius;
    private Vector3 _originalColliderCenter;

    private Vector3 _originalTiltPosition;
    private Vector3 _targetTiltPosition;

    private Rigidbody _rb;
    private CapsuleCollider _capsuleCollider;
    private PlayerProgression _playerProgression;
    private SwipeController _swipeController;

    private int _coins;

    public int Coins => _coins;
    public float Distance => _playerProgression.Distance;

    public bool CanTilt
    {
        get
        {
            return _isGrounded &&
                   !_isSliding &&
                   !_jumpRequested &&
                   !_isDead;
        }
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _capsuleCollider = GetComponentInChildren<CapsuleCollider>();
        _playerProgression = GetComponent<PlayerProgression>();
        _swipeController = GetComponent<SwipeController>();

        _originalColliderHeight = _capsuleCollider.height;
        _originalColliderRadius = _capsuleCollider.radius;
        _originalColliderCenter = _capsuleCollider.center;
        _tiltPivot = transform.Find("TiltPivot");

        _originalTiltPosition = _tiltPivot.localPosition;
        _targetTiltPosition = _originalTiltPosition;
    }

    private void OnEnable()
    {
        _jump.action.Enable();
    }

    private void OnDisable()
    {
        _jump.action.Disable();
    }

    private void Update()
    {
        HandleTouchInput();
        UpdateSlide();
        UpdateTiltPivotPosition();
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == UnityEngine.TouchPhase.Began)
            {
                _touchStartPosition = touch.position;
            }

            if (touch.phase == UnityEngine.TouchPhase.Ended)
            {
                Vector2 swipeDelta = touch.position - _touchStartPosition;

                if (swipeDelta.magnitude >= _minimumSwipeDistance)
                {
                    if (Mathf.Abs(swipeDelta.y) > Mathf.Abs(swipeDelta.x))
                    {
                        // Saut
                        if (swipeDelta.y > 0 &&
                            _isGrounded &&
                            !_swipeController.IsTilting &&
                            !_isSliding)
                        {
                            _jumpRequested = true;
                        }

                        // Accroupissement
                        else if (swipeDelta.y < 0 &&
                                 _isGrounded &&
                                 !_swipeController.IsTilting &&
                                 !_jumpRequested)
                        {
                            StartSlide();
                        }
                    }
                }
            }
        }
    }

    private void StartSlide()
    {
        if (_isSliding ||
            !_isGrounded ||
            _swipeController.IsTilting ||
            _jumpRequested)
        {
            return;
        }

        _isSliding = true;
        _slideTimer = _slideDuration;

        // Réduction du collider
        _capsuleCollider.height = _slideHeight;
        _capsuleCollider.radius = _slideRadius;

        _capsuleCollider.center = new Vector3(
            _originalColliderCenter.x,
            _originalColliderCenter.y - (_originalColliderHeight - _slideHeight) / 2f,
            _originalColliderCenter.z
        );

        // Déplacement du TiltPivot vers le bas
        _targetTiltPosition = _originalTiltPosition +
                              Vector3.down * _cameraSlideHeight;
    }

    private void UpdateSlide()
    {
        if (!_isSliding)
            return;

        _slideTimer -= Time.deltaTime;

        if (_slideTimer <= 0f)
        {
            _isSliding = false;

            // Restauration du collider
            _capsuleCollider.height = _originalColliderHeight;
            _capsuleCollider.radius = _originalColliderRadius;
            _capsuleCollider.center = _originalColliderCenter;

            // Retour du TiltPivot à sa position initiale
            _targetTiltPosition = _originalTiltPosition;
        }
    }

    private void UpdateTiltPivotPosition()
    {
        _tiltPivot.localPosition = Vector3.Lerp(
            _tiltPivot.localPosition,
            _targetTiltPosition,
            Time.deltaTime * _slideSpeed
        );
    }

    private void FixedUpdate()
    {
        if (_isDead)
            return;

        float verticalSpeed = _rb.linearVelocity.y;

        // Saut
        if (_jumpRequested)
        {
            if (_isGrounded &&
                !_swipeController.IsTilting &&
                !_isSliding)
            {
                verticalSpeed = _jumpForce;
                _isGrounded = false;
            }

            _jumpRequested = false;
        }

        _rb.linearVelocity = new Vector3(
            0f,
            verticalSpeed,
            _playerProgression.ActualSpeed
        );
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > _groundNormalThreshold)
            {
                _isGrounded = true;
                return;
            }
        }
    }
}