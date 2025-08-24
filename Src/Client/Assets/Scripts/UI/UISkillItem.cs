using Battle;
using Common.Data;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UISkillItem : ListView.ListViewItem {

    public Skill item;
	public Image background;

    public Text title;
    public Text level;
    public Image icon;

	public Sprite normalBg;
	public Sprite selectedBg;


    public override void onSelected(bool selected)
    {
        background.overrideSprite = selected ? selectedBg : normalBg;
    }

    public void SetItem(Skill item, UISkill owner, bool equiped)
    {
        this.item = item;

        if (title != null) title.text = item.Define.Name;
        if (level != null) level.text = item.Define.UnlockLevel.ToString();
        if (icon != null) icon.overrideSprite = Resloader.Load<Sprite>(item.Define.Icon);
    }
}
