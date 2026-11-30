using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{

    public Transform player;
    public Camera cam;

    public float distance = 4f;
    public float height = 1.5f;
    public float rightOffset = 0.7f;
    public float lookAhead = 5f;
    public float aimRightOffset = 0.5f;

    public float sphereRadius = 0.2f;
    public float collisionOffset = 0.1f;
    public LayerMask collisionMask;

    public float returnSpeed = 5f;

    private void LateUpdate()
    {

        Vector3 pivotPosition = player.position + Vector3.up * height;

        Vector3 forward = player.forward;
        Vector3 right = player.right;


        Vector3 desiredPosition = pivotPosition + right * rightOffset - forward * distance;


        Vector3 lookTarget = pivotPosition + forward * lookAhead + right * aimRightOffset;


        Vector3 direction = desiredPosition - pivotPosition;
        float desiredDistance = direction.magnitude;
        direction.Normalize();

        // Detectar obstáculos
        if (Physics.SphereCast(pivotPosition, sphereRadius, direction, out RaycastHit hit, desiredDistance, collisionMask, QueryTriggerInteraction.Ignore))
        {
            cam.transform.position = pivotPosition + direction * Mathf.Max(0f, hit.distance - collisionOffset);
        }
        else
        {
            cam.transform.position = Vector3.Lerp( cam.transform.position, desiredPosition, returnSpeed * Time.deltaTime);
        }

        cam.transform.rotation = Quaternion.LookRotation( lookTarget - cam.transform.position, Vector3.up);
    }
}