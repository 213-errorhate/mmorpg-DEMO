using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICharacterView : MonoBehaviour {

	public GameObject[] characters;

	private int currectCharacter = -1;
	public int CurrectCharacter 
	{
		set { currectCharacter = value; }
		get { return currectCharacter; }
	}
	
	void Update () {
		UpdateCharacter();
	}

	void UpdateCharacter() 
	{
		for (int i = 0; i < characters.Length; i++) 
		{
			characters[i].SetActive(i == currectCharacter);
		}
	}
}
