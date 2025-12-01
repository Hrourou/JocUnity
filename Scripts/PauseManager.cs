using UnityEngine;

public class PauseManager : MonoBehaviour
{
    private GameObject menuPausa; // referencia al Canvas persistente
    private bool juegoPausado = false;

    void Start()
    {
        // Busca el Canvas persistente por nombre
        menuPausa = GameObject.Find("CanvasPausa"); // usa el nombre exacto del objeto en la jerarquía
        if (menuPausa != null)
            menuPausa.SetActive(false); // asegúrate de que empieza oculto
    }

    void Update()
    {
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
        if (menuPausa == null) return;

        menuPausa.SetActive(true);   // muestra el menú
        Time.timeScale = 0f;         // congela el juego
        Cursor.visible = true;       // muestra el ratón
        Cursor.lockState = CursorLockMode.None;
        juegoPausado = true;
    }

    public void Reanudar()
    {
        if (menuPausa == null) return;

        menuPausa.SetActive(false);  // oculta el menú
        Time.timeScale = 1f;         // reanuda el juego
        Cursor.visible = false;      // oculta el ratón
        Cursor.lockState = CursorLockMode.Locked;
        juegoPausado = false;
    }
}