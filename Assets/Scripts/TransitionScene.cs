using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionScene : MonoBehaviour
{
    void OggerEnter(Collider other)
    {
      if (other.CompareTag("Player"))
      {
          SceneManager.LoadScene("garden");
      }
    }
}
