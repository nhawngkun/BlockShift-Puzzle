using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelButton : MonoBehaviour
{
    [Header("Trạng thái UI")]
    [SerializeField] private GameObject groupLocked;
    [SerializeField] private GameObject groupUnlocked;
    [SerializeField] private GameObject checkmarkCompleted;

    [Header("Văn bản Level")]
    [SerializeField] private TextMeshProUGUI textLevelLocked;
    [SerializeField] private TextMeshProUGUI textLevelUnlocked;
    
    
    [SerializeField] private Image progressBarLocked;
    [SerializeField] private Image progressBarUnlocked;

    [Header("Nút")]
    [SerializeField] private Button button;

    private int levelIndex;
    private bool isLocked;

    /// <summary>
    /// Cấu hình hiển thị cho nút này dựa trên dữ liệu level.
    /// </summary>
    public void Setup(int index, GameManager.LevelStatus status)
    {
        levelIndex = index;
        string levelNumberStr = (index + 1).ToString(); // Hiển thị level 1, 2, 3...

        // Cập nhật text
        if(textLevelLocked) textLevelLocked.text = levelNumberStr;
        if(textLevelUnlocked) textLevelUnlocked.text = levelNumberStr;

        switch (status)
        {
            case GameManager.LevelStatus.Locked:
                isLocked = true;
                if(groupLocked) groupLocked.SetActive(true);
                if(groupUnlocked) groupUnlocked.SetActive(false);
                if (checkmarkCompleted) checkmarkCompleted.SetActive(false);
                
                button.interactable = false;
                break;

            case GameManager.LevelStatus.Unlocked:
                isLocked = false;
                if(groupLocked) groupLocked.SetActive(false);
                if(groupUnlocked) groupUnlocked.SetActive(true);
                if(checkmarkCompleted) checkmarkCompleted.SetActive(false);
                button.interactable = true;
                break;

            case GameManager.LevelStatus.Completed:
                isLocked = false;
                if(groupLocked) groupLocked.SetActive(false);
                if(groupUnlocked) groupUnlocked.SetActive(true);
                if(checkmarkCompleted) checkmarkCompleted.SetActive(true);
                button.interactable = true;
                break;
        }
    }

    private void Start()
    {
        
        button.onClick.AddListener(OnLevelClick);
    }

   
    private void OnLevelClick()
    {
        if (isLocked) return;

        GameManager.Instance.LoadLevel(levelIndex);
         SoundManager.Instance.PlayVFXSound(0);

        // 2. Chuyển đổi UI
        UIManager.Instance.CloseUI<UIMenuHome>(0.3f); 
        UIManager.Instance.OpenUI<UIGameplay>();     
    }
}