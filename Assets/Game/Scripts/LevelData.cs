using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [Tooltip("Prefab chứa toàn bộ logic của level (bao gồm BoardManager, Trays,...)")]
    public GameObject levelPrefab;

    [Tooltip("Level này có được mở khóa ngay từ đầu không? (Thường là level 1)")]
    public bool unlockedByDefault = false;

    // --- (PHẦN BỔ SUNG) ---
    [Header("Level Settings")]
    [Tooltip("Thời gian cho phép để hoàn thành level (tính bằng giây)")]
    public float timeLimit = 120f; // Mặc định 2 phút

    [Tooltip("Số tiền nhận được khi thắng level này")]
    public int moneyReward = 100;

    // ✅ ĐÃ XÓA BIẾN 'blocksToDestroy'
}