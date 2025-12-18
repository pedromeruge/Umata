using System.Collections;
using UnityEngine;

public class WateringLogic : MonoBehaviour
{
    [Header("Pour Settings")]
    [SerializeField] private float pourAngle = 20f;
    [SerializeField] private Transform spoutTransform;

    [Header("Water Ray")]
    [SerializeField] private float maxDistance = 5f;
    [SerializeField] private LayerMask waterableLayer;

    [Header("Timing")]
    [SerializeField] private float requiredWaterTime = 2f;

    [Header("Water Visuals")]
    [SerializeField] private ParticleSystem waterParticles;
    [SerializeField] private GameObject waterPlane;

    private WaterableScript currentTarget;
    private float waterTimer;
    private bool doneWatering; // to prevent multiple growths per watering can
    [SerializeField] private AudioSource pouringAudioSource;
    [SerializeField] private AudioClip pouringSfx;
    private bool pouringSfxPlaying;

    void Update()
    {
        if (!IsPouring())
        {
            ResetWatering();
            stopWaterParticle();
            StopPouringSfx();
            return;
        }

        CheckWateringTargets();
        playWaterParticle();
    }


    bool IsPouring()
    {
        if (doneWatering)
            return false;
            
        // Read local X rotation (0–360)
        float xRotation = transform.localEulerAngles.x;

        // Normalize to [-180, 180]
        if (xRotation > 180f)
            xRotation -= 360f;

        if (!pouringSfxPlaying)
        {
            pouringAudioSource.clip = pouringSfx;
            pouringAudioSource.loop = true;
            pouringAudioSource.Play();
            pouringSfxPlaying = true;
        }
 
        // Pour when tilted downward past -20
        // TODO: doesnt cover when rotated backwards
        return xRotation < -pourAngle;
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
                // Debug.Log("WateringLogic: New target detected: " + hitTarget.gameObject.name);
                ResetWatering();
                currentTarget = hitTarget;
            }

            if (currentTarget != null)
            {
                // Debug.Log("WateringLogic: Watering " + currentTarget.gameObject.name);
                waterTimer += Time.deltaTime;

                if (waterTimer >= requiredWaterTime)
                {
                    Debug.Log("WateringLogic: water object " + currentTarget.gameObject.name);
                    currentTarget.Grow();
                    StartCoroutine(DisableWateringCanAfterDelay(1f));
                }
            }
        }
        else {
            // Debug.Log("WateringLogic: No waterable target in sight.");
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

    private IEnumerator DisableWateringCanAfterDelay(float delay)
    {
        // Prevent multiple coroutines from starting
        if (doneWatering)
            yield break;

        doneWatering = true; // mark as used immediately to stop further pouring

        // Optionally stop particles first
        stopWaterParticle();

        // Wait for the specified delay
        yield return new WaitForSeconds(delay);

        // Disable the visual plane or the entire can
        waterPlane.SetActive(false);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(
        spoutTransform.position,
        Vector3.down * maxDistance);
    }

    private void StopPouringSfx()
    {
        if (!pouringSfxPlaying)
            return;

        pouringAudioSource.Stop();
        pouringAudioSource.loop = false;
        pouringSfxPlaying = false;
    }
}
