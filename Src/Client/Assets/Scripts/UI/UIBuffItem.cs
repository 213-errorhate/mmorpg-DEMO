using Battle;
using UnityEngine;
using UnityEngine.UI;

public class UIBuffItem : MonoBehaviour
{
    public Image icon;
    public Image overlay;
    private Buff buff;

    internal void SetItem(Buff buff)
    {
        this.buff = buff;
        if (icon != null)
        {
            icon.overrideSprite = Resloader.Load<Sprite>(buff.Define.Icon);
            icon.SetAllDirty();
        }
    }


    void Update()
    {
        if(buff == null) return;
        if (buff.time > 0)
        {
            if (!overlay.enabled) overlay.enabled = true;

            overlay.fillAmount = buff.time / buff.Define.Duration;
        }
        else
        {
            if(overlay.enabled) overlay.enabled = false;
        }
    }
}
