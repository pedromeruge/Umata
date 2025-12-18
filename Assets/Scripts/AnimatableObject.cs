using System.Collections.Generic;
using UnityEngine;

public class AnimatableObject : MonoBehaviour
{
    public string animationKey; // unique name, e.g. "Plant_01"

    public Transform targetTransform;

    public List<TransformAnimation> animations = new List<TransformAnimation>();
}