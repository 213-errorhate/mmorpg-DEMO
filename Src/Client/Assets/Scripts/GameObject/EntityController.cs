using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Entities;
using Managers;
using UnityEngine.Assertions.Must;


public class EntityController : MonoBehaviour, IEntityNotify, IEntityController
{

    public Animator anim;
    public Rigidbody rb;
    private AnimatorStateInfo currentBaseState;

    public Entity entity;

    public UnityEngine.Vector3 position;
    public UnityEngine.Vector3 direction;
    Quaternion rotation;

    public UnityEngine.Vector3 lastPosition;
    Quaternion lastRotation;

    public float speed;
    public float animSpeed = 1.5f;
    public float jumpPower = 3.0f;

    public bool isPlayer = false;

    public RideController rideController;
    private int currentRide = 0;
    public Transform rideBone;

    public EntityEffectManager EffectMgr;

    // Use this for initialization
    void Start () {
        if (entity != null)
        {
            EntityManager.Instance.RegisterEntityChangeNotify(entity.entityId, this);
            this.UpdateTransform();
        }

        if (!this.isPlayer)
            rb.useGravity = false;
    }

    void UpdateTransform()
    {
        this.position = GameObjectTool.LogicToWorld(entity.position);
        this.direction = GameObjectTool.LogicToWorld(entity.direction);

        this.rb.MovePosition(this.position);
        this.transform.forward = this.direction;
        this.lastPosition = this.position;
        this.lastRotation = this.rotation;
    }
	
    void OnDestroy()
    {
        if (entity != null)
            Debug.LogFormat("{0} OnDestroy :ID:{1} POS:{2} DIR:{3} SPD:{4} ", this.name, entity.entityId, entity.position, entity.direction, entity.speed);

        if(UIWorldElementManager.Instance!=null)
        {
            UIWorldElementManager.Instance.RemoveCharacterNameBar(this.transform);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (this.entity == null)
            return;

        this.entity.OnUpdate(Time.fixedDeltaTime);

        if (!this.isPlayer)
        {
            this.UpdateTransform();
        }
    }

    public void OnEntityRemoved()
    {
        if (UIWorldElementManager.Instance != null)
            UIWorldElementManager.Instance.RemoveCharacterNameBar(transform);
        Destroy(gameObject);
    }

    public void OnEntityEvent(EntityEvent entityEvent, int param)
    {
        switch(entityEvent)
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
            case EntityEvent.Ride:
                Ride(param);
                break;
        }
        if(rideController != null) rideController.OnEntityEvent(entityEvent, param);
    }

    public void Ride(int rideId)
    {
        if(currentRide == rideId) return;
        currentRide = rideId;
        if (rideId > 0)
        {
            rideController = GameObjectManager.Instance.LoadRide(rideId, transform);
        }
        else
        {
            Destroy(rideController.gameObject);
            rideController = null;
        }

        if (rideController == null)
        {
            anim.transform.localPosition = Vector3.zero;
            anim.SetLayerWeight(1, 0);
        }
        else
        {
            rideController.SetRider(this);
            anim.SetLayerWeight(1, 1);
        }
    }

    public void SetRidePosition(Vector3 position)
    {
        anim.transform.position = position + (anim.transform.position - rideBone.transform.position);
    }

    public void OnEntityChanged(Entity entity)
    {
        Debug.LogFormat("OnEntityChanged: ID{0} POS:{1} DIR:{2} SPD:{3}", entity.entityId, entity.position, entity.direction, entity.speed);
    }

    private void OnMouseDown()
    {
        Creature target = entity as Creature;
        if (target.IsCurrentPlayer)
            return;

        BattleManager.Instance.CurrentTarget = entity as Creature;
    }

    public void PlayAnim(string name)
    {
        anim.SetTrigger(name);
    }

    public void SetStandby(bool standby)
    {
        anim.SetBool("Standby", standby);
    }

    public void UpdateDirection()
    {
        direction = GameObjectTool.LogicToWorld(entity.direction);
        transform.forward = direction;
        lastRotation = rotation;
    }

    public void PlayEffect(EffectType type, string name, Creature target, float duration)
    {
        Transform transform = target.Controller.GetTransform();
        if (type == EffectType.Positon || type == EffectType.Hit)
            FXManager.Instance.PlayEffect(type, name, transform, target.GetHitOffser(), duration);
        else
            EffectMgr.PlayEffect(type, name, transform, target.GetHitOffser(), duration);
    }

    public Transform GetTransform()
    {
        return transform;
    }

    public void PlayEffect(EffectType type, string name, NVector3 position, float duration)
    {
        if (type == EffectType.Positon || type == EffectType.Hit)
            FXManager.Instance.PlayEffect(type, name, null, GameObjectTool.LogicToWorld(position), duration);
        else
            EffectMgr.PlayEffect(type, name, null, GameObjectTool.LogicToWorld(position));
    }
}
