using UnityEngine;
using UnityEngine.SceneManagement;

public class Pausa : MonoBehaviour
{
    public GameObject menuPausa; 

    private bool juegoPausado = false;

    void Update()
    {
        // Al pulsar ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado)
                Reanudar();
            else
                Pausar();
        }
    }

    public void Pausar()
    {
        menuPausa.SetActive(true);
        Time.timeScale = 0f; // Detiene el tiempo del juego
        juegoPausado = true;
    }

    public void Reanudar()
    {
        menuPausa.SetActive(false);
        Time.timeScale = 1f; // Reanuda el tiempo
        juegoPausado = false;
    }

    public void IrOpciones()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(3);
    }

    public void Salir()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); 
        
    }
}
