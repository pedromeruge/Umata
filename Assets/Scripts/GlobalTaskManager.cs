using System.Collections.Generic;
using UnityEngine;

public class GlobalTaskManager : MonoBehaviour
{
    public static GlobalTaskManager instance;

    private int totalTaskCount = 0;
    private short completedTaskCount = 0;
    private List<NPCTask> tasks;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        tasks = new List<NPCTask>(GetComponentsInChildren<NPCTask>());
        totalTaskCount = tasks.Count;
        Debug.Log("GlobalTaskManager: Total tasks found: " + totalTaskCount);
    }

    public void addCompletedTask(NPCTask task)
    {
        completedTaskCount++;
        Debug.Log("GlobalTaskManager: Task completed. Total completed: " + completedTaskCount + "/" + totalTaskCount);
    }

    public void removeCompletedTask(NPCTask task) {
        completedTaskCount--; 
        Debug.Log("GlobalTaskManager: Task marked incomplete. Total completed: " + completedTaskCount + "/" + totalTaskCount);
    }

    public void resetAllTasks()
    {
        completedTaskCount = 0;
        Debug.Log("GlobalTaskManager: All tasks reset. Total completed: " + completedTaskCount + "/" + totalTaskCount);
    }
}
