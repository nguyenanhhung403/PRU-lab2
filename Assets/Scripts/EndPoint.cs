using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EndPoint : MonoBehaviour
{
	[Header("Requirements")]
	[SerializeField] private string playerTag = "Player";
	[SerializeField] private int requiredCoins = 30;
	[Tooltip("Freeze gameplay when showing end screen")] 
	[SerializeField] private bool pauseOnEnd = true;

	private void Reset()
	{
		var col = GetComponent<Collider2D>();
		if (col != null) col.isTrigger = true;
	}

	private void OnTriggerEnter2D(Collider2D other)
	{
		if (!other.CompareTag(playerTag)) return;

		int currentCoins = GameManager.Instance != null ? GameManager.Instance.GetScore() : 0;
		if (currentCoins < requiredCoins)
		{
			// Not enough coins yet; do nothing (or add feedback here if desired)
			return;
		}

		// Enough coins: show end screen
		if (UI.instance != null)
		{
			UI.instance.ShowGameOverPanel();
		}
		else if (GameManager.Instance != null)
		{
			// Fallback: load end scene if UI not present but GameManager has method
			GameManager.Instance.GameOver();
		}

		if (pauseOnEnd) Time.timeScale = 0f;
	}
} 