using UnityEngine;
using UnityEngine.UI; 
using TMPro; 

public class UIWin : UICanvas
{
    
    [Header("UI Elements")]
    [Tooltip("Gán Text (TextMeshPro) hiển thị tiền thưởng vào đây")]
    [SerializeField] private TextMeshProUGUI textMoneyReward;
    
    [Tooltip("Gán nút Next Level vào đây")]
    [SerializeField] private Button buttonNextLevel;
    
    [Tooltip("Gán nút Home vào đây")]
    [SerializeField] private Button buttonHome;
    // --- (HẾT BỔ SUNG) ---

    void Start()
    {
        
        if (buttonNextLevel != null)
        {
            buttonNextLevel.onClick.AddListener(OnNextLevelButton);
        }
        
        if (buttonHome != null)
        {
            buttonHome.onClick.AddListener(OnHomeButton);
        }
        
    }

    
    public void Setup(int moneyReward)
    {
        if (textMoneyReward != null)
        {
            textMoneyReward.text = "+ " + moneyReward.ToString();
        }
    }

    
    private void OnNextLevelButton()
    {
       
        GameManager.Instance.LoadNextLevel();
    }

    // (HÀM MỚI)
    private void OnHomeButton()
    {

        GameManager.Instance.GoToHome();
         SoundManager.Instance.PlayVFXSound(0);
    }

    void Update()
    {
        
    }
}