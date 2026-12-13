using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerCollision : MonoBehaviour
{
    public int vidaMax = 100;
    public int dano = 20;
    public float tiempoEntreGolpes = 2.15f;
    public int curacionVida = 20;

    public int vida;
    float proximoGolpe;
    bool muerto;

    public UnityEngine.UI.Image barravida;

    void Start()
    {
        vida = vidaMax;
        ActualizarBarraVida();
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Debug.Log("Choqué con: " + hit.gameObject.name + " / tag: " + hit.gameObject.tag);
        if (muerto) return;
        bool isEnemy = hit.collider.CompareTag("Enemy") || hit.collider.CompareTag("FinalEnemy");
        if (!isEnemy) return;
        if (Time.time < proximoGolpe) return;
        Debug.Log("Golpe recibido de " + hit.collider.name + ". Vida: " + vida);

        RecibirDano(dano);
    }

    public void RecibirDano(int cantidad)
    {
        proximoGolpe = Time.time + tiempoEntreGolpes;
        vida = Mathf.Max(0, vida - cantidad);
        ActualizarBarraVida();

        if (vida <= 0)
        {
            muerto = true;
            if (GameManager.Instance != null)
                GameManager.Instance.GameOver();
        }
    }

    public bool IntentarCurar(int cantidad)
    {
        if (muerto) return false;
        if (vida >= vidaMax) return false;

        vida = Mathf.Min(vidaMax, vida + cantidad);
        ActualizarBarraVida();
        return true;
    }

    void ActualizarBarraVida()
    {
        if (barravida != null)
        {
            barravida.fillAmount = (float)vida / vidaMax;
        }
    }
}