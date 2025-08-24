using Battle;
using Entities;
using System;
using System.Collections.Generic;
using UnityEngine;

public class UIBuffIcons : MonoBehaviour
{
    private Creature Owner;
    public GameObject prefabBuff;

    private Dictionary<int,GameObject> buffs = new Dictionary<int,GameObject>();

    void Start()
    {
        
    }

    private void OnDestroy()
    {
        Clear();
    }

    public void SetOwner(Creature owner)
    {
        if (Owner != null && Owner != owner)
        {
            Clear();
        }

        Owner = owner;
        Owner.OnBuffAdd += OnBuffAdd;
        Owner.OnBuffRemove += OnBuffRemove;

        InitBuffs();
    }

    private void InitBuffs()
    {
        foreach (var buff in Owner.BuffMgr.Buffs)
        {
            OnBuffAdd(buff.Value);
        }
    }

    private void Clear()
    {
        if (Owner != null)
        {
            Owner.OnBuffAdd -= OnBuffAdd;
            Owner.OnBuffRemove -= OnBuffRemove;
        }
        foreach (var buff in buffs)
        {
            Destroy(buff.Value);
        }
        buffs.Clear();
    }

    private void OnBuffAdd(Buff buff)
    {
        GameObject go = Instantiate(prefabBuff, transform);
        go.SetActive(true);
        go.name = buff.Define.ID.ToString();
        UIBuffItem item = go.GetComponent<UIBuffItem>();
        item.SetItem(buff);
        buffs[buff.Id] = go;
    }

    private void OnBuffRemove(Buff buff)
    {
        GameObject go;
        if (buffs.TryGetValue(buff.Id, out go))
        {
            buffs.Remove(buff.Id);
            Destroy(go);
        }
    }
}
