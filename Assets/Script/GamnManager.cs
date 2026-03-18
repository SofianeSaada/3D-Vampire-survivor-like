using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private bool IsGamePaused;
    public bool IsGameOver { get; private set; }

    [SerializeField] GameObject Canvas;


    void Awake()
    {
        IsGamePaused = false;
        IsGameOver = false;

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PauseGame()
    {
        if (IsGamePaused)
        {
            Time.timeScale = 1f;
        }
        else
        {
            Time.timeScale = 0f;
        }

        IsGamePaused = !IsGamePaused;
    }

    public void TriggerGameOver()
    {
        IsGameOver = true;
        if (Canvas != null)
            Canvas.SetActive(false);

    }
}