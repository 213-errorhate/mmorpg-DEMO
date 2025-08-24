using Entities;
using Managers;
using Models;
using Newtonsoft.Json.Linq;
using SkillBridge.Message;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIAvatar : MonoBehaviour
{
    public Image charIcon;
    public TextMeshProUGUI avatarName;
    public TextMeshProUGUI avatarLevel;
    public TextMeshProUGUI HpText;
    public TextMeshProUGUI MpText;
    public Slider HpBar;
    public Slider MpBar;

    public UIBuffIcons UIBuffIcons;

    void Update()
    {
        Character character = User.Instance.CurrentCharacter;
        NCharacterInfo charInfo = User.Instance.CurrentCharacterInfo;

        if (character == null || charInfo == null) return;

        avatarName.text = string.Format("{0}[{1}]", charInfo.Name, charInfo.Id);
        avatarLevel.text = charInfo.Level.ToString();
        Sprite icon = SpriteManager.Instance.classIcons[(int)charInfo.Class - 1];
        charIcon.overrideSprite = icon;

        HpBar.maxValue = character.Attributes.MaxHP;
        HpBar.value = Mathf.Lerp(HpBar.value, character.Attributes.HP, 0.25f);
        HpText.text = string.Format("{0}/{1}", character.Attributes.HP, character.Attributes.MaxHP);

        MpBar.maxValue = character.Attributes.MaxMP;
        MpBar.value = Mathf.Lerp(MpBar.value, character.Attributes.MP, 0.25f);
        MpText.text = string.Format("{0}/{1}", character.Attributes.MP, character.Attributes.MaxMP);
    }

    public void SetBuffIcon(Creature character)
    {
        UIBuffIcons.SetOwner(character);
    }
}
