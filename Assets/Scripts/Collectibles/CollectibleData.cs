using UnityEngine;

[CreateAssetMenu(fileName = "CollectibleData", menuName = "Game/Collectible Data")]
public class CollectibleData : ScriptableObject
{
    [Header("Info")]
    public string id = "coin";             // ID của vật phẩm
    public string displayName = "Coin";    // Tên hiển thị
    [Min(1)] public int scoreValue = 1;    // Điểm nhận được

    [Header("Feedback")]
    public AudioClip sfxPickup;            // Âm thanh khi nhặt
    public GameObject pickupVFX;           // Hiệu ứng khi nhặt
    [Range(0f, 1f)] public float sfxVolume = 1f;

    [Header("Idle Motion")]
    public bool rotateIdle = true;         // Xoay khi đứng yên
    public float rotateSpeed = 90f;
    public bool floatIdle = true;          // Lơ lửng khi đứng yên
    public float floatAmplitude = 0.1f;
    public float floatFrequency = 2f;
}
