using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{

    public Transform player;
    public Camera cam;

    public float distance;
    public float height;
    public float rightOffset;
    public float lookAhead;

    public float aimRightOffset;

    public float sphereRadius;
    public float collisionOffset;

    public LayerMask collisionMask;


    public float returnSpeed;

    private void Update()
    {
        Vector3 pivotPosition = player.position + Vector3.up * height;

        Vector3 forward = player.forward;
        Vector3 right = player.right;


        Vector3 desiredPosition = pivotPosition + right * rightOffset - forward * distance;

        Vector3 lookTarget = pivotPosition + forward * lookAhead + right * aimRightOffset;

        Vector3 direction = desiredPosition - pivotPosition;
        float desiredDistance = direction.magnitude;
        direction.Normalize();

        if (Physics.SphereCast(pivotPosition, sphereRadius, direction, out RaycastHit hit, desiredDistance, collisionMask, QueryTriggerInteraction.Ignore))
        {
            cam.transform.position = pivotPosition + direction * Mathf.Max(0f, hit.distance - collisionOffset);
        }
        else
        {
            cam.transform.position = Vector3.Lerp( cam.transform.position, desiredPosition, returnSpeed * Time.deltaTime);
        }

        cam.transform.rotation = Quaternion.LookRotation(lookTarget - cam.transform.position, Vector3.up);
    }
}