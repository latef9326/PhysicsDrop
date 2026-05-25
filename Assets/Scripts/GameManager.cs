using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Settings")]
    public int maxAttempts = 10;

    [Header("UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI attemptsText;
    public GameObject gameOverPanel;

    [HideInInspector] public int score;
    [HideInInspector] public int currentAttempts;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        currentAttempts = maxAttempts;
        UpdateUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    public void UseAttempt()
    {
        currentAttempts--;
        UpdateUI();

        if (currentAttempts <= 0)
            GameOver();
    }

    public void AddScore(int points)
    {
        score += points;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (attemptsText != null)
            attemptsText.text = "Attempts: " + currentAttempts;
    }

    void GameOver()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        BallSpawner spawner = FindFirstObjectByType<BallSpawner>();

        if (spawner != null)
            spawner.enabled = false;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}