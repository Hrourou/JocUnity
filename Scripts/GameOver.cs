using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverUI;

    public void MostrarGameOver()
    {
        gameOverUI.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }

    public void Salir()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); 
    }
}
