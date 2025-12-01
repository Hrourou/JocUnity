    using UnityEngine;

    public class CanvasPausaPersistente : MonoBehaviour
    {
        void Awake()
        {
            // Evita duplicados si vuelves a cargar Escena1
            if (FindObjectsOfType<CanvasPausaPersistente>().Length > 1)
            {
                Destroy(gameObject);
                return;
            }

            DontDestroyOnLoad(gameObject); // mantiene el Canvas vivo
            //gameObject.SetActive(false);   // empieza oculto
        }
    }
