using UnityEngine;

public class WaterableScript : MonoBehaviour
{
    [Header("Growth")]
    public float growthRate = 0.2f;
    public float maxScale = 2f;

    public void Water()
    {
        Debug.Log("Grow bitch");
        Vector3 newScale = transform.localScale + Vector3.one * growthRate;

        transform.localScale = Vector3.Min(
            newScale,
            Vector3.one * maxScale
        );
    }
}

