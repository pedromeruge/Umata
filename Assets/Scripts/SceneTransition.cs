using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject howToPlay;
    public void PlayGame()
    {
        SceneManager.LoadScene("office-scene");
    }

    public void HowToPlay()
    {
        mainMenu.SetActive(false);
        howToPlay.SetActive(true);
    }

    public void Back()
    {
        mainMenu.SetActive(true);
        howToPlay.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
