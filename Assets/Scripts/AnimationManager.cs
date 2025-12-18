using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    public static AnimationManager Instance { get; private set; }

    private Dictionary<string, AnimatableObject> registry =
        new Dictionary<string, AnimatableObject>();

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        RegisterAll();
    }

    void RegisterAll()
    {
        AnimatableObject[] objects = FindObjectsByType<AnimatableObject>(FindObjectsSortMode.None);

        foreach (var obj in objects)
        {
            if (!registry.ContainsKey(obj.animationKey))
                registry.Add(obj.animationKey, obj);
        }
    }

    public void Play(string key, int animationIndex=0)
    {
        if (!registry.TryGetValue(key, out var animatable)) {
            Debug.LogWarning("AnimationManager: No animatable object found for key " + key);
            return;
        }
        if (animationIndex < 0 || animationIndex >= animatable.animations.Count) {
            Debug.Log("AnimationManager: Invalid animation index " + animationIndex + " for key " + key);
            return;
        }

        Debug.Log("AnimationManager: Playing animation " + key + " index " + animationIndex);
        StartCoroutine(Animate(animatable, animatable.animations[animationIndex]));
    }

    IEnumerator Animate(AnimatableObject animatable, TransformAnimation anim)
    {
        Transform t = animatable.targetTransform;
        Transform pose = anim.targetPose;

        Vector3 startPos = t.localPosition;
        Quaternion startRot = t.localRotation;
        Vector3 startScale = t.localScale;

        Vector3 endPos = pose.localPosition;
        Quaternion endRot = pose.localRotation;
        Vector3 endScale = pose.localScale;

        float time = 0f;

        while (time < anim.duration)
        {
            float lerp = time / anim.duration;

            t.localPosition = Vector3.Lerp(startPos, endPos, lerp);
            t.localRotation = Quaternion.Slerp(startRot, endRot, lerp);
            t.localScale = Vector3.Lerp(startScale, endScale, lerp);

            time += Time.deltaTime;
            yield return null;
        }

        t.localPosition = endPos;
        t.localRotation = endRot;
        t.localScale = endScale;
    }
}