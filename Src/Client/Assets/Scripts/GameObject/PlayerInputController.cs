using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Entities;
using SkillBridge.Message;
using Services;
using Managers;
using UnityEngine.AI;
using Models;

public class PlayerInputController : MonoBehaviour {

    public Rigidbody rb;
    SkillBridge.Message.CharacterState state;

    public Creature character;

    public float rotateSpeed = 2.0f;

    public float turnAngle = 10;

    public int speed;

    public EntityController entityController;

    public bool onAir = false;

    public NavMeshAgent agent;
    public bool autoNav;

    void Start()
    {
        state = CharacterState.Idle;
        /*
        if (character == null)
        {
            DataManager.Instance.Load();
            NCharacterInfo cinfo = new NCharacterInfo();
            cinfo.Id = 1;
            cinfo.Name = "Test";
            cinfo.ConfigId = 1;
            cinfo.Entity = new NEntity();
            cinfo.Entity.Position = new NVector3();
            cinfo.Entity.Direction = new NVector3();
            cinfo.Entity.Direction.X = 0;
            cinfo.Entity.Direction.Y = 100;
            cinfo.Entity.Direction.Z = 0;
            cinfo.attrDynamic = new NAttributeDynamic();
            character = new Creature(cinfo);

            if (entityController != null) entityController.entity = character;
        }
        */

        if (agent == null)
        {
            agent = gameObject.AddComponent<NavMeshAgent>();
            agent.stoppingDistance = 1.5f;
            agent.autoRepath = true;
        }
    }

    public void StartNav(int mapId,Vector3 target)
    {
        if (target != Vector3.zero)
        {
            User.Instance.navTarget = target;
            StartCoroutine(BeginNav(mapId, target));
        }
        
    }

    IEnumerator BeginNav(int mapId,Vector3 target)
    {
        if (agent == null)
        {
            agent = gameObject.AddComponent<NavMeshAgent>();
            agent.stoppingDistance = 1.5f;
            agent.autoRepath = true;
        }

        if (mapId != User.Instance.CurrentMapData.ID)
        {
            target = TeleporterManager.Instance.GetTeleporterPosition(User.Instance.CurrentMapData.ID, mapId);
            User.Instance.toAutoNav = true;
        }
        else
        {
            User.Instance.toAutoNav = false;
        }
        agent.SetDestination(target);
        autoNav = true;

        if (state != CharacterState.Move)
        {
            state = CharacterState.Move;
            character.MoveForward();
            SendEntityEvent(EntityEvent.MoveFwd);
            agent.speed = character.speed / 100f;
        }
        yield return null;
    }

    public void StopNav()
    {
        autoNav = false;
        agent.ResetPath();
        if (state != CharacterState.Idle)
        {
            state = CharacterState.Idle;
            rb.linearVelocity = Vector3.zero;
            character.Stop();
            SendEntityEvent(EntityEvent.Idle);
        }
        NavPathRenderer.Instance.SetPath(null, Vector3.zero);
    }

    public void NavMove()
    {
        if (agent.pathPending) return;
        if (agent.pathStatus == NavMeshPathStatus.PathInvalid)
        {
            StopNav();
            return;
        }
        if (agent.pathStatus != NavMeshPathStatus.PathComplete) return;

        if (Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f || Mathf.Abs(Input.GetAxis("Horizontal")) > 0.1f)
        {
            StopNav();
            return;
        }

        NavPathRenderer.Instance.SetPath(agent.path, agent.destination);
        if (agent.isStopped || agent.remainingDistance < 1.5f)
        {
            StopNav();
            return;
        }
    }

    void FixedUpdate()
    {
        if (character == null)
            return;

        if (autoNav)
        {
            NavMove();
            return;
        }

        if (InputManager.Instance != null && InputManager.Instance.IsInputMode) return;

        float v = Input.GetAxis("Vertical");
        if (v > 0.01)
        {
            if (state != CharacterState.Move)
            {
                state = CharacterState.Move;
                character.MoveForward();
                SendEntityEvent(EntityEvent.MoveFwd, 0);
            }
            rb.linearVelocity = rb.linearVelocity.y * Vector3.up + GameObjectTool.LogicToWorld(character.direction) * (character.speed + 9.81f) / 100f;
        }
        else if (v < -0.01)
        {
            if (state != CharacterState.Move)
            {
                state = CharacterState.Move;
                character.MoveBack();
                SendEntityEvent(EntityEvent.MoveBack, 0);
            }
            rb.linearVelocity = rb.linearVelocity.y * Vector3.up + GameObjectTool.LogicToWorld(character.direction) * (character.speed + 9.81f) / 100f;
        }
        else
        {
            if (state != CharacterState.Idle)
            {
                state = CharacterState.Idle;
                rb.linearVelocity = Vector3.zero;
                character.Stop();
                SendEntityEvent(EntityEvent.Idle, 0);
            }
        }

        if (Input.GetButtonDown("Jump"))
        {
            SendEntityEvent(EntityEvent.Jump, 0);
        }

        float h = Input.GetAxis("Horizontal");
        if (h < -0.1f || h > 0.1f)
        {
            transform.Rotate(0, h * rotateSpeed, 0);
            Vector3 dir = GameObjectTool.LogicToWorld(character.direction);
            Quaternion rot = new Quaternion();
            rot.SetFromToRotation(dir, transform.forward);

            if (rot.eulerAngles.y > turnAngle && rot.eulerAngles.y < (360 - turnAngle))
            {
                character.SetDirection(GameObjectTool.WorldToLogic(transform.forward));
                rb.transform.forward = transform.forward;
                SendEntityEvent(EntityEvent.None, 0);
            }
        }
    }
    Vector3 lastPos;
    float lastSync = 0;
    private void LateUpdate()
    {
        Vector3 offset = rb.transform.position - lastPos;
        speed = (int)(offset.magnitude * 100f / Time.deltaTime);
        lastPos = rb.transform.position;

        if ((GameObjectTool.WorldToLogic(rb.transform.position) - character.position).magnitude > 50)
        {
            character.SetPosition(GameObjectTool.WorldToLogic(rb.transform.position));
            SendEntityEvent(EntityEvent.None, 0);
        }
        transform.position = rb.transform.position;

        Vector3 dir = GameObjectTool.LogicToWorld(character.direction);
        Quaternion rot = new Quaternion();
        rot.SetFromToRotation(dir, transform.forward);

        if (rot.eulerAngles.y > turnAngle && rot.eulerAngles.y < (360 - turnAngle))
        {
            character.SetDirection(GameObjectTool.WorldToLogic(transform.forward));
            SendEntityEvent(EntityEvent.None);
        }
    }

    public void SendEntityEvent(EntityEvent entityEvent, int param = 0)
    {
        if (entityController != null)
            entityController.OnEntityEvent(entityEvent,param);
        MapService.Instance.SendEntityEvent(entityEvent, character.EntityData, param);
    }
}
