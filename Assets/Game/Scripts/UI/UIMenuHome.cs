using Unity.Mathematics;
using UnityEngine;
using DG.Tweening;
using TMPro; // (BỔ SUNG)

public class UIMenuHome : UICanvas
{

    [SerializeField] private RectTransform tab0RectTransform;
    
    [Header("Level Selection")]
    [SerializeField] private LevelButton levelButtonPrefab;
    [SerializeField] private Transform levelContentParent;
    
   
    [Header("Money Display")]
    [Tooltip("Gán Text (TextMeshPro) hiển thị tổng tiền vào đây")]
    [SerializeField] private TextMeshProUGUI textTotalMoney;
   


    public void PlayBtn()
    {
       
    }


    public void Setting()
    {
        UIManager.Instance.OpenUI<UISetting>();
        SoundManager.Instance.PlayVFXSound(0);
    }
    public void home()
    {
        UIManager.Instance.CloseUI<UIMenuHome>(0.3f);
        SoundManager.Instance.PlayVFXSound(0);
        UIManager.Instance.OpenUI<UIMenuPlay>();

    }

    
    public override void Setup()
    {
        base.Setup();
        
        
        UpdateTotalMoney();
        
      
        PopulateLevelButtons();
    }

    // (HÀM MỚI)
    private void UpdateTotalMoney()
    {
        if (textTotalMoney != null && GameManager.Instance != null)
        {
            textTotalMoney.text = GameManager.Instance.GetTotalMoney().ToString();
        }
    }
    
    private void PopulateLevelButtons()
    {
        if (levelButtonPrefab == null || levelContentParent == null)
        {
            Debug.LogWarning("Chưa gán Prefab Nút Level hoặc Content Parent trong UIMenuHome.");
            return;
        }

        // Xóa các nút cũ
        foreach (Transform child in levelContentParent)
        {
            Destroy(child.gameObject);
        }

        int levelCount = GameManager.Instance.GetLevelCount();

        for (int i = 0; i < levelCount; i++)
        {
            LevelButton newButton = Instantiate(levelButtonPrefab, levelContentParent);
            GameManager.LevelStatus status = GameManager.Instance.GetLevelStatus(i);
            newButton.Setup(i, status);
        }
    }

  
    

    
}