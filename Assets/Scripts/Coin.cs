using UnityEngine;

public class Coin : MonoBehaviour
{
    int coinValue = 1;
    private bool collected = false;
   
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Algo tocó la moneda: " + other.name + " | Tag: " + other.tag);
        if (collected) return;
        if (other.CompareTag("Player"))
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
