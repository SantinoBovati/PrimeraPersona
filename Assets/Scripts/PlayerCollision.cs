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

    [Header("Sonido de pasos")]
    public AudioSource pasosAudioSource;
    public AudioClip sonidoPasos;
    public float velocidadMinimaPasos = 0.1f;

    [Header("Sonido de ataque enemigo")]
    public AudioSource ataqueEnemigoAudioSource;
    public AudioClip sonidoAtaqueEnemigo;

    private CharacterController characterController;

    void Start()
    {
        vida = vidaMax;
        ActualizarBarraVida();

        characterController = GetComponent<CharacterController>();

        if (pasosAudioSource != null)
        {
            pasosAudioSource.loop = true;
            pasosAudioSource.playOnAwake = false;
            if (sonidoPasos != null && pasosAudioSource.clip == null)
            {
                pasosAudioSource.clip = sonidoPasos;
            }
        }
    }

    void Update()
    {
        ActualizarSonidoPasos();
    }

    void ActualizarSonidoPasos()
    {
        if (pasosAudioSource == null || pasosAudioSource.clip == null) return;

        if (muerto || Time.timeScale <= 0f)
        {
            if (pasosAudioSource.isPlaying)
                pasosAudioSource.Stop();
            return;
        }

        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        bool hayInputWASD = Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f;

        bool seEstaMoviendo = hayInputWASD;

        if (characterController != null)
        {
            Vector3 velHorizontal = new Vector3(characterController.velocity.x, 0f, characterController.velocity.z);
            seEstaMoviendo = hayInputWASD && velHorizontal.magnitude > velocidadMinimaPasos && characterController.isGrounded;
        }

        if (seEstaMoviendo)
        {
            if (!pasosAudioSource.isPlaying)
                pasosAudioSource.Play();
        }
        else
        {
            if (pasosAudioSource.isPlaying)
                pasosAudioSource.Stop();
        }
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

        if (ataqueEnemigoAudioSource != null && sonidoAtaqueEnemigo != null)
        {
            ataqueEnemigoAudioSource.PlayOneShot(sonidoAtaqueEnemigo);
        }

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