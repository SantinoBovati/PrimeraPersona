using UnityEngine;

public class Coin : MonoBehaviour
{
    int coinValue = 1;
    int CuracionVida = 20;
    private bool collected = false;

    private void OnTriggerStay(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            PlayerCollision playerCollision = other.GetComponent<PlayerCollision>();

            if (playerCollision != null && playerCollision.IntentarCurar(CuracionVida))
            {
                collected = true;

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SumarPuntosEspeciales(coinValue);
                }

                Destroy(gameObject);
            }
        }
    }
}