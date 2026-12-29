using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField, Min(0f)] float cameraHeight = 3f;
    [SerializeField, Min(0.1f)] float distance = 6f;
    [SerializeField, Min(0f)] float lookAtHeight = 0.5f;
    [SerializeField, Min(0.1f)] float mouseSensitivity = 3f;
    [SerializeField] float minPitch = -5f;
    [SerializeField] float maxPitch = 60f;
    [SerializeField, Min(0f)] float collisionOffset = 0.2f;
    [SerializeField, Min(0.01f)] float sphereRadius = 0.3f;
    [SerializeField] LayerMask obstacleMask;

    float yaw, pitch;
    float radius;

    private void Awake()
    {
        pitch = Mathf.Atan2(cameraHeight - lookAtHeight, distance) * Mathf.Rad2Deg;
        radius = (new Vector3(0, cameraHeight - lookAtHeight, -distance)).magnitude;
    }

    private void OnEnable()
    {
        CheckReference();
    }

    private void Update()
    {
        if(Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        yaw += mouseX * mouseSensitivity;
        pitch -= mouseY * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    private void LateUpdate()
    {
        if (!CheckReference())
        {
            return;
        }
        LookAtPlayer();
    }

    private void OnValidate()
    {
        minPitch = Mathf.Clamp(minPitch, -80f, -1f);
        maxPitch = Mathf.Clamp(maxPitch, 1f, 80f);
    }

    private void LookAtPlayer()
    {
        float actualRadius;
        Vector3 cameraPosition, lookAtPosition, direction;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        lookAtPosition = target.position + Vector3.up * lookAtHeight;
        direction = rotation * Vector3.back;
        actualRadius = CalculateActualRadius(lookAtPosition, direction);
        cameraPosition = lookAtPosition + direction * actualRadius;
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

    private bool CameraSphereCast(Vector3 origin, Vector3 direction, out RaycastHit cameraHitInfo)
    {
        if (Physics.SphereCast(
            origin,
            sphereRadius,
            direction,
            out cameraHitInfo,
            radius,
            obstacleMask,
            QueryTriggerInteraction.Ignore
            ))
        {
            Debug.DrawRay(origin, direction * cameraHitInfo.distance, Color.red);
            return true;
        }
        Debug.DrawRay(origin, direction * radius, Color.green);
        return false;
    }

    private bool CameraRayCast(Vector3 origin, Vector3 direction, out RaycastHit cameraRayHitInfo)
    {
        if (Physics.Raycast(
            origin,
            direction,
            out cameraRayHitInfo,
            radius,
            obstacleMask,
            QueryTriggerInteraction.Ignore
            ))
        {
            Debug.DrawRay(origin, direction * cameraRayHitInfo.distance, Color.red);
            return true;
        }
        Debug.DrawRay(origin, direction * radius, Color.green);
        return false;
    }

    private float CalculateSafeRadius(float hitDistance)
    {
        float safeCollisionOffset = Mathf.Min(collisionOffset, hitDistance / 2);
        return hitDistance - safeCollisionOffset;
    }

    private float CalculateActualRadius(Vector3 lookAtPosition, Vector3 direction)
    {
        float sphereSafeRadius, raySafeRadius;
        //球形检测
        if (CameraSphereCast(
            lookAtPosition,
            direction,
            out RaycastHit cameraSphereHitInfo))
        {
            sphereSafeRadius = CalculateSafeRadius(cameraSphereHitInfo.distance);
            //球形检测命中
        }
        else
        {
            sphereSafeRadius = radius;
        }
        if (Physics.CheckSphere(
            lookAtPosition,
            sphereRadius,
            obstacleMask,
            QueryTriggerInteraction.Ignore
            ))
        {
            //射线检测
            if (CameraRayCast(lookAtPosition,
                direction,
                out RaycastHit cameraRayHitInfo
                ))
            {
                raySafeRadius = CalculateSafeRadius(cameraRayHitInfo.distance);
            }
            else
            {
                raySafeRadius = radius;
            }
            return Mathf.Min(sphereSafeRadius, raySafeRadius);
        }
        return sphereSafeRadius;
    }

}
