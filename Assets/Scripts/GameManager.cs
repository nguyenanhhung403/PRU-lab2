using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Score UI")]
    public TextMeshProUGUI scoreText;
    private int score = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        UpdateScoreUI(); // Hiển thị "Score: 0" ngay khi chạy
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";
    }

    // Cộng điểm vào tổng điểm
    public void AddScore(int amount)
    {
        score += amount;

        // Cập nhật điểm lên UI
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();

        // In ra Console mỗi khi điểm được cộng
        Debug.Log("Coin collected! Current score: " + score);
    }

    // Lấy điểm hiện tại
    public int GetScore()
    {
        return score;
    }

    // Reset lại điểm
    public void ResetScore()
    {
        score = 0;
        if (scoreText != null)
            scoreText.text = "Score: 0";
    }

    // Game Over và chuyển sang scene EndGame
    public void GameOver()
    {
        // Ví dụ: chuyển sang EndGame scene
        SceneManager.LoadScene("EndGame");
    }
}
