using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private const string HighScoreKey = "HighScore";

    [Header("Giao diện (UI)")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;

    [Header("Cài đặt Game Over")]
    [SerializeField] private float gameOverDelay = 0.8f;

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public bool IsGameOver { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        Time.timeScale = 1f;

        // Đọc điểm cao nhất đã lưu trên máy
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        UpdateScoreUI();
    }

    private void Update()
    {
        if (IsGameOver && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    public void AddScore(int amount)
    {
        if (IsGameOver) return;
        Score += amount;

        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            PlayerPrefs.Save();
        }

        UpdateScoreUI();
    }

    public void UpdateHP(int currentHP, int maxHP)
    {
        if (hpSlider != null && maxHP > 0)
        {
            hpSlider.value = (float)currentHP / maxHP;
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"SCORE: {Score}";
        }
        if (highScoreText != null)
        {
            highScoreText.text = $"BEST: {HighScore}";
        }
    }

    public void GameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        StartCoroutine(ShowGameOverRoutine());
    }

    private IEnumerator ShowGameOverRoutine()
    {
        // Chờ 0.8s cho hiệu ứng nổ của tàu chạy xong rồi mới đóng băng game
        yield return new WaitForSeconds(gameOverDelay);

        Time.timeScale = 0f;
        if (finalScoreText != null)
        {
            finalScoreText.text = $"SCORE: {Score}\nBEST: {HighScore}";
        }
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
