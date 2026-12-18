
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Vie")]
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _currentHealth;
    [SerializeField] private float _healthDrainPerSecond;
    //[SerializeField] private float _damagePerHit;

    [Header("Checkpoint")]
    [SerializeField] private float _checkpointRecovery;

    [Header("UI")]
    [SerializeField] private Slider _healthSlider;

    [Header("Game Over")]
    [SerializeField] private UnityEvent _onDeath;

    private bool _isDead;

    private void Start()
    {
        InitializeHealth();
    }

    private void Update()
    {
        if (_isDead)
            return;

        UpdateHealthDrain();
        UpdateHealthUI();
    }
    
    private void InitializeHealth()
    {
        _currentHealth = _maxHealth;

        _healthSlider.minValue = 0f;
        _healthSlider.maxValue = _maxHealth;

        UpdateHealthUI();
    }
    
    private void UpdateHealthDrain()
    {
        _currentHealth -= _healthDrainPerSecond * Time.deltaTime;
        _currentHealth = Mathf.Clamp(_currentHealth, 0f, _maxHealth);
    }
    
    
    public void TakeDamage(float damage)
    {
        if (_isDead)
            return;

        _currentHealth -= damage;
        _currentHealth = Mathf.Clamp(_currentHealth, 0f, _maxHealth);

        UpdateHealthUI();
    }
    
    public void ReachCheckpoint()
    {
        if (_isDead)
            return;

        _currentHealth += _checkpointRecovery;
        _currentHealth = Mathf.Clamp(_currentHealth, 0f, _maxHealth);

        UpdateHealthUI();
    }
    
    private void UpdateHealthUI()
    {
        _healthSlider.value = _currentHealth;
    }
    
    private void Die()
    {
        if (_isDead)
            return;

        _isDead = true;
        _onDeath.Invoke();
    }
}