using System.Collections.Generic;
using UnityEngine;

public class NPCTask : MonoBehaviour
{
    public enum TaskState
    {
        NoProgress, // no items retrieved yet
        ProgressingForward, // one or more correct items retrieved, but not all needed
        ProgressingBackward, // one or more incorrect items retrieved

        Completed // all relevant items retrieved, and no incorrect items present 
    }
    private TaskState taskState = TaskState.NoProgress;

    [Header("Required Items")]
    public List<RequiredItem> requiredItems = new List<RequiredItem>();

    [Header("Object References")]
    [SerializeField] private TaskObjectReceiver taskReceiver;
    [SerializeField] private GameObject wateringCanObject;
    private EmotionUIController emotionUIController;
    private bool taskCompleted = false;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip completeTaskSFX;
    
    private void Awake()
    {
        emotionUIController = GetComponentInChildren<EmotionUIController>();
        if (emotionUIController == null)
        {
            Debug.LogError("NPCTask: No EmotionUIController found in children.");
        }

        taskReceiver.setRequiredItems(requiredItems);
    }

    public void StartTask()
    {
        Debug.Log("NPCTask: Task started.");
        if (emotionUIController != null && !taskCompleted)
        {
            emotionUIController.ChangeEmotionToType(EmotionUIController.emotionType.sad);
            // GlobalTaskManager.instance.removeCompletedTask(this); // needed ever?
        }
    }

    public void GainProgressTask()
    {
        Debug.Log("NPCTask: Gaining progress on task.");
        if (emotionUIController != null && !taskCompleted)
        {
            emotionUIController.ChangeEmotionToType(EmotionUIController.emotionType.neutral);
        }
    }

    public void LoseProgressTask()
    {
        Debug.Log("NPCTask: Losing progress on task.");
        if (emotionUIController != null && !taskCompleted)
        {
            emotionUIController.ChangeEmotionToType(EmotionUIController.emotionType.angry);
        }
    }

    public void CompleteTask()
    {
        Debug.Log("NPCTask: Task completed!");
        if (emotionUIController != null && !taskCompleted)
        {
            taskCompleted = true;
            emotionUIController.ChangeEmotionToType(EmotionUIController.emotionType.happy);
    
            if (audioSource != null && completeTaskSFX != null)
            {
                audioSource.PlayOneShot(completeTaskSFX);
            }

            EnableWateringCan();
            
            ColorProgression.Instance?.AdvanceColor();

            GlobalTaskManager.instance.addCompletedTask(this);
        }
    }

    private void EnableWateringCan()
    {
        if (wateringCanObject != null)
        {
            wateringCanObject.SetActive(true);
        }
    }
}
