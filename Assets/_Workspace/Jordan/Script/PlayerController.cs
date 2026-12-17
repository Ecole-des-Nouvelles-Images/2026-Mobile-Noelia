
using UnityEngine;

public class PlayerController : MonoBehaviour
{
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

    private bool _isGrounded;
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

    public float MinimumSwipeDistance => _minimumSwipeDistance;

    public bool CanTilt
    {
        get
        {
            return _isGrounded && !_isSliding && !_isDead;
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

    private void Update()
    {
        UpdateSlide();
        UpdateTiltPivotPosition();
    }

    // Reçoit une demande de glissade envoyée par le SwipeController.
    public void RequestSlide()
    {
        if (_isSliding || !_isGrounded || _swipeController.IsTilting)
            return;

        StartSlide();
    }

    // Initialise la glissade et adapte le collider du joueur.
    private void StartSlide()
    {
        _isSliding = true;
        _slideTimer = _slideDuration;

        _capsuleCollider.height = _slideHeight;
        _capsuleCollider.radius = _slideRadius;

        _capsuleCollider.center = new Vector3(_originalColliderCenter.x, _originalColliderCenter.y - (_originalColliderHeight - _slideHeight) / 2f, _originalColliderCenter.z);

        _targetTiltPosition = _originalTiltPosition + Vector3.down * _cameraSlideHeight;
    }

    // Termine la glissade et restaure le collider initial.
    private void UpdateSlide()
    {
        if (!_isSliding)
            return;

        _slideTimer -= Time.deltaTime;

        if (_slideTimer <= 0f)
        {
            _isSliding = false;

            _capsuleCollider.height = _originalColliderHeight;
            _capsuleCollider.radius = _originalColliderRadius;
            _capsuleCollider.center = _originalColliderCenter;

            _targetTiltPosition = _originalTiltPosition;
        }
    }

    // Déplace progressivement le TiltPivot pendant la glissade.
    private void UpdateTiltPivotPosition()
    {
        _tiltPivot.localPosition = Vector3.Lerp(_tiltPivot.localPosition, _targetTiltPosition, Time.deltaTime * _slideSpeed);
    }

    private void FixedUpdate()
    {
        if (_isDead)
            return;

        _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, _playerProgression.ActualSpeed);
    }

    // Vérifie si le joueur touche une surface qui peut le soutenir.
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