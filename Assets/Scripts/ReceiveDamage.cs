using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ReceiveDamage : MonoBehaviour
{

    public int health = 100;

    public TextMeshProUGUI HealthText;

    public Image BarraHealth;

    public enemynavigation enemynavigation;

    public GameObject canvasdevida;

    private bool isDead = false;

    [Header("Drop de moneda")]
    public GameObject monedaPrefab;
    public float offsetAlturaMoneda = 0.5f;

    void Start()
    {
        enemynavigation = GetComponent<enemynavigation>();
    }


    void Update()
    {
        
    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            Debug.Log("Hit by projectile");
            Destroy(collision.gameObject);
            health -= 25;
            if (HealthText != null)
            {
                HealthText.text = health.ToString();
            }
            if (BarraHealth != null)
            {
                BarraHealth.fillAmount = health / 100f;
            }
            Debug.Log("Health: " + health);
            if (health <= 0 && !isDead)
            {
                isDead = true;

                Debug.Log("Object destroyed");

                Collider col = GetComponent<Collider>();
                if (col != null)
                {
                    col.enabled = false;
                }

                SoltarMoneda();

                DestruirEnemigo();

                if (col != null)
                {
                    col.enabled = false;
                }

                enemynavigation.die();

                if (canvasdevida != null)
                {
                    canvasdevida.SetActive(false);
                }
            }
        }
    }

    public void DestruirEnemigo()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.EnemyKilledIncrement();
        }

        Destroy(gameObject, 4f);
    }

    private void SoltarMoneda()
    {
        if (monedaPrefab != null)
        {
            Vector3 posicionSpawn = transform.position + Vector3.up * offsetAlturaMoneda;
            Instantiate(monedaPrefab, posicionSpawn, Quaternion.identity);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }
        }
    }

}
