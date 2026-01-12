using UnityEngine;
using UnityEngine.UI; // (BỔ SUNG)

public class UILoss : UICanvas
{
    // --- (PHẦN BỔ SUNG) ---
    [Header("UI Elements")]
    [Tooltip("Gán nút Chơi Lại (Replay) vào đây")]
    [SerializeField] private Button buttonReplay;
    
    [Tooltip("Gán nút Home vào đây")]
    [SerializeField] private Button buttonHome;
    // --- (HẾT BỔ SUNG) ---

    void Start()
    {
        // --- (PHẦN BỔ SUNG) ---
        // Gán sự kiện cho các nút
        if (buttonReplay != null)
        {
            buttonReplay.onClick.AddListener(OnReplayButton);
        }
        
        if (buttonHome != null)
        {
            buttonHome.onClick.AddListener(OnHomeButton);
        }
        // --- (HẾT BỔ SUNG) ---
    }

    // (HÀM MỚI)
    private void OnReplayButton()
    {

        GameManager.Instance.ReplayLevel();
         SoundManager.Instance.PlayVFXSound(0);
    }

    // (HÀM MỚI)
    private void OnHomeButton()
    {
        // Yêu cầu GameManager quay về Home
        GameManager.Instance.GoToHome();
         SoundManager.Instance.PlayVFXSound(0);
    }

    void Update()
    {
        
    }
}