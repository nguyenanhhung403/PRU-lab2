using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Collectible : MonoBehaviour
{
    public CollectibleData data;  // Dữ liệu của vật phẩm (coin, bánh mì)
    public string playerTag = "Player"; // Tag của Player để kiểm tra va chạm
    public bool destroyOnPickup = true; // Nếu true thì coin sẽ bị hủy khi nhặt
    public GameObject pickupVFX; // VFX khi nhặt vật phẩm

    private Vector3 _startPos;
    private float _t;

    void Reset()
    {
        // Đảm bảo Collider2D luôn là Trigger
        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    void Awake()
    {
        _startPos = transform.localPosition;
    }

    void Update()
    {
        if (data == null) return;

        // Idle animation: xoay
        if (data.rotateIdle)
            transform.Rotate(0f, 0f, data.rotateSpeed * Time.deltaTime);

        // Idle animation: lơ lửng
        if (data.floatIdle)
        {
            _t += Time.deltaTime * data.floatFrequency;
            var p = _startPos;
            p.y += Mathf.Sin(_t) * data.floatAmplitude;
            transform.localPosition = p;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(playerTag)) return;

        // Cộng điểm qua GameManager
        if (GameManager.Instance != null)
        {
            int scoreToAdd = data != null ? data.scoreValue : 1;
            GameManager.Instance.AddScore(scoreToAdd);

            // In ra Console mỗi khi điểm được cộng
            Debug.Log("Coin collected! Current score: " + GameManager.Instance.GetScore());
        }

        // Cập nhật UI số coin
        if (UI.instance != null)
        {
            //UI.instance.UpdateCoinText();
        }

        // VFX - Hiệu ứng khi nhặt coin
        if (pickupVFX != null)
            Instantiate(pickupVFX, transform.position, Quaternion.identity);

        // Âm thanh nhặt vật phẩm
        if (data != null && data.sfxPickup != null)
            AudioSource.PlayClipAtPoint(data.sfxPickup,
                Camera.main != null ? Camera.main.transform.position : transform.position,
                data.sfxVolume);

        // Huỷ hoặc ẩn coin
        if (destroyOnPickup) Destroy(gameObject);
        else gameObject.SetActive(false);
    }
}
