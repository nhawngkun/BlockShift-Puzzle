using System.Collections;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [Tooltip("Gán file LevelDatabase của bạn vào đây")]
    [SerializeField] private LevelDatabase levelDatabase;

    private GameObject currentLevelInstance;
    private LevelData currentLevelData;
    
    // (Constructor của bạn)
    public GameManager(int currentLevelIndex)
    {
        this.CurrentLevelIndex = currentLevelIndex;
    }
    public int CurrentLevelIndex { get; private set; } = -1;

    private const string LEVEL_STATUS_KEY = "LS";
    private const string TOTAL_MONEY_KEY = "TM";

    private bool isGameActive = false;
    private float currentTimer = 0f;
    
    // ✅ THAY ĐỔI: Đổi tên biến để theo dõi số Trays
    private int traysRemaining = 0;

    public float CurrentTimer => currentTimer;

    public enum LevelStatus
    {
        Locked,
        Unlocked,
        Completed
    }

    public override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        Application.targetFrameRate = 40;
    }

    void Update()
    {
        if (isGameActive)
        {
            currentTimer -= Time.deltaTime;

            if (currentTimer <= 0)
            {
                currentTimer = 0;
                LoseGame();
            }
        }
    }

    // --- (Các hàm GetLevelCount, GetLevelStatus, UnlockLevel, CompleteLevel giữ nguyên) ---
    #region Level Status Functions
    public int GetLevelCount()
    {
        return levelDatabase != null ? levelDatabase.allLevels.Count : 0;
    }

    public LevelStatus GetLevelStatus(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= GetLevelCount())
        {
            return LevelStatus.Locked;
        }
        LevelData levelData = levelDatabase.allLevels[levelIndex];
        int defaultStatus = levelData.unlockedByDefault ? (int)LevelStatus.Unlocked : (int)LevelStatus.Locked;
        return (LevelStatus)PlayerPrefs.GetInt(LEVEL_STATUS_KEY + levelIndex, defaultStatus);
    }

    public void UnlockLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= GetLevelCount()) return;
        if (GetLevelStatus(levelIndex) == LevelStatus.Locked)
        {
            PlayerPrefs.SetInt(LEVEL_STATUS_KEY + levelIndex, (int)LevelStatus.Unlocked);
            PlayerPrefs.Save();
        }
    }

    public void CompleteLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= GetLevelCount())
        {
            return;
        }
        PlayerPrefs.SetInt(LEVEL_STATUS_KEY + levelIndex, (int)LevelStatus.Completed);
        int nextLevelIndex = levelIndex + 1;
        if (nextLevelIndex < GetLevelCount())
        {
            UnlockLevel(nextLevelIndex);
        }
        PlayerPrefs.Save();
    }
    #endregion

    /// <summary>
    /// Tải (Instantiate) prefab của level được chọn. (ĐÃ CẬP NHẬT)
    /// </summary>
    public void LoadLevel(int levelIndex)
    {
        if (GetLevelStatus(levelIndex) == LevelStatus.Locked)
        {
            Debug.LogWarning($"Bạn đang cố tải Level {levelIndex + 1} đang bị khóa!");
            return;
        }

        UnloadCurrentLevel();

        // Tải level mới
        currentLevelData = levelDatabase.allLevels[levelIndex];
        currentLevelInstance = Instantiate(currentLevelData.levelPrefab);
        CurrentLevelIndex = levelIndex;

        currentTimer = currentLevelData.timeLimit;
        isGameActive = true;

        // ✅ LOGIC MỚI: Tự động đếm tất cả Trays trong level
        Tray[] allTraysInLevel = currentLevelInstance.GetComponentsInChildren<Tray>();
        traysRemaining = allTraysInLevel.Length;
        Debug.Log($"Level {levelIndex + 1} đã tải. Mục tiêu: Đưa {traysRemaining} Trays ra ngoài.");

        // Kiểm tra nếu level không có tray nào (level rỗng)
        if (traysRemaining == 0)
        {
            Debug.LogWarning("Level này không có Tray nào. Tự động thắng.");
            WinGame();
        }
    }

    public void UnloadCurrentLevel()
    {
        isGameActive = false;
        if (currentLevelInstance != null)
        {
            Destroy(currentLevelInstance);
            currentLevelInstance = null;
        }
        CurrentLevelIndex = -1;
    }

    // ✅ XÓA HÀM `SetInitialBlockCount`
    
    // ✅ XÓA HÀM `OnBlockDestroyed`

    // ✅ HÀM MỚI: Được gọi bởi Tray.cs khi một Tray thoát ra thành công
    public void OnTrayExited()
    {
        if (!isGameActive) return;

        traysRemaining--; // Giảm số Trays còn lại

        Debug.Log($"Một Tray đã thoát! Còn lại: {traysRemaining}");

        if (traysRemaining <= 0)
        {
            WinGame(); // Hết Trays -> Thắng
        }
    }


    private void WinGame()
    {
        if (!isGameActive) return; // Đảm bảo chỉ Win 1 lần
        
        isGameActive = false;
        Debug.Log("THẮNG LEVEL!");

        CompleteLevel(CurrentLevelIndex);

        StartCoroutine(win());
    }
    private IEnumerator win()
    {
        yield return new WaitForSeconds(2f); // Chờ 2s để xem hiệu ứng
        int reward = currentLevelData.moneyReward;
        AddMoney(reward);
        SoundManager.Instance.PlayVFXSound(4);

        UIManager.Instance.CloseUI<UIGameplay>(0f);
        UIWin uiWin = UIManager.Instance.OpenUI<UIWin>();
        if (uiWin != null)
        {
            uiWin.Setup(reward);
        }
    }

    private void LoseGame()
    {
        if (!isGameActive) return; // Đảm bảo chỉ Lose 1 lần

        isGameActive = false;
        Debug.Log("THUA LEVEL!");
        SoundManager.Instance.PlayVFXSound(2);
        UIManager.Instance.CloseUI<UIGameplay>(0f);
        UIManager.Instance.OpenUI<UILoss>();
    }

    // --- (Các hàm GoToHome, ReplayLevel, LoadNextLevel, AddMoney, GetTotalMoney giữ nguyên) ---
    #region Navigation and Money
    public void GoToHome()
    {
        UnloadCurrentLevel();
        UIManager.Instance.CloseAll();
        UIManager.Instance.OpenUI<UIMenuHome>();
    }

    public void ReplayLevel()
    {
        UIManager.Instance.CloseUI<UILoss>(0f);
        LoadLevel(CurrentLevelIndex);
        UIManager.Instance.OpenUI<UIGameplay>();
    }

    public void LoadNextLevel()
    {
        UIManager.Instance.CloseUI<UIWin>(0f);
        int nextLevel = CurrentLevelIndex + 1;

        if (nextLevel >= GetLevelCount())
        {
            Debug.Log("Đã hoàn thành level cuối!");
            GoToHome();
        }
        else
        {
            LoadLevel(nextLevel);
            UIManager.Instance.OpenUI<UIGameplay>();
        }
    }

    public void AddMoney(int amount)
    {
        int totalMoney = GetTotalMoney();
        totalMoney += amount;
        PlayerPrefs.SetInt(TOTAL_MONEY_KEY, totalMoney);
        PlayerPrefs.Save();
    }

    public int GetTotalMoney()
    {
        return PlayerPrefs.GetInt(TOTAL_MONEY_KEY, 0);
    }
    #endregion
}