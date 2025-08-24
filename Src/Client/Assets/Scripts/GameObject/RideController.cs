using Entities;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RideController : MonoBehaviour {

	public Transform mountPont;//乘坐着落点
	public EntityController rider;
	public Vector3 offset;
	public Animator anim;

	void Start () {
		anim = GetComponent<Animator>();
	}
	
	void Update () {
		if (mountPont == null || rider == null) return;

		rider.SetRidePosition(mountPont.position + mountPont.TransformDirection(offset));
	}

	public void SetRider(EntityController rider)
	{
		this.rider = rider;
	}

	public void OnEntityEvent(EntityEvent entityEvent, int param)
	{
		switch (entityEvent)
		{
			case EntityEvent.Idle:
				anim.SetBool("Move", false);
				anim.SetTrigger("Idle");
				break;
			case EntityEvent.MoveFwd:
				anim.SetBool("Move", true);
                break;
			case EntityEvent.MoveBack:
				anim.SetBool("Move", true);
                break;
			case EntityEvent.Jump:
				anim.SetTrigger("Jump");
                break;
		}
	}
}
