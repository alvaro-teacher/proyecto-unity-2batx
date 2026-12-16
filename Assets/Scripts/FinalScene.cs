using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class FinalScene : MonoBehaviour
{
    public TextMeshProUGUI texto;


    void Start() {
        if (DataPersistente.haGanado) {
            texto.text = "Has ganado!";
        }
        else {
            texto.text = "Game Over";
        }
    }

    public void StartGame() {
        Debug.Log("Start game");
        DataPersistente.numMonedas = 0;
        // Cargar escena de juego
        
        SceneManager.LoadScene("SampleScene");
    }

    public void ExitGame() {
        Debug.Log("Exit game");
        Application.Quit();
    }
}
