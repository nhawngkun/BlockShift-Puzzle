using UnityEngine;

public class UIMenuPlay : UICanvas
{

    private void Play()
    {
        UIManager.Instance.CloseUI<UIMenuPlay>(0.5f);
        UIManager.Instance.OpenUI<UIMenuHome>();
        SoundManager.Instance.PlayVFXSound(0);
    }
    public void Setting()
    {
        UIManager.Instance.OpenUI<UISetting>();
        SoundManager.Instance.PlayVFXSound(0);

    }

    public void HowToPlay()
    {
        UIManager.Instance.OpenUI<UIHowToPlay>();
        SoundManager.Instance.PlayVFXSound(0);

    }

}
