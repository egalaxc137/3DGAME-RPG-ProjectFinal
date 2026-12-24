using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Victory,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameObject victoryScreen;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private Health playerHealth;

    public GameState State { get; private set; } = GameState.Playing;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        playerHealth.OnDeath += TriggerGameOver;
    }

    private void OnDisable()
    {
        playerHealth.OnDeath -= TriggerGameOver;
    }

    private void Start()
    {
        victoryScreen.SetActive(false);
        gameOverScreen.SetActive(false);
    }

    public void TriggerVictory()
    {
        if (State != GameState.Playing) return;

        State = GameState.Victory;
        ShowEndScreen(victoryScreen);
    }

    public void TriggerGameOver()
    {
        if (State != GameState.Playing) return;

        State = GameState.GameOver;
        ShowEndScreen(gameOverScreen);
    }

    private void ShowEndScreen(GameObject screen)
    {
        screen.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("00_MainMenu");
    }
}
