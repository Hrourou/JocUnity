using UnityEngine;
using UnityEngine.SceneManagement;

public class MonedaFinal : MonoBehaviour
{
    public GameObject panelVictoria;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            panelVictoria.SetActive(true); 
            Destroy(gameObject);
            SceneManager.LoadScene(5);
        }
    }
}
