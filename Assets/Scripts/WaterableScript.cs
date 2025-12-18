using UnityEngine;

public class WaterableScript : MonoBehaviour
{
    [Header("Growth")]
    [SerializeField] string plantAnimationKey;
    [SerializeField] int maxGrowthStages = 6;
    [SerializeField] float growthCooldown = 2f;

    [Header("End Scene Transition")]
    [SerializeField] string sceneAnimationKey;

    private int growthIndex = 0;
    private float lastGrowTime = -Mathf.Infinity;

    public AudioSource audioSource;
    public AudioClip growSound;


    public void Grow()
    {
        Debug.Log("Plant watered");
        // Cooldown check
        if (Time.time < lastGrowTime + growthCooldown)
            return;

        lastGrowTime = Time.time;
        AnimationManager.Instance.Play(plantAnimationKey, growthIndex);

        if (audioSource != null && growSound != null)
        {
            audioSource.PlayOneShot(growSound);
        }
        
        if (growthIndex + 1 >= maxGrowthStages)
        {
            Debug.Log("End animation");
            AnimationManager.Instance.Play(sceneAnimationKey);
        }

        growthIndex++;
        Debug.Log("WaterableScript: Growing plant " + gameObject.name + " to stage " + (growthIndex + 1));

    }
}

