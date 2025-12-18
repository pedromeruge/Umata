using UnityEngine;
using UnityEngine.SceneManagement;
public class HeightSceneTransition : MonoBehaviour
{
    [SerializeField] private Transform playerHead;   // XR Camera
    [SerializeField] private float triggerHeight = 3f;
    [SerializeField] private string sceneToLoad;

    private bool triggered;

    void Update()
    {
        if (triggered)
            return;

        if (playerHead.position.y >= triggerHeight)
        {
            triggered = true;
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}