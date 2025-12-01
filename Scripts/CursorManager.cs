using UnityEngine;

public class CursorManager : MonoBehaviour
{
    void Start()
    {
        // Mostrar el cursor y desbloquearlo
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
