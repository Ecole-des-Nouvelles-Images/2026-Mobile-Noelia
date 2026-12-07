
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("UI")]
    //[SerializeField] private TMP_Text _distanceText;

    [Header("Lane Movement")]
    [SerializeField] private float _laneDistance = 3f;
    [SerializeField] private float _laneChangeSpeed = 10f;

    [Header("Input")]
    // [SerializeField] private InputActionReference _moveLeft;
    // [SerializeField] private InputActionReference _moveRight;
    [SerializeField] private InputActionReference _jump;

    [Header("Jump")]
    [SerializeField] private float _jumpForce = 7f;

    [Header("Slide")]
    [SerializeField] private float _slideDuration = 1f;
    [SerializeField] private float _slideHeight = 0.8f;
    [SerializeField] private float _slideRadius = 0.25f;
    [SerializeField] private Transform _visual;
    [SerializeField] private float _slideVisualScale = 0.5f;

    [Header("Touch Input")]
    [SerializeField] private float _minimumSwipeDistance = 50f;
    
    [Header("Dive")]
    [SerializeField] private float _diveForce = 15f;

    private bool _diveRequested;
    private bool _isDiving;

    private Vector2 _touchStartPosition;

    private int _currentLane = 1;

    private bool _isGrounded;
    private bool _jumpRequested;
    private bool _isDead;
    private bool _isSliding;

    private float _slideTimer;

    // Dimensions initiales du collider.
    private float _originalColliderHeight;
    private float _originalColliderRadius;
    private Vector3 _originalColliderCenter;

    // Dimensions et position initiales du visuel.
    private Vector3 _originalVisualScale;
    private Vector3 _originalVisualPosition;

    private Rigidbody _rb;
    private CapsuleCollider _capsuleCollider;
    private PlayerProgression _playerProgression;

    private int _coins;

    public int Coins => _coins;
    public float Distance => _playerProgression.Distance;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _capsuleCollider = GetComponent<CapsuleCollider>();
        _playerProgression = GetComponent<PlayerProgression>();

        // On mémorise les dimensions initiales du collider.
        _originalColliderHeight = _capsuleCollider.height;
        _originalColliderCenter = _capsuleCollider.center;
        _originalColliderRadius = _capsuleCollider.radius;

        // On mémorise la taille et la position initiales du visuel.
        _originalVisualScale = _visual.localScale;
        _originalVisualPosition = _visual.localPosition;
    }

    private void OnEnable()
    {
        // _moveLeft.action.Enable();
        // _moveRight.action.Enable();
        _jump.action.Enable();
    }

    private void OnDisable()
    {
        // _moveLeft.action.Disable();
        // _moveRight.action.Disable();
        _jump.action.Disable();
    }

    private void Update()
    {
        UpdateDistanceText();
        HandleJumpInput();
        HandleLaneInput();
        HandleTouchInput();
        UpdateSlide();
    }

    private void UpdateDistanceText()
    {
        //_distanceText.text = "Distance : " + Mathf.FloorToInt(_playerProgression.Distance);
    }

    private void HandleJumpInput()
    {
        // if (_jump.action.WasPressedThisFrame() && _isGrounded)
        // {
        //     _jumpRequested = true;
        // }
    }

    private void HandleLaneInput()
    {
        // if (_moveLeft.action.WasPressedThisFrame())
        // {
        //     _currentLane--;
        // }
        //
        // if (_moveRight.action.WasPressedThisFrame())
        // {
        //     _currentLane++;
        // }
        // _currentLane = Mathf.Clamp(_currentLane, 0, 2);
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
                    if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y))
                    {
                        if (swipeDelta.x > 0)
                            _currentLane++;
                        
                        else
                            _currentLane--;
                    }
                    else if (swipeDelta.y > 0 && _isGrounded)
                    {
                        _jumpRequested = true;
                    }
                    else if (swipeDelta.y < 0)
                    {
                        if (_isGrounded)
                        {
                            StartSlide();
                        }
                    }
                    _currentLane = Mathf.Clamp(_currentLane, 0, 2);
                }
            }
        }
    }
    

    private void StartSlide()
    {
        if (_isSliding)
            return;

        _isSliding = true;
        _slideTimer = _slideDuration;

        // On réduit le collider.
        _capsuleCollider.height = _slideHeight;
        _capsuleCollider.radius = _slideRadius;

        // On garde le bas du collider au même niveau.
        _capsuleCollider.center = new Vector3(_originalColliderCenter.x, _originalColliderCenter.y - (_originalColliderHeight - _slideHeight) / 2f, _originalColliderCenter.z);

        // On réduit visuellement le personnage.
        _visual.localScale = new Vector3(_originalVisualScale.x, _originalVisualScale.y * _slideVisualScale, _originalVisualScale.z);

        // On descend le visuel pour garder les pieds au sol.
        _visual.localPosition = new Vector3(_originalVisualPosition.x, _originalVisualPosition.y - _originalVisualScale.y * (1f - _slideVisualScale) / 2f, _originalVisualPosition.z);
    }

    private void UpdateSlide()
    {
        if (!_isSliding)
            return;
        

        _slideTimer -= Time.deltaTime;

        if (_slideTimer <= 0f)
        {
            _isSliding = false;

            // On restaure le collider.
            _capsuleCollider.height = _originalColliderHeight;
            _capsuleCollider.radius = _originalColliderRadius;
            _capsuleCollider.center = _originalColliderCenter;

            // On restaure le visuel.
            _visual.localScale = _originalVisualScale;
            _visual.localPosition = _originalVisualPosition;
        }
    }

    private void FixedUpdate()
    {
        if (_isDead)
            return;

        float targetX = (_currentLane - 1) * _laneDistance;

        float horizontalSpeed = Mathf.Clamp((targetX - transform.position.x) * _laneChangeSpeed, -_laneChangeSpeed, _laneChangeSpeed);

        float verticalSpeed = _rb.linearVelocity.y;

        if (_jumpRequested && _isGrounded)
        {
            verticalSpeed = _jumpForce;
            _isGrounded = false;
            _jumpRequested = false;
        }
        
        if (_diveRequested && !_isGrounded)
        {
            verticalSpeed = -_diveForce;
            _diveRequested = false;
        }
        _rb.linearVelocity = new Vector3(horizontalSpeed, verticalSpeed, _playerProgression.ActualSpeed);
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            _coins++;

            Debug.Log("Coins : " + _coins);

            Destroy(other.gameObject);
        }
    }
}