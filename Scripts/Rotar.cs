using UnityEngine;

public class RotarLateral : MonoBehaviour
{
    public float velocidad = 50f;

    void Update()
    {
        transform.Rotate(velocidad * Time.deltaTime, 0, 0); // gira en eje 
        
    }
}
