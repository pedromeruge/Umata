using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ColorProgression : MonoBehaviour
{
    public static ColorProgression Instance { get; private set; }

    [Header("Post Processing")]
    [SerializeField] private Volume volume;

    [Header("Progress")]
    [Range(0, 6)]
    [SerializeField] private int colorStage = 0;

    private ColorAdjustments colorAdjustments;

    private void Awake()
    {
  
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;



        if (volume == null)
        {
            Debug.LogError("ColorProgression: Volume reference missing.");
            return;
        }

        if (!volume.profile.TryGet(out colorAdjustments))
        {
            Debug.LogError("ColorProgression: ColorAdjustments not found in Volume profile.");
        }

        UpdateColorImmediate();
    }

   
    public void AdvanceColor()
    {
        colorStage = Mathf.Clamp(colorStage + 1, 0, 6);
        SmoothUpdateColor();
    }

    public void SetStage(int stage)
    {
        colorStage = Mathf.Clamp(stage, 0, 6);
        SmoothUpdateColor();
    }


    private void UpdateColorImmediate()
    {
        float saturation = Mathf.Lerp(-100f, 0f, colorStage / 6f);
        colorAdjustments.saturation.value = saturation;
    }

    private void SmoothUpdateColor()
    {
        StopAllCoroutines();
        StartCoroutine(SmoothTransition());
    }

    private System.Collections.IEnumerator SmoothTransition()
    {
        float start = colorAdjustments.saturation.value;
        float target = Mathf.Lerp(-100f, 0f, colorStage / 6f);

        float t = 0f;
        const float duration = 1.2f;

        while (t < duration)
        {
            t += Time.deltaTime;
            colorAdjustments.saturation.value =
                Mathf.Lerp(start, target, t / duration);
            yield return null;
        }

        colorAdjustments.saturation.value = target;
    }

        private void Start()
    {
    
        SetStageImmediate(0);
    }
    
    private void SetStageImmediate(int stage)
    {
        colorStage = Mathf.Clamp(stage, 0, 6);
    
        if (colorAdjustments == null)
        {
            if (!volume.profile.TryGet(out colorAdjustments))
            {
                Debug.LogError("ColorProgression: ColorAdjustments missing.");
                return;
            }
        }
    
        float saturation = Mathf.Lerp(-100f, 0f, colorStage / 6f);
        colorAdjustments.saturation.value = saturation;
    }
}
