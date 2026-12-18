using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _playerHealth;
    [Header("Ground Check")]
    [SerializeField] private float _groundNormalThreshold;

    [Header("Slide")]
    [SerializeField] private float _slideDuration;
    [SerializeField] private float _slideHeight;
    [SerializeField] private float _slideRadius;
    [SerializeField] private float _slideSpeed;
    [SerializeField] private float _cameraSlideHeight;

    [Header("Touch Input")]
    [SerializeField] private float _minimumSwipeDistance;
    [SerializeField] private PlayerPos _currentPos;
    
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _tiltDuration;
    [SerializeField] private float _maxRotation;

    [Header("Dodge Parameters")] 
    [SerializeField] private float _dodgeTiming = 0.4f;
    [SerializeField] private float _dodgePerfectTiming = 0.2f;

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
    public float _targetRotation;
    public float _tiltTimer;
    private Quaternion _initialRotation;

    public float MinimumSwipeDistance => _minimumSwipeDistance;
    public PlayerPos CurrentPos => _currentPos;


    public void TakeDamage(float damage) {
        _playerHealth.TakeDamage(damage);
    }

    public bool CanTilt
    {
        get
        {
            return !_isSliding && !_isDead;
        }
    }

    private void Start()
    {
        _initialRotation = _tiltPivot.localRotation;
    }

    private void Awake() {
        _rb = GetComponent<Rigidbody>();
        _capsuleCollider = GetComponentInChildren<CapsuleCollider>();
        _playerProgression = GetComponent<PlayerProgression>();

        _originalColliderHeight = _capsuleCollider.height;
        _originalColliderRadius = _capsuleCollider.radius;
        _originalColliderCenter = _capsuleCollider.center;

        _tiltPivot = transform.Find("TiltPivot");
        _originalTiltPosition = _tiltPivot.localPosition;
        _targetTiltPosition = _originalTiltPosition;
    }

    private void Update()
    {
        UpdateTilt();
        UpdateSlide();
        UpdateTiltPivotPosition();
    }
    
    public void RequestSlide()
    {
        if (_isSliding || !_isGrounded)
            return;

        StartSlide();
    }

    // Initialise la glissade et adapte le collider du joueur.
    private void StartSlide() {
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
    
    // Gère le retour du personnage à sa rotation initiale.
    private void UpdateTilt()
    {
        if (_tiltTimer > 0f)
            _tiltTimer -= Time.deltaTime;
        else
        {

            _targetRotation = 0f;
            TiltPlayer(PlayerPos.Middle);
        }

        Quaternion targetRotation = _initialRotation * Quaternion.Euler(0f, 0f, _targetRotation);

        _tiltPivot.localRotation = Quaternion.Lerp(_tiltPivot.localRotation, targetRotation, Time.deltaTime * _rotationSpeed);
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

    public void TiltPlayer(PlayerPos newPos) {
        _currentPos = newPos;

        if (newPos == PlayerPos.Left) {
            _targetRotation = _maxRotation;
        }
        else if (newPos == PlayerPos.Right) {
            _targetRotation = -_maxRotation;
        }
        //_playerController._targetRotation = swipeDelta.x > 0f ? -_maxRotation : _maxRotation;
        _tiltTimer = _tiltDuration;
        CheckDodgeTiming(newPos);
    }

    private void CheckDodgeTiming(PlayerPos newPos) {
        foreach (var projectile in ProjectileDamage.ActiveProjectiles) {
            if (projectile.IsDamagePos(newPos))continue;
                
            //projectile.TimeBeforeComplet
            
            // faire un if plus grand que ou egal pour le timing perfect et la meme chose pour 
            // le timing correct plus petit ou egal
        }
    }
}