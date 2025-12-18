using UnityEngine;

public class WaterableScript : MonoBehaviour
{
    [Header("Growth")]
    [SerializeField] string plantAnimationKey;
    [SerializeField] int maxGrowthStage = 6;
    [SerializeField] float growthCooldown = 2f;

    [Header("End Scene Transition")]
    [SerializeField] string sceneAnimationKey;

    private int growthIndex = 1;
    private float lastGrowTime = -Mathf.Infinity;


    public void Grow()
    {
        Debug.Log("Plant watered");
        // Cooldown check
        if (Time.time < lastGrowTime + growthCooldown)
            return;

        lastGrowTime = Time.time;

        growthIndex++;
        Debug.Log("WaterableScript: Growing plant " + gameObject.name + " to stage " + growthIndex);
        AnimationManager.Instance.Play(plantAnimationKey, growthIndex);

        if (growthIndex >= maxGrowthStage)
        {
            Debug.Log("End screen");
            // AnimationManager.Instance.Play(sceneAnimationKey);
        }

    }
}

