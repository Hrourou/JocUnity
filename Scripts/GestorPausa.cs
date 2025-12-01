using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorPausa : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Guarda el nombre de la escena actual
            PlayerPrefs.SetString("EscenaAnterior", SceneManager.GetActiveScene().name);

            // Carga la escena Pausa
            SceneManager.LoadScene("Pausa");
        }
    }
}
