using Common.Data;
using Managers;
using Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPController : MonoBehaviour {

	public int npcID;
	public int mapID;

	private SkinnedMeshRenderer renderer;
	private Animator anim;
	private NPCDefine npc;
	private NpcQuestStatus questStatus;
	private Color orignColor;
	private bool inInteractive = false;
	void Start () {
		renderer = GetComponentInChildren<SkinnedMeshRenderer>();
		anim = GetComponent<Animator>();
		orignColor = renderer.sharedMaterial.color;
		npc = NPCManager.Instance.GetNPCDefine(npcID);
		NPCManager.Instance.UpdateNpcPosition(npcID, mapID,transform.position);
		StartCoroutine(Actions());
		RefreshNpcStatus();
		QuestManager.Instance.onQuestStatusChanged += OnQuestStatusChanged;
	}

	private void OnQuestStatusChanged(Quest quest)
    {
		RefreshNpcStatus();
	}

	private void RefreshNpcStatus()
    {
		questStatus = QuestManager.Instance.GetQuestStatusByNpc(npcID);
		UIWorldElementManager.Instance.AddNpcQuestStatus(transform, questStatus);
    }

	private void OnDestroy()
    {
		QuestManager.Instance.onQuestStatusChanged += OnQuestStatusChanged;
		if (UIWorldElementManager.Instance != null)
			UIWorldElementManager.Instance.RemoveNpcQuestStatus(transform);
	}

	IEnumerator Actions() 
	{
		while (true) 
		{
			if (inInteractive)
				yield return new WaitForSeconds(2f);
			else
				yield return new WaitForSeconds(Random.Range(5f, 10f));

			Relax();
		}
	}	

	private void Relax() 
	{
		anim.SetTrigger("Relax");
	}

	private void Interactive() 
	{
		if (!inInteractive) 
		{
			inInteractive = true;
			StartCoroutine(DoInteractive());
		}
	}

	IEnumerator DoInteractive() 
	{
		yield return FaceToPlayer();
		if (NPCManager.Instance.Interactive(npc))
			anim.SetTrigger("Talk");
		yield return new WaitForSeconds(3f);
		inInteractive = false;
	}
	IEnumerator FaceToPlayer() 
	{
		Vector3 faceTo = (User.Instance.CurrentCharacterObject.transform.position - transform.position).normalized;
		while (Mathf.Abs(Vector3.Angle(gameObject.transform.forward, faceTo)) > 5) 
		{
			gameObject.transform.forward = Vector3.Lerp(gameObject.transform.forward, faceTo, Time.deltaTime * 5f);
			yield return null;
		}
	}

	private void OnMouseDown() 
	{
		if (Vector3.Distance(transform.position, User.Instance.CurrentCharacterObject.transform.position) > 1.5f)
		{
			int npcMapId = NPCManager.Instance.GetNPCMapId(npcID);
            User.Instance.CurrentCharacterObject.StartNav(npcMapId, transform.position);
			return;
        }
			
		Interactive();
	}

	private void OnMouseOver() 
	{
		Highlight(true);
	}

	private void OnMouseEnter() 
	{
		Highlight(true);
	}

	private void OnMouseExit()
	{
		Highlight(false);
	}

    private void Highlight(bool highlight)
    {
		if (highlight)
		{
			if (renderer.sharedMaterial.color != Color.white)
				renderer.sharedMaterial.color = Color.white;
		}
		else 
		{
			if (renderer.sharedMaterial.color != orignColor)
				renderer.sharedMaterial.color = orignColor;
		}
    }
}
