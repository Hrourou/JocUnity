using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject canvasPausa; // referencia al Canvas de pausa
    private bool juegoPausado = false;
    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (juegoPausado) Reanudar();
            else Pausar();
        }
    }

    // --- Botones del menú ---
    public void IrAEscena1()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Escena1");
    }

    public void IrAEscena2()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Escena2");
    }
    public void IrAEscena0()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    public void BotonAtras()
    {
        Reanudar();
    }

    // --- Funciones de pausa ---
    public void Pausar()
    {
        if (canvasPausa == null) return;

        canvasPausa.SetActive(true);
        Time.timeScale = 0f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        juegoPausado = true;
    }

    public void Reanudar()
    {
        if (canvasPausa == null) return;

        canvasPausa.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        juegoPausado = false;
    }
}
