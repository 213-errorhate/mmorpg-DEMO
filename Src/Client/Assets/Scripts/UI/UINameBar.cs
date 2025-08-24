using Entities;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
public class UINameBar : MonoBehaviour {

    public Image avatar;
    public Text characterName;
    public UIBuffIcons UIBuffIcons;



    public Creature character;


    // Use this for initialization
    void Start () {
		if(this.character!=null)
        {
            UIBuffIcons.SetOwner(character);

            if (character.Info.Type == CharacterType.Monster)
                avatar.gameObject.SetActive(false);
            else
                avatar.gameObject.SetActive(true);
        }
	}
	
	// Update is called once per frame
	void Update () {
        this.UpdateInfo();
	}

    void UpdateInfo()
    {
        if (this.character != null)
        {
            string name = this.character.Name + " Lv." + this.character.Info.Level;
            if(name != this.characterName.text)
            {
                this.characterName.text = name;
            }
        }
    }
}
