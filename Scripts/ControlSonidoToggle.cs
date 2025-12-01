using UnityEngine;
using UnityEngine.UI;

public class ControlSonidoToggle : MonoBehaviour
{
    [SerializeField] private Toggle toggleMusica;       // referencia al Toggle en el Canvas
    [SerializeField] private AudioSource musicaManager; // referencia al AudioSource de la música

    void Start()
    {
        if (toggleMusica != null && musicaManager != null)
        {
            // Inicializa el estado del toggle según si la música está activa
            toggleMusica.isOn = musicaManager.enabled;

            // Suscribe el evento al cambio de valor del toggle
            toggleMusica.onValueChanged.AddListener(OnToggleMusica);
        }
    }

    // Este método se ejecuta cuando el usuario cambia el toggle
    private void OnToggleMusica(bool activo)
    {
        if (musicaManager != null)
        {
            musicaManager.enabled = activo; // activa o desactiva la música
        }
    }
}
