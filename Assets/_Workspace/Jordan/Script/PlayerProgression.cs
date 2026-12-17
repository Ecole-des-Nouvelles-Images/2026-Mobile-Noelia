using UnityEngine;

public class PlayerProgression : MonoBehaviour
{
    [Header("Movement Parameters")]
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _speedMultiplierAugmentation;
    [SerializeField] private float _speedLimitation;

    [Header("Difficulty Thresholds")]
    [SerializeField] private float[] _difficultyThresholds;

    private float _moveSpeedMultiplier = 1f;
    private float _actualProgression;
    private float _actualSpeed;

    private int _currentThreshold;

    public float Distance => _actualProgression;
    public float ActualSpeed => _actualSpeed;

    private void Update()
    {
        UpdateSpeed();
        UpdateDistance();
        UpdateDifficulty();
    }
    
    private void UpdateSpeed()
    {
        _actualSpeed = _moveSpeed * _moveSpeedMultiplier;
        _actualSpeed = Mathf.Min(_actualSpeed, _speedLimitation);
    }
    
    private void UpdateDistance()
    {
        _actualProgression += _actualSpeed * Time.deltaTime;
    }
    
    // Augementation de la vitesse par palier
    private void UpdateDifficulty()
    {
        while (_currentThreshold < _difficultyThresholds.Length &&
               _actualProgression >= _difficultyThresholds[_currentThreshold] &&
               _actualSpeed < _speedLimitation)
        {
            _moveSpeedMultiplier += _speedMultiplierAugmentation;
            _currentThreshold++;
        }
    }
}