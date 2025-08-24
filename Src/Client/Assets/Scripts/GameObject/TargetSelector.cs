using System;
using UnityEngine;

public class TargetSelector : MonoSingleton<TargetSelector>
{
    Projector projector;

    private bool actived = false;

    private Vector3 center;
    private float range;
    private float size;
    Vector3 offset = new Vector3(0f, 2f, 0f);

    protected Action<Vector3> selectPoint;

    protected override void OnStart()
    {
        projector = GetComponentInChildren<Projector>();
        projector.gameObject.SetActive(actived);
    }

    public void Active(bool active)
    {
        actived = active;
        if (projector == null) return;

        projector.gameObject.SetActive(active);
        projector.orthographicSize = size * 0.5f;
    }

    void Update()
    {
        if (!actived) return;
        if (projector == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hitInfo;
        if (Physics.Raycast(ray, out hitInfo, 100f, LayerMask.GetMask("Terrain")))
        {
            Vector3 hitPoint = hitInfo.point;
            Vector3 dist = hitPoint - center;

            if (dist.magnitude > range)
            {
                hitPoint = center + dist.normalized * range;
            }

            projector.gameObject.transform.position = hitPoint + offset;
            if (Input.GetMouseButtonDown(0))
            {
                selectPoint(hitPoint);
                Active(false);
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            Active(false);
        }
    }

    public static void ShowSelector(Vector3Int center, int range, int size, Action<Vector3> onPositionSelected)
    {
        if (Instance == null) return;
        Instance.center = GameObjectTool.LogicToWorld(center);
        Instance.range = GameObjectTool.LogicToWorld(range);
        Instance.size = GameObjectTool.LogicToWorld(size);
        Instance.selectPoint = onPositionSelected;
        Instance.Active(true);
    }
}
