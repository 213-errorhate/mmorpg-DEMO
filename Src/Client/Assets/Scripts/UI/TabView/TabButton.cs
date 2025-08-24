using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TabButton : MonoBehaviour {
	public Sprite activeSprite;
	private Sprite normalSprite;
	public TabView tabView;
	public int tabIndex;
	public bool selected = false;

	private Image tabImage;
	void Start () {
		tabImage = GetComponent<Image>();
		normalSprite = tabImage.sprite;

		GetComponent<Button>().onClick.AddListener(OnClick);
	}

    internal void Select(bool select)
    {
		tabImage.overrideSprite = select ? activeSprite : normalSprite;
    }

	private void OnClick() 
	{
		tabView.SelectTab(tabIndex);
	}
}
