using UnityEngine;

public class CoinScript : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;
    [SerializeField] private float hitboxRadius;
    [SerializeField] private Transform hitBox;
    [SerializeField] private LayerMask playerLayer;
    private bool playerDetected = false;



    // Update is called once per frame
    void Update()
    {
        HandleCollision();
    }


    private void HandleCollision()
    {
        playerDetected = Physics2D.OverlapCircle(hitBox.position, hitboxRadius, playerLayer);
        if (playerDetected)
        {
            FindObjectOfType<AudioManager>().Play("coinCollected1");
            UI.instance.UpdateCoinText(coinValue);
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(hitBox.position, hitboxRadius);
    }
}
