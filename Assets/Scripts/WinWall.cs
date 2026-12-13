using UnityEngine;

public class WinWall : MonoBehaviour
{
    public bool desactivarAlPasar = true;
    private bool victoriaActivada = false;

    private void OnTriggerEnter(Collider other)
    {
        if (victoriaActivada) return;

        if (other.CompareTag("Player"))
        {
            victoriaActivada = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.MostrarPanelVictoria();
            }

            if (desactivarAlPasar)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
