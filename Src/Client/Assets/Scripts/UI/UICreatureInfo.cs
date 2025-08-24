using Entities;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UICreatureInfo : MonoBehaviour
{

    public TextMeshProUGUI Name;
    public Slider HpBar;
    public Slider MpBar;
    public TextMeshProUGUI HpText;
    public TextMeshProUGUI MpText;

    public UIBuffIcons UIBuffIcons;

    private Creature target;
    public Creature Target 
    {
        get { return target; }
        set 
        {
            target = value;
            UIBuffIcons.SetOwner(value);
            UpdateUI();
        }
    }
    
    void Start()
    {
        
    }

    void UpdateUI()
    {
        if (target == null) return;
        Name.text = string.Format("{0} Lv.{1}", target.Name, target.Info.Level);

        HpBar.maxValue = target.Attributes.MaxHP;
        HpBar.value = Mathf.Lerp(HpBar.value, target.Attributes.HP, 0.25f);
        HpText.text = string.Format("{0}/{1}", target.Attributes.HP, target.Attributes.MaxHP);

        MpBar.maxValue = target.Attributes.MaxMP;
        MpBar.value = Mathf.Lerp(MpBar.value, target.Attributes.MP, 0.25f);
        MpText.text = string.Format("{0}/{1}", target.Attributes.MP, target.Attributes.MaxMP);
    }

    private void Update()
    {
        UpdateUI();
    }
}
