using UnityEngine;
using UnityEngine.SceneManagement;

public class endScene : MonoBehaviour
{
    public void backToMenu()
    {
        SceneManager.LoadScene("mainMenu");
    }
}
