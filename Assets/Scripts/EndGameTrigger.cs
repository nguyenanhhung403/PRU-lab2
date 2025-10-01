// 10/1/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using UnityEngine;
using TMPro; // Để làm việc với TextMeshPro
using UnityEngine.SceneManagement; // Để chuyển scene

public class EndGameTrigger : MonoBehaviour
{
    public TextMeshProUGUI coinValueText; // Tham chiếu đến TextMeshPro hiển thị giá trị Coin_Value
    public string endGameSceneName = "EndGameScene"; // Tên của scene kết thúc

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra nếu đối tượng chạm là Player
        if (collision.CompareTag("Player"))
        {
            // Lấy giá trị Coin_Value từ TextMeshPro
            int coinValue = int.Parse(coinValueText.text);

            // Kiểm tra nếu Coin_Value >= 30
            if (coinValue >= 30)
            {
                // Chuyển sang màn hình kết thúc
                SceneManager.LoadScene(endGameSceneName);
            }
        }
    }
}