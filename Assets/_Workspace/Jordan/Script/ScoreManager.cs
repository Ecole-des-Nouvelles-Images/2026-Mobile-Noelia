
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Score")]
    [SerializeField] private float _scoreMultiplier = 10f;

    [Header("Combo")]
    [SerializeField] private float _comboIncrease = 0.5f;
    [SerializeField] private float _maxComboMultiplier = 4f;

    [Header("UI")]
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _comboText;

    private PlayerProgression _playerProgression;
    private float _score;
    private float _previousDistance;
    private int _consecutiveDodges;
    private float _currentComboMultiplier = 1f;
    private int _lastDisplayedScore = -1;

    private void Awake()
    {
        _playerProgression = FindFirstObjectByType<PlayerProgression>();
    }

    private void Start()
    {
        _previousDistance = _playerProgression.Distance;

        UpdateScoreUI();
        UpdateComboUI();
    }

    private void Update()
    {
        UpdateScore();
    }
    
    private void UpdateScore()
    {
        float currentDistance = _playerProgression.Distance;
        float distanceDifference = currentDistance - _previousDistance;

        if (distanceDifference > 0f)
            _score += distanceDifference * _scoreMultiplier * _currentComboMultiplier;

        _previousDistance = currentDistance;

        UpdateScoreUI();
    }
    
    public void RegisterDodge()
    {
        _consecutiveDodges++;
        _currentComboMultiplier = Mathf.Min(1f + _consecutiveDodges * _comboIncrease, _maxComboMultiplier);

        UpdateComboUI();
    }
    
    public void ResetCombo()
    {
        _consecutiveDodges = 0;
        _currentComboMultiplier = 1f;

        UpdateComboUI();
    }
    
    private void UpdateScoreUI()
    {
        int displayedScore = Mathf.FloorToInt(_score);

        if (displayedScore == _lastDisplayedScore)
            return;

        _lastDisplayedScore = displayedScore;
        _scoreText.text = "Score : " + displayedScore;
    }
    
    private void UpdateComboUI()
    {
        if (_comboText != null)
            _comboText.text = "x" + _currentComboMultiplier.ToString("0.0");
    }
}