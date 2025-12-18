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

    [SerializeField]
private float[] saturationStages = new float[]
{
    -100f,  // Stage 0
    -90f,   // Stage 1
    -60f,   // Stage 2
    -30f,   // Stage 3
    -10f,   // Stage 4
     40f,   // Stage 5
    100f    // Stage 6
};

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (volume == null)
        {
            Debug.LogError("ColorProgression: Volume not assigned.");
            return;
        }

        // 🔥 CRITICAL: clone the profile for runtime use
        volume.profile = Instantiate(volume.sharedProfile);

        if (!volume.profile.TryGet(out colorAdjustments))
        {
            Debug.LogError("ColorProgression: ColorAdjustments missing in Volume.");
            return;
        }

        // Force initial black & white
        SetStageImmediate(0);

        Debug.Log("ColorProgression initialized. Saturation = " +
                  colorAdjustments.saturation.value);
    }

    // ===== PUBLIC API =====

    public void AdvanceColor()
    {
        SetStage(colorStage + 1);
    }

    public void SetStage(int stage)
    {
        colorStage = Mathf.Clamp(stage, 0, 6);
        StopAllCoroutines();
        StartCoroutine(SmoothTransition());
    }

    // ===== INTERNAL =====

    private void SetStageImmediate(int stage)
    {
        colorStage = Mathf.Clamp(stage, 0, 6);
        colorAdjustments.saturation.value =
            Mathf.Lerp(-100f, 0f, colorStage / 6f);
    }

    private System.Collections.IEnumerator SmoothTransition()
    {
        float start = colorAdjustments.saturation.value;
        float target = GetTargetSaturation();

        float t = 0f;
        const float duration = 2f;

        while (t < duration)
        {
            t += Time.deltaTime;
            colorAdjustments.saturation.value =
                Mathf.Lerp(start, target, t / duration);
            yield return null;
        }

        colorAdjustments.saturation.value = target;
    }

    private float GetTargetSaturation()
    {
        int index = Mathf.Clamp(colorStage, 0, saturationStages.Length - 1);
        return saturationStages[index];
    }
}
