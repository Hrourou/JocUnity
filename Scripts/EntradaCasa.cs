using UnityEngine;
using UnityEngine.SceneManagement;

public class EntradaCasa : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene("Escena2");// cambia a la escena 2
        }
    }
}
