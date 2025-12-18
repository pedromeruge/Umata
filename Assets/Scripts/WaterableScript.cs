using UnityEngine;

public class WaterableScript : MonoBehaviour
{
    [Header("Growth")]
    [SerializeField] string plantAnimationKey;
    [SerializeField] int maxGrowthStages = 6;
    [SerializeField] float growthCooldown = 2f;

    [Header("End Scene Transition")]
    [SerializeField] string sceneAnimationKey;
    [SerializeField] GameObject ladderObject;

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

        if (growthIndex >= maxGrowthStages)
            return;

        lastGrowTime = Time.time;
        AnimationManager.Instance.Play(plantAnimationKey, growthIndex);

        if (audioSource != null && growSound != null)
        {
            audioSource.PlayOneShot(growSound);
        }
        
        growthIndex++;

        Debug.Log($"Plant grew to stage {growthIndex}");

        if (growthIndex >= maxGrowthStages)
        {
            Debug.Log("End animation");
            AnimationManager.Instance.Play(sceneAnimationKey);
            if (ladderObject != null)
            {
                ladderObject.SetActive(true);
            }
        }

    }
}

