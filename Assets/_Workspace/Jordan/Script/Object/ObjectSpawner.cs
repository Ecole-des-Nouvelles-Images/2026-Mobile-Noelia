
using System;
using UnityEngine;
using UnityEngine.Splines;
using System.Collections.Generic;
using Unity.VisualScripting;
using Random = UnityEngine.Random;

public class ObjectSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController _playerController;
    [SerializeField] private PlayerProgression _playerProgression;
    [SerializeField] private ScoreManager _scoreManager;
    [Header("SpawnPoints")]
    [SerializeField] private Transform[] _spawnPoints;

    [Header("Projectile")]
    [SerializeField] private GameObject _projectilePrefab;

    [Header("Object Pooling")]
    [SerializeField] private int _poolSize;

    [Header("Spline")]
    [SerializeField] private SplineContainer _splineR;
    [SerializeField] private SplineContainer _splineL;

    [Header("Apparition")]
    [SerializeField] private float _spawnInterval;

    [Header("Progression de vitesse")]
    [SerializeField] private float _projectileSpeed;
    [SerializeField] private float _speedMultiplierAugmentation;
    [SerializeField] private float _speedLimitation;

    [Header("Difficulty Thresholds")]
    [SerializeField] private float[] _difficultyThresholds;
    
    [SerializeField] private List<ProjectileConfiguration> _projectileConfigs;

    private List<GameObject> _projectilePool = new List<GameObject>();

    private float _projectileSpeedMultiplier = 1f;
    private float _actualProjectileSpeed;
    private int _currentThreshold;
    private float _spawnTimer;

    

    private void Awake()
    {
        //_playerProgression = GetComponentInParent<PlayerProgression>();
        //_scoreManager = FindFirstObjectByType<ScoreManager>();

        _actualProjectileSpeed = _projectileSpeed;

        CreatePool();
    }

    private void Update()
    {
        UpdateProjectileSpeed();
        UpdateSpawnTimer();
    }
    
    private void CreatePool() {
        for (int i = 0; i < _poolSize; i++) {
            GameObject projectile = Instantiate(_projectilePrefab, transform.position,Quaternion.identity);

            projectile.SetActive(false);

            ProjectileDamage projectileDamage = projectile.GetComponent<ProjectileDamage>();

            projectileDamage.SetupReferences(_scoreManager, _playerController);

            _projectilePool.Add(projectile);
        }
    }
    
    private void UpdateSpawnTimer()
    {
        _spawnTimer += Time.deltaTime;

        if (_spawnTimer >= _spawnInterval)
        {
            SpawnProjectile();
            _spawnTimer = 0f;
        }
    }

    // Augmente progressivement la vitesse des projectile.
    private void UpdateProjectileSpeed()
    {
        _actualProjectileSpeed = _projectileSpeed * _projectileSpeedMultiplier;

        if (_actualProjectileSpeed >= _speedLimitation)
            _actualProjectileSpeed = _speedLimitation;

        if (_currentThreshold < _difficultyThresholds.Length && _playerProgression.Distance >= _difficultyThresholds[_currentThreshold] && _actualProjectileSpeed < _speedLimitation)
        {
            _projectileSpeedMultiplier += _speedMultiplierAugmentation;
            _currentThreshold++;
        }
    }
    
    private void SpawnProjectile()
    {
        GameObject projectile = GetAvailableProjectile();
        
        if (projectile == null)
            return;

        ProjectileConfiguration projectileConfig = _projectileConfigs[Random.Range(0, _projectileConfigs.Count)];
        projectile.GetComponent<ProjectileDamage>().ConfigureProjectile(projectileConfig,_actualProjectileSpeed );
        
        //int randomIndex = Random.Range(0, _spawnPoints.Length);

        //Transform spawnPoint = _spawnPoints[randomIndex];
        //SplineContainer selectedSpline = GetSelectedSpline(randomIndex);

        //ConfigureProjectile(projectile, spawnPoint, selectedSpline);
    }
    
    private SplineContainer GetSelectedSpline(int randomIndex)
    {
        if (randomIndex == 0)
            return _splineR;

        return _splineL;
    }

    // ça met en place le projectile sur sa trajectoire.
    private void ConfigureProjectile(GameObject projectile, Transform spawnPoint, SplineContainer selectedSpline)
    {
        projectile.transform.position = spawnPoint.position;
        projectile.transform.rotation = Quaternion.identity;

        SplineAnimate splineAnimate = projectile.GetComponent<SplineAnimate>();

        splineAnimate.Container = selectedSpline;
        splineAnimate.MaxSpeed = _actualProjectileSpeed;

        projectile.SetActive(true);

        splineAnimate.Restart(true);
    }

    // Recherche un projectile pas utilisé.
    private GameObject GetAvailableProjectile()
    {
        foreach (GameObject projectile in _projectilePool)
        {
            if (!projectile.activeInHierarchy)
                return projectile;
        }
        return null;
    }

    [Serializable]
    public struct ProjectileConfiguration {
        public Transform SpawnPoint;
        public SplineContainer SplineContainer;
        public float Damage;
        public List<PlayerPos> DamagedPos;
    }
}