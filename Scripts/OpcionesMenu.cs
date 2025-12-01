using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class OpcionesMenu : MonoBehaviour
{
    public Slider sliderVolumen;
    public AudioSource musicaFondo;

    private void Start()
    {
        
    }

    public void CambiarVolumen(float valor)
    {
        musicaFondo.volume = valor;
        PlayerPrefs.SetFloat("volumenMusica", valor); // Guardar valor
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene(0); // vuelve al MainMenu
    }
}
