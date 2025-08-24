using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIWorldElement : MonoBehaviour {

    public Transform owner;

    public float offset;

    public float height;

	void Start () {
		
	}

    void Update()
    {
        if (owner != null)
        {
            this.transform.position = owner.position + Vector3.up * (height + offset);
        }

        if (Camera.main != null)
            transform.forward = Camera.main.transform.forward;
    }
}
