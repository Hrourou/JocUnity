using UnityEngine;

public class Collectible : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager gm = FindFirstObjectByType<GameManager>();
            if (gm != null)
            {
                gm.AddCollectible(); // suma puntos y actualiza HUD
            }

            Destroy(gameObject); // elimina la moneda
        }
    }
}