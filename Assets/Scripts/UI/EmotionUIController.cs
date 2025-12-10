using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EmotionUIController : MonoBehaviour
{
    private Transform playerCam;
    private Canvas faceCanvas;
    private RawImage currentEmotion;

    public enum emotionType {
        sad, 
        neutral,
        angry,
        happy
    }

    [Header("Emotion Textures")]
    [SerializeField] private Texture2D sadEmotion;
    [SerializeField] private Texture2D neutralEmotion;
    [SerializeField] private Texture2D angryEmotion;
    [SerializeField] private Texture2D happyEmotion;
    
    [Header("UI Settings")]
    [SerializeField] private float showDistance = 5.0f; // from how close the player needs to be to see the UI

    void Start()
    {
        playerCam = Camera.main.transform;
        faceCanvas = GetComponent<Canvas>();
        currentEmotion = GetComponent<RawImage>();

        if (playerCam == null)
        {
            Debug.LogError("EmotionUIController: No main camera found in the scene.");
        }
        
        if (faceCanvas == null)
        {
            Debug.LogError("EmotionUIController: No Canvas component found on this GameObject.");
        }
        if (currentEmotion == null)
        {
            Debug.LogError("EmotionUIController: No RawImage component found on this GameObject.");
        }
        if (happyEmotion == null || sadEmotion == null || neutralEmotion == null || angryEmotion == null)
        {
            Debug.LogError("EmotionUIController: One or more emotion textures are not assigned.");
        }

        currentEmotion.texture = sadEmotion;
        
    }

    void Update()
    {
        float dist = Vector3.Distance(playerCam.position, transform.position);
        faceCanvas.enabled = dist <= showDistance;
    }
    // rotate the canvas to always face the player camera
    void LateUpdate()
    {
        if (playerCam != null)
        {
            // Direction from this object to the camera
            Vector3 dir = playerCam.position - transform.position;

            // Keep only horizontal rotation (remove vertical tilt)
            dir.y = 0f;

            // If the camera is not exactly above/below
            if (dir.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(dir);
        }
    }
    
    public void ChangeEmotionToType(emotionType type)
    {
        if (currentEmotion == null)
            return;

        switch (type)
        {
            case emotionType.sad:
                if (sadEmotion != null)
                    currentEmotion.texture = sadEmotion;
                break;
            case emotionType.neutral:
                if (neutralEmotion != null)
                    currentEmotion.texture = neutralEmotion;
                break;
            case emotionType.angry:
                if (angryEmotion != null)
                    currentEmotion.texture = angryEmotion;
                break;
            case emotionType.happy:
                if (happyEmotion != null)
                    currentEmotion.texture = happyEmotion;
                break;
        }
    }
}
