using UnityEngine;
using UnityEngine.Splines;

public class ProjectileDamage : MonoBehaviour
{
    private PlayerHealth _playerHealth;
    private ScoreManager _scoreManager;
    private SplineAnimate _splineAnimate;

    private bool _hasResolved;

    private void Awake()
    {
        _splineAnimate = GetComponent<SplineAnimate>();
        _scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    private void OnEnable()
    {
        if (_splineAnimate != null)
            _splineAnimate.Completed += OnProjectileCompleted;
    }

    private void OnDisable()
    {
        if (_splineAnimate != null)
            _splineAnimate.Completed -= OnProjectileCompleted;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasResolved)
            return;

        _playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (_playerHealth != null)
        {
            _hasResolved = true;

            _playerHealth.TakeDamage();
            _scoreManager.ResetCombo();

            Destroy(gameObject);
        }
    }

    private void OnProjectileCompleted()
    {
        if (_hasResolved)
            return;

        _hasResolved = true;

        _scoreManager.RegisterDodge();

        Destroy(gameObject);
    }
}