using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UI : MonoBehaviour
{
    public static UI instance;

    [SerializeField] private GameObject gameOverPanel;
    [Space]
    [SerializeField] private TextMeshProUGUI coinText;

    private int coinCount;

    private void Awake()
    {
        instance = this;
    }


    private void Update()
    {
        
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex);
    }

    public void ShowGameOverPanel() => gameOverPanel.SetActive(true);

    public void UpdateCoinText(int coinValue)
    {
        coinCount++;
        coinText.text = coinCount.ToString();
    }

}
