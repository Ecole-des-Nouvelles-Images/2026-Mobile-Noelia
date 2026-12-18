using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Splines;

public class ProjectileDamage : MonoBehaviour
{
    public static List<ProjectileDamage> ActiveProjectiles = new List<ProjectileDamage>();
    
    [SerializeField] private List<PlayerPos> _damagePos;
    [SerializeField] private float _damage;
    private ScoreManager _scoreManager;
    private PlayerController _playerController;
    private SplineAnimate _splineAnimate;

    private bool _hasResolved;

    public float TimeBeforeComplet => _splineAnimate.Duration - _splineAnimate.ElapsedTime;

    private void Awake()
    {
        _splineAnimate = GetComponent<SplineAnimate>();
    }
    
    public void SetupReferences(ScoreManager scoreManager, PlayerController controllers) {
        _scoreManager = scoreManager;
        _playerController = controllers;
    }

    public bool IsDamagePos(PlayerPos pos) {
        return _damagePos.Contains(pos);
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

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        _hasResolved = true;

        playerHealth.TakeDamage(_damage);

        if (_scoreManager != null)
            _scoreManager.ResetCombo();

        gameObject.SetActive(false);
    }
    
    private void OnProjectileCompleted()
    {

        PlayerPos playerPos = _playerController.CurrentPos;
        if (_damagePos.Contains(playerPos)) {
            _playerController.TakeDamage(_damage);
            print("Take damage form Prejectile");
        }
        else
        {
            print("dodge projectile");
        }
        
        gameObject.SetActive(false);
        ActiveProjectiles.Remove(this);


        //if (_hasResolved)
        //    return;

        //_hasResolved = true;

        //if (_scoreManager != null)
        //    _scoreManager.RegisterDodge();

        //
    }
    
    public void ConfigureProjectile(ObjectSpawner.ProjectileConfiguration config, float maxSpeed)
    {
        transform.position = config.SpawnPoint.position;
        transform.rotation = Quaternion.identity;
        
        _splineAnimate.Container = config.SplineContainer;
        _splineAnimate.MaxSpeed = maxSpeed;
        
        _damage = config.Damage;
        _damagePos = config.DamagedPos;
        
        gameObject.SetActive(true);
        _splineAnimate.Restart(true);
        ActiveProjectiles.Add(this);
    }
}