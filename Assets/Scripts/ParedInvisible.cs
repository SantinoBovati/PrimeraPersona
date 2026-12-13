using UnityEngine;

public class ParedInvisible : MonoBehaviour
{
    public enemynavigation enemigoFinalNav;
    public GameObject paredSolida;
    public bool desactivarTriggerAlPasar = true;
    private bool yaActivado = false;
    private void OnTriggerEnter(Collider other)
    {
        if (yaActivado) return;

        if (other.CompareTag("Player"))
        {
            yaActivado = true;

            if (enemigoFinalNav != null)
            {
                enemigoFinalNav.ActivarPersecucion();
            }

            if (paredSolida != null)
            {
                paredSolida.SetActive(true);
            }

            if (desactivarTriggerAlPasar)
            {
                gameObject.SetActive(false);
            }
        }
    }
}