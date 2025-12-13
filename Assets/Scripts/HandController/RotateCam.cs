using UnityEngine;

public class OVRJoystickTurn : MonoBehaviour
{
    [Header("References")]
    public Transform playerRig;   // OVRCameraRig

    [Header("Turn Settings")]
    public float turnSpeed = 90f; // Degrees per second

    void Update()
    {
        // Read right thumbstick X axis
        float turnInput = OVRInput.Get(OVRInput.Axis2D.SecondaryThumbstick).x;

        if (Mathf.Abs(turnInput) < 0.1f)
            return;

        // Rotate player horizontally (Y axis only)
        playerRig.Rotate(Vector3.up, turnInput * turnSpeed * Time.deltaTime);
    }
}

