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
        UpdateSpeedAndDifficulty();
    }
    
    private void UpdateSpeedAndDifficulty()
    {
        _actualSpeed = _moveSpeed * _moveSpeedMultiplier;

        // Limite la vitesse maximale
        if (_actualSpeed >= _speedLimitation)
        {
            _actualSpeed = _speedLimitation;
        }

        // Calcule la distance parcourue
        _actualProgression += _actualSpeed * Time.deltaTime;

        // Augmente la vitesse lorsque le joueur atteint un seuil
        if (_currentThreshold < _difficultyThresholds.Length && _actualProgression >= _difficultyThresholds[_currentThreshold] && _actualSpeed < _speedLimitation)
        {
            _moveSpeedMultiplier += _speedMultiplierAugmentation;
            _currentThreshold++;
        }
    }
}