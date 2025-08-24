using Managers;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITeamItem : ListView.ListViewItem {

	public Text nickname;
	public Image classIcon;
	public Image leaderIcon;

	public Image background;

	public int idx;
	public NCharacterInfo Info;
    public override void onSelected(bool selected)
    {
		background.enabled = selected ? true : false;
    }
    void Start () {
		background.enabled = false;
	}
	
	public void SetMemberInfo(int idx, NCharacterInfo item, bool isLeader)
    {
		this.idx = idx;
		this.Info = item;
		if (nickname != null) nickname.text = Info.Level.ToString().PadRight(4)+ Info.Name;
		if (classIcon != null) classIcon.overrideSprite = SpriteManager.Instance.classSprites[(int)Info.Class - 1];
		if (leaderIcon != null) leaderIcon.gameObject.SetActive(isLeader);
    }
}
