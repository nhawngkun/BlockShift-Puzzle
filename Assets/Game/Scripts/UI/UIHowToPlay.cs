using UnityEngine;

public class UIHowToPlay : UICanvas
{
   public void BACK()
    {
        UIManager.Instance.CloseUI<UIHowToPlay>(0.3f);
         SoundManager.Instance.PlayVFXSound(0);
    }
}
