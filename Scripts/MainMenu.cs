using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
    public void Jugar()
    {
        Debug.Log("Botón JUGAR presionado");
        SceneManager.LoadScene(1); // 
    }

    public void Opciones()
    {
        SceneManager.LoadScene(3);
    }

    public void Salir()
    {
        Debug.Log("Botón SALIR presionado");
        Application.Quit();
    }
}
