using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void StartGame() {
        Debug.Log("Start game");
        // Cargar escena de juego
        SceneManager.LoadScene("SampleScene");
    }

    public void ExitGame() {
        Debug.Log("Exit game");
        Application.Quit();
    }
}
