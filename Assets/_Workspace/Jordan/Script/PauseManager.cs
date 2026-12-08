using UnityEngine;

public class PauseManager : MonoBehaviour
{
    [Header("Pause Menu")]
    [SerializeField] private GameObject _pauseMenu;

    private bool _isPaused;

    private void Start()
    {
        _pauseMenu.SetActive(false);
    }

    public void PauseGame()
    {
        _isPaused = true;

        Time.timeScale = 0f;
        _pauseMenu.SetActive(true);
    }

    public void ResumeGame()
    {
        _isPaused = false;

        Time.timeScale = 1f;
        _pauseMenu.SetActive(false);
    }
}