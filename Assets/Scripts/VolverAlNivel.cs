using UnityEngine;
using UnityEngine.SceneManagement;

public class VolverAlNivel : MonoBehaviour
{
    [Header("Escena del nivel")]
    public string nombreEscenaNivel = "PlaygroundFirst";
    public string nombreEscenaMenu = "Menu";
    public string nombreEscenaIntrucciones = "Instrucciones";

    public void IrAlNivel()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (!string.IsNullOrEmpty(nombreEscenaNivel))
        {
            SceneManager.LoadScene(nombreEscenaNivel);
        }
    }
    
    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (!string.IsNullOrEmpty(nombreEscenaMenu))
        {
            SceneManager.LoadScene(nombreEscenaMenu);
        }
    }

    public void IrAInstrucciones()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (!string.IsNullOrEmpty(nombreEscenaIntrucciones))
        {
            SceneManager.LoadScene(nombreEscenaIntrucciones);
        }
    }
}
