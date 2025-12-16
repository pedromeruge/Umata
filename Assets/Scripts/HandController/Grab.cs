using UnityEngine;
using System.Collections.Generic;

public class OVRGrabObject : MonoBehaviour
{
    [Header("Input")]
    public OVRInput.Button grabButton = OVRInput.Button.PrimaryHandTrigger;
    public OVRInput.Controller controller = OVRInput.Controller.Active;

    [Header("Grab Settings")]
    public Collider grabHitbox;
    public LayerMask grabLayer;

    [Header("Throw Settings")]
    public float throwVelocityMultiplier = 1.2f;
    public int velocitySampleFrames = 8;

    private Rigidbody grabbedRigidbody;
    private Transform grabbedTransform;

    private List<Collider> candidates = new List<Collider>();

    private Queue<Vector3> velocitySamples = new Queue<Vector3>();
    private Vector3 lastHandPosition;
    private bool isHolding = false;

    void Update()
    {
        bool grabPressed = OVRInput.Get(grabButton, controller);

        if (grabPressed && !isHolding)
        {
            TryGrab();
        }
        else if (!grabPressed && isHolding)
        {
            Release();
        }
    }

    void LateUpdate()
    {
        if (!isHolding)
            return;

        Vector3 frameVelocity =
            (transform.position - lastHandPosition) / Time.deltaTime;

        velocitySamples.Enqueue(frameVelocity);

        if (velocitySamples.Count > velocitySampleFrames)
            velocitySamples.Dequeue();

        lastHandPosition = transform.position;
    }

    void TryGrab()
    {
        if (candidates.Count == 0)
            return;

        float closestDistance = float.MaxValue;
        Collider closest = null;

        foreach (Collider col in candidates)
        {
            if (col == null)
                continue;

            float dist = Vector3.Distance(transform.position, col.transform.position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                closest = col;
            }
        }

        if (closest == null)
            return;

        grabbedTransform = closest.transform;
        grabbedRigidbody = closest.attachedRigidbody;

        grabbedRigidbody.isKinematic = true;
        grabbedRigidbody.interpolation = RigidbodyInterpolation.None;

        grabbedTransform.SetParent(transform, true);

        velocitySamples.Clear();
        lastHandPosition = transform.position;
        isHolding = true;
    }

    void Release()
    {
        grabbedTransform.SetParent(null, true);

        Vector3 avgVelocity = Vector3.zero;
        foreach (Vector3 v in velocitySamples)
            avgVelocity += v;

        if (velocitySamples.Count > 0)
            avgVelocity /= velocitySamples.Count;

        grabbedRigidbody.isKinematic = false;
        grabbedRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        grabbedRigidbody.linearVelocity = avgVelocity * throwVelocityMultiplier;

        grabbedTransform = null;
        grabbedRigidbody = null;
        isHolding = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (((1 << other.gameObject.layer) & grabLayer) == 0)
            return;
        if (!other.CompareTag("GRAB ME") && !other.CompareTag("G_Apple") && !other.CompareTag("G_Water") && !other.CompareTag("G_Fan")
            && !other.CompareTag("G_Coffee") && !other.CompareTag("G_Tissue") && !other.CompareTag("G_Keyboard"))
            return;

        if (!candidates.Contains(other))
            candidates.Add(other);
    }

    void OnTriggerExit(Collider other)
    {
        candidates.Remove(other);
    }
}
