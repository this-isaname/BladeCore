using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField, Min(0f)] float cameraHeight = 3f;
    [SerializeField, Min(0.1f)] float distance = 6f;
    [SerializeField, Min(0f)] float lookAtHeight = 0.5f;
    [SerializeField, Min(0.1f)] float mouseSensitivity = 3f;
    float yaw;

    private void OnEnable()
    {
        CheckReference();
    }

    private void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        yaw += mouseX * mouseSensitivity;
    }

    private void LateUpdate()
    {
        if (!CheckReference())
        {
            return;
        }
        LookAtPlayer();
    }

    private void LookAtPlayer()
    {
        Vector3 cameraPosition, lookAtPosition, offset;
        offset = new Vector3(0, cameraHeight, -distance);
        Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);
        offset = rotation * offset;

        cameraPosition = target.position + offset;
        lookAtPosition = target.position + Vector3.up * lookAtHeight;
        transform.position = cameraPosition;
        transform.LookAt(lookAtPosition);
    }

    private bool CheckReference()
    {
        if (target == null)
        {
            enabled = false;
            Debug.LogError($"相机缺少target");
            return false;
        }
        return true;
    }
}
