using Models;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainPlayerCamera : MonoSingleton<MainPlayerCamera>
{
    public GameObject player;

    [Header("跟随")]
    public Vector3 offset = Vector3.zero;
    public float smoothTime = 0.1f;
    public float maxSpeed = Mathf.Infinity;

    [Header("旋转")]
    public float rotateSpeed = 5f;
    public float minDistance = 0.6f;
    public float maxDistance = 2f;
    public float minRotateAngles = -60f;
    public float maxRotateAngles = 80f;
    public float zoomSpeed = 1f;

    private Vector3 currentVelocity;
    private float distance = 10f;
    private Vector2 rotation;

    private void Start() 
    {
        rotation.x = transform.eulerAngles.x;
        rotation.y = transform.eulerAngles.z;
        if (player != null)
        distance = Vector3.Distance(player.transform.position, transform.position);
    }

    private void LateUpdate()
    {
        if (player == null && User.Instance.CurrentCharacterObject != null) 
            player = User.Instance.CurrentCharacterObject.gameObject;
        if (player == null)
            return;

        UpdateCameraTransform();
    }

    private void UpdateCameraTransform() 
    {
        if (Input.GetMouseButton(1)) 
        {
            rotation.x += Input.GetAxis("Mouse X") * rotateSpeed;
            rotation.y -= Input.GetAxis("Mouse Y") * rotateSpeed;
            rotation.y = Mathf.Clamp(rotation.y, minRotateAngles, maxRotateAngles);
        }
        distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);

        Quaternion targetRotation = Quaternion.Euler(rotation.y, rotation.x, 0);
        Vector3 targetPosition = player.transform.position - targetRotation * Vector3.forward * distance;

        transform.rotation = targetRotation;
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime, maxSpeed);
    }
}
