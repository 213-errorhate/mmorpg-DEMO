using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITest : UIWindow {

	public Text title;
	
	void Start () {
		
	}

	void Update () {
		
	}

	public void SetTitle(string text) 
	{
		title.text = text;
	}
}
