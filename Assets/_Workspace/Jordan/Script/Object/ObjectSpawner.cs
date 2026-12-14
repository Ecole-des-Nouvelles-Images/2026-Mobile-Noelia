
using UnityEngine;
using UnityEngine.Splines;

public class ObjectSpawner : MonoBehaviour
{
    [Header("SpawnPoints")]
    [SerializeField] private Transform[] _spawnPoints;

    [Header("Projectile")]
    [SerializeField] private GameObject _projectilePrefab;

    [Header("Spline")]
    [SerializeField] private SplineContainer _splineR;
    [SerializeField] private SplineContainer _splineL;

    [Header("Apparition")]
    [SerializeField] private float _spawnInterval = 2f;

    [Header("Progression de vitesse")]
    [SerializeField] private float _projectileSpeed = 10f;
    [SerializeField] private float _speedMultiplierAugmentation = 0.2f;
    [SerializeField] private float _speedLimitation = 25f;

    [Header("Difficulty Thresholds")]
    [SerializeField] private float[] _difficultyThresholds;

    private float _projectileSpeedMultiplier = 1f;
    private float _actualProjectileSpeed;
    private int _currentThreshold;

    private float _spawnTimer;

    private PlayerProgression _playerProgression;

    private void Awake()
    {
        _playerProgression = GetComponentInParent<PlayerProgression>();

        _actualProjectileSpeed = _projectileSpeed;
    }

    private void Update()
    {
        UpdateProjectileSpeed();

        _spawnTimer += Time.deltaTime;

        if (_spawnTimer >= _spawnInterval)
        {
            SpawnProjectile();
            _spawnTimer = 0f;
        }
    }

    private void UpdateProjectileSpeed()
    {
        _actualProjectileSpeed = _projectileSpeed * _projectileSpeedMultiplier;
        
        if (_actualProjectileSpeed >= _speedLimitation)
            _actualProjectileSpeed = _speedLimitation;
        
        if (_currentThreshold < _difficultyThresholds.Length &&
            _playerProgression.Distance >= _difficultyThresholds[_currentThreshold] &&
            _actualProjectileSpeed < _speedLimitation)
        {
            _projectileSpeedMultiplier += _speedMultiplierAugmentation;
            _currentThreshold++;
        }
    }

    private void SpawnProjectile()
    {
        int randomIndex = Random.Range(0, _spawnPoints.Length);
        Transform spawnPoint = _spawnPoints[randomIndex];

        GameObject projectile = Instantiate(_projectilePrefab, spawnPoint.position, Quaternion.identity);

        SplineContainer selectedSpline;

        if (randomIndex == 0)
        {
            selectedSpline = _splineR;
        }
        else
        {
            selectedSpline = _splineL;
        }

        SplineAnimate splineAnimate = projectile.GetComponent<SplineAnimate>();

        splineAnimate.Container = selectedSpline;
        splineAnimate.MaxSpeed = _actualProjectileSpeed;
        splineAnimate.Restart(true);
    }
}
