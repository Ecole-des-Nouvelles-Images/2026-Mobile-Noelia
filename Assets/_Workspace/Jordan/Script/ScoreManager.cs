using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Score")]
    [SerializeField] private float _scoreMultiplier;

    [Header("UI")]
    [SerializeField] private TMP_Text _scoreText;

    private PlayerProgression _playerProgression;

    private int _score;

    private void Awake()
    {
        _playerProgression = FindFirstObjectByType<PlayerProgression>();
    }

    private void Update()
    {
        UpdateScore();
    }

    private void UpdateScore()
    {
        _score = Mathf.FloorToInt(_playerProgression.Distance * _scoreMultiplier);
        _scoreText.text = "Score : " + _score;
    }
}