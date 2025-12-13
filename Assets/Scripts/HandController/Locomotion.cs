using UnityEngine;

public class OVRJoystickLocomotion : MonoBehaviour
{
    [Header("References")]
    public Transform playerRig;     // OVRCameraRig
    public Transform head;          // CenterEyeAnchor

    [Header("Movement Settings")]
    public float moveSpeed = 2.0f;

    void Update()
    {
        Vector2 input = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);

        if (input.sqrMagnitude < 0.01f)
            return;

        // Get forward direction from headset (ignore vertical tilt)
        Vector3 forward = head.forward;
        forward.y = 0;
        forward.Normalize();

        Vector3 right = head.right;
        right.y = 0;
        right.Normalize();

        // Movement direction
        Vector3 moveDirection = forward * input.y + right * input.x;

        // Move the player rig
        playerRig.position += moveDirection * moveSpeed * Time.deltaTime;
    }
}