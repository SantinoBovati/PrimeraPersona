using UnityEngine;
using TMPro;

public class MostrarEliminacionesFinal : MonoBehaviour
{
    public TextMeshProUGUI textoEliminaciones;
    public string prefijoTexto = "Enemigos eliminados: ";
    private const string KEY_ELIMINACIONES = "EnemigosEliminadosPartida";

    void Start()
    {
        int cantidad = PlayerPrefs.GetInt(KEY_ELIMINACIONES, 0);

        if (textoEliminaciones != null)
        {
            textoEliminaciones.text = prefijoTexto + cantidad;
        }
    }
}