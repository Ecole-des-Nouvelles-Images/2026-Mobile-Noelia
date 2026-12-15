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
    }

    public void SetScoreManager(ScoreManager scoreManager)
    {
        _scoreManager = scoreManager;
    }

    private void OnEnable()
    {
        _hasResolved = false;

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

            if (_scoreManager != null)
                _scoreManager.ResetCombo();

            gameObject.SetActive(false);
        }
    }

    private void OnProjectileCompleted()
    {
        if (_hasResolved)
            return;

        _hasResolved = true;

        if (_scoreManager != null)
            _scoreManager.RegisterDodge();

        gameObject.SetActive(false);
    }
}