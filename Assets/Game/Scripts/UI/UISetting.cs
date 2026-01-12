using UnityEngine;
using UnityEngine.UI;

public class UISetting : UICanvas
{
    [Header("Volume Fill Images")]
    [SerializeField] private Image musicFillImage;
    [SerializeField] private Image sfxFillImage;

    [Header("Volume Buttons (Optional)")]
    [SerializeField] private Button musicIncreaseBtn;
    [SerializeField] private Button musicDecreaseBtn;
    [SerializeField] private Button sfxIncreaseBtn;
    [SerializeField] private Button sfxDecreaseBtn;

    [Header("Settings")]
    [SerializeField] private float volumeStep = 0.1f; // Bước tăng/giảm mỗi lần

    private void Start()
    {
        InitializeVolume();
        SetupButtons();
    }

    private void InitializeVolume()
    {
        // Lấy giá trị volume hiện tại từ SoundManager và cập nhật UI
        if (musicFillImage != null)
        {
            musicFillImage.fillAmount = SoundManager.Instance.GetMusicVolume();
        }

        if (sfxFillImage != null)
        {
            sfxFillImage.fillAmount = SoundManager.Instance.GetSFXVolume();
        }
    }

    private void SetupButtons()
    {
        // Setup buttons nếu có
        if (musicIncreaseBtn != null)
            musicIncreaseBtn.onClick.AddListener(() => AdjustMusicVolume(volumeStep));

        if (musicDecreaseBtn != null)
            musicDecreaseBtn.onClick.AddListener(() => AdjustMusicVolume(-volumeStep));

        if (sfxIncreaseBtn != null)
            sfxIncreaseBtn.onClick.AddListener(() => AdjustSFXVolume(volumeStep));

        if (sfxDecreaseBtn != null)
            sfxDecreaseBtn.onClick.AddListener(() => AdjustSFXVolume(-volumeStep));
    }

    // Điều chỉnh volume của Music
    public void AdjustMusicVolume(float change)
    {
        float newVolume = Mathf.Clamp01(SoundManager.Instance.GetMusicVolume() + change);
        SoundManager.Instance.SetMusicVolume(newVolume);

        if (musicFillImage != null)
        {
            musicFillImage.fillAmount = newVolume;
        }
    }

    // Điều chỉnh volume của SFX
    public void AdjustSFXVolume(float change)
    {
        float newVolume = Mathf.Clamp01(SoundManager.Instance.GetSFXVolume() + change);
        SoundManager.Instance.SetSFXVolume(newVolume);

        if (sfxFillImage != null)
        {
            sfxFillImage.fillAmount = newVolume;
        }
    }

    // Hoặc nếu bạn muốn dùng Slider thay vì Button
    public void OnMusicSliderChanged(float value)
    {
        SoundManager.Instance.SetMusicVolume(value);

        if (musicFillImage != null)
        {
            musicFillImage.fillAmount = value;
        }
    }
    public void Back()
    {
        UIManager.Instance.CloseUI<UISetting>(0.3f);
         SoundManager.Instance.PlayVFXSound(0);
    }

    public void OnSFXSliderChanged(float value)
    {
        SoundManager.Instance.SetSFXVolume(value);
        
        if (sfxFillImage != null)
        {
            sfxFillImage.fillAmount = value;
        }
    }
}