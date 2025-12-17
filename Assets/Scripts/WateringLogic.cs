using UnityEngine;

public class WateringLogic : MonoBehaviour
{
    [Header("Pour Settings")]
    [SerializeField] private float pourAngle = 45f;
    [SerializeField] private Transform spoutTransform;

    [Header("Water Ray")]
    [SerializeField] private float maxDistance = 5f;
    [SerializeField] private LayerMask waterableLayer;

    [Header("Timing")]
    [SerializeField] private float requiredWaterTime = 2f;

    [Header("Water Visuals")]
    [SerializeField] private ParticleSystem waterParticles;

    private WaterableScript currentTarget;
    private float waterTimer;

    void Update()
    {
        if (!IsPouring())
        {
            ResetWatering();
            stopWaterParticle();
            return;
        }

        CheckWateringTargets();
        playWaterParticle();
    }


    bool IsPouring()
    {
        // Read local X rotation (0–360)
        float xRotation = transform.localEulerAngles.x;

        Debug.Log("WateringLogic: X Rotation = " + xRotation);
        // Normalize to [-180, 180]
        if (xRotation > 180f)
            xRotation -= 360f;

        Debug.Log("WateringLogic: Normalized X Rotation = " + xRotation);
        // Now xRotation:
        // 0 = forward
        // 90 = upward
        // negative = downward past forward

        // Pour when tilted downward past -20
        // TODO: doesnt cover when rotated backwards
        return xRotation < -20f;
    }

    void playWaterParticle() {
        if (!waterParticles.isPlaying) {
            waterParticles.Play();
        }
    }

    void stopWaterParticle() {
        if (waterParticles.isPlaying) {
            waterParticles.Stop();
        }
    }

    void CheckWateringTargets() {
        RaycastHit hit = isSeeingWaterableObject();
        if (hit.collider != null)
        {
            WaterableScript hitTarget = hit.collider.GetComponent<WaterableScript>();

            if (hitTarget != currentTarget)
            {
                Debug.Log("WateringLogic: New target detected: " + hitTarget.gameObject.name);
                ResetWatering();
                currentTarget = hitTarget;
            }

            if (currentTarget != null)
            {
                Debug.Log("WateringLogic: Watering " + currentTarget.gameObject.name);
                waterTimer += Time.deltaTime;

                if (waterTimer >= requiredWaterTime)
                {
                    currentTarget.Water();
                }
            }
        }
        else {
            Debug.Log("WateringLogic: No waterable target in sight.");
            ResetWatering();
        }
    }

    RaycastHit isSeeingWaterableObject()
    {
        Physics.Raycast(
            spoutTransform.position,
            Vector3.down, // instead use spoutTransform.forward if we wanted to pour forwards from spout
            out RaycastHit hit,
            maxDistance,
        waterableLayer);

        return hit;
    }

    void ResetWatering()
    {
        waterTimer = 0f;
        currentTarget = null;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(
        spoutTransform.position,
        Vector3.down * maxDistance);
    }
}
