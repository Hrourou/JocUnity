    using UnityEngine;
    using UnityEngine.UI;

    public class ControlVolumen : MonoBehaviour
    {
        public AudioSource audioSource; // referencia al AudioSource
        public Slider slider;           // referencia al Slider

        void Start()
        {
            // Inicializa el slider con el volumen actual
            slider.value = audioSource.volume;

            // Escucha cambios en el slider
            slider.onValueChanged.AddListener(CambiarVolumen);
        }

        void CambiarVolumen(float valor)
        {
            audioSource.volume = valor; // actualiza el volumen
        }
    }
