
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference _jump;

    [Header("Jump")]
    [SerializeField] private float _jumpForce;

    [Header("Slide")]
    [SerializeField] private float _slideDuration;
    [SerializeField] private float _slideHeight;
    [SerializeField] private float _slideRadius;
    [SerializeField] private Transform _visual;
    [SerializeField] private float _slideVisualScale;

    [Header("Touch Input")]
    [SerializeField] private float _minimumSwipeDistance;

    [Header("Dive")]
    [SerializeField] private float _diveForce;

    private Vector2 _touchStartPosition;

    private bool _isGrounded;
    private bool _jumpRequested;
    private bool _isDead;
    private bool _isSliding;
    private bool _diveRequested;

    private float _slideTimer;

    // Dimensions du collider.
    private float _originalColliderHeight;
    private float _originalColliderRadius;
    private Vector3 _originalColliderCenter;

    // setting du visual.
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
        _capsuleCollider = GetComponentInChildren<CapsuleCollider>();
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
                    // Swipe vertical vers le haut : saut.
                    if (Mathf.Abs(swipeDelta.y) > Mathf.Abs(swipeDelta.x))
                    {
                        if (swipeDelta.y > 0 && _isGrounded)
                        {
                            _jumpRequested = true;
                        }
                        // Swipe vers le bas : slide ou plongeon.
                        else if (swipeDelta.y < 0)
                        {
                            if (_isGrounded)
                            {
                                StartSlide();
                            }
                            else
                            {
                                _diveRequested = true;
                            }
                        }
                    }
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

        // réduit le collider.
        _capsuleCollider.height = _slideHeight;
        _capsuleCollider.radius = _slideRadius;

        //  garde le bas du collider au même niveau.
        _capsuleCollider.center = new Vector3(_originalColliderCenter.x, _originalColliderCenter.y - (_originalColliderHeight - _slideHeight) / 2f, _originalColliderCenter.z);

        // réduit visuellement le personnage.
        _visual.localScale = new Vector3(_originalVisualScale.x, _originalVisualScale.y * _slideVisualScale, _originalVisualScale.z);
        
        // pour descendre le visual et de garder les pieds au sol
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

            // On récupère le collider.
            _capsuleCollider.height = _originalColliderHeight;
            _capsuleCollider.radius = _originalColliderRadius;
            _capsuleCollider.center = _originalColliderCenter;

            // On récupère le visual.
            _visual.localScale = _originalVisualScale;
            _visual.localPosition = _originalVisualPosition;
        }
    }

    private void FixedUpdate()
    {
        if (_isDead)
            return;

        // Aucun déplacement horizontal.
        float horizontalSpeed = 0f;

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

    // private void OnTriggerEnter(Collider other)
    // {
    //     if (other.CompareTag("Coin"))
    //     {
    //         _coins++;
    //
    //         Debug.Log("Coins : " + _coins);
    //
    //         Destroy(other.gameObject);
    //     }
    // }
}
