using UnityEngine;
using UnityEngine.UI;

public class AmbienteController : MonoBehaviour
{
    public Slider sliderAmbiente; // el slider en la escena Opciones
    private AudioSource ambiente; // el AudioSource del objeto AudioManager

    void Start()
    {
        // Busca el objeto AudioManager que viene de la Escena 1
        GameObject audioManager = GameObject.Find("AudioManager");

        if (audioManager != null)
        {
            ambiente = audioManager.GetComponent<AudioSource>();

            // Inicializa el slider con el volumen actual
            sliderAmbiente.value = ambiente.volume;

            // Conecta el slider al cambio de volumen
            sliderAmbiente.onValueChanged.AddListener((valor) =>
            {
                ambiente.volume = valor;
            });
        }
        else
        {
            Debug.LogWarning("No se encontró el objeto AudioManager en la escena.");
        }
    }
}
