using UnityEngine;
using TMPro; // Đã có

public class UIGameplay : UICanvas
{
    [Header("Gameplay Elements")]
    [Tooltip("Gán Text (TextMeshPro) hiển thị thời gian vào đây")]
    [SerializeField] private TextMeshProUGUI textTimer;

    // --- (PHẦN BỔ SUNG) ---
    [Tooltip("Gán Text (TextMeshPro) hiển thị level hiện tại vào đây")]
    [SerializeField] private TextMeshProUGUI textLevel;
    // --- (HẾT BỔ SUNG) ---


    void Start()
    {

    }

    // --- (PHẦN BỔ SUNG) ---
    // UIManager sẽ tự động gọi hàm này khi mở UI
    public override void Setup()
    {
        base.Setup(); // Gọi hàm gốc (nếu có)

        // Cập nhật text level
        if (textLevel != null && GameManager.Instance != null)
        {
            
            int levelDisplay = GameManager.Instance.CurrentLevelIndex + 1;
            textLevel.text = "LEVEL " + levelDisplay.ToString();
        }
    }
    // --- (HẾT BỔ SUNG) ---


    // (CẬP NHẬT)
    void Update()
    {
        // Cập nhật đồng hồ đếm ngược
        if (GameManager.Instance != null)
        {
            float timer = GameManager.Instance.CurrentTimer;
            if (timer < 0) timer = 0;

            // Định dạng thời gian (ví dụ: 01:30)
            int minutes = Mathf.FloorToInt(timer / 60F);
            int seconds = Mathf.FloorToInt(timer % 60F);

            if (textTimer != null)
            {
                textTimer.text = string.Format("{0:00}:{1:00}", minutes, seconds);
            }
        }
    }
    public void OnReplayButton()
    {

        GameManager.Instance.ReplayLevel();
         SoundManager.Instance.PlayVFXSound(0);
    }


    public void OnBackButton()
    {

        GameManager.Instance.GoToHome();
        SoundManager.Instance.PlayVFXSound(0);
    }

    public void OnCompleteLevelButton()
    {

    }
}