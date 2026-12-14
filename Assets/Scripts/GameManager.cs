using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI enemyKilledText;
    public TextMeshProUGUI specialpointsText;
    public GameObject panelVictoria;
    public GameObject panelDerrota;
    public int enemigosAsesinados = 0;
    public int puntosEspeciales = 0;
    public int totalEnemigosParaGanar = 3;

    public GameObject cartelparedhabilitada;
    public float duracionCartel = 5f;

    public string nombreEscenaVictoria = "Win";
    public string nombreEscenaDerrota = "Lose";
    public string nombreEscenaMenu = "Menu";
    public string nombreEscenaNivel = "Instrucciones";
    private const string KEY_ELIMINACIONES = "EnemigosEliminadosPartida";

    [Header("ParedRomper")]
    public GameObject paredDesbloqueo;
    public GameObject paredDesbloqueo2;
    public bool destruirParedEnVezDeOcultar = false;

    [Header("Boss final")]
    public ReceiveDamage boss;

    private bool paredAbierta = false;
    private bool juegoTerminado = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelDerrota != null) panelDerrota.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ActualizarContadorTexto();

        if (cartelparedhabilitada != null)
        {
            cartelparedhabilitada.SetActive(false);
        }
    }

    public void EnemyKilledIncrement()
    {
        if (juegoTerminado) return;

        enemigosAsesinados++;
        ActualizarContadorTexto();

        if (!paredAbierta && enemigosAsesinados >= 5 && paredDesbloqueo != null && paredDesbloqueo2 != null)
        {
            paredAbierta = true;

            if (destruirParedEnVezDeOcultar)
            {
                Destroy(paredDesbloqueo);
                Destroy(paredDesbloqueo2);
            }
            else
            {
                paredDesbloqueo.SetActive(false);
                paredDesbloqueo2.SetActive(false);
            }

            if (cartelparedhabilitada != null)
            {
                StartCoroutine(MostrarCartelTemporal());
            }
        }
    }

    private System.Collections.IEnumerator MostrarCartelTemporal()
    {
        cartelparedhabilitada.SetActive(true);
        yield return new WaitForSeconds(duracionCartel);
        cartelparedhabilitada.SetActive(false);
    }

    public void SumarPuntosEspeciales(int cantidad)
    {
        if (juegoTerminado) return;

        puntosEspeciales += cantidad;
        ActualizarPuntosEspecialesTexto();
    }

    public void GameOver()
    {
        if (juegoTerminado) return;
        juegoTerminado = true;

        GuardarEliminacionesYIrAEscena("Lose");

        //if (panelDerrota != null)
        //{
        //    panelDerrota.SetActive(true);
        //}

        //Cursor.lockState = CursorLockMode.None;
        //Cursor.visible = true;

        //Time.timeScale = 0f;
    }

    public void ReiniciarNivel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }

    void ActualizarContadorTexto()
    {
        if (enemyKilledText != null)
        {
            enemyKilledText.text = "Enemigos Asesinados " + enemigosAsesinados;
        }
    }

    void ActualizarPuntosEspecialesTexto()
    {
        if (specialpointsText != null)
        {
            specialpointsText.text = "Monedas de Vida Obtenidas " + puntosEspeciales;
        }
    }

    public void MostrarPanelVictoria()
    {
        if (juegoTerminado) return;

        juegoTerminado = true;

        GuardarEliminacionesYIrAEscena("Win");
        
        //if (panelVictoria != null)
        //{
        //    panelVictoria.SetActive(true);
        //}

        //Cursor.lockState = CursorLockMode.None;
        //Cursor.visible = false;
        //Time.timeScale = 0f;
    }

    private void GuardarEliminacionesYIrAEscena(string nombreEscena)
    {
        PlayerPrefs.SetInt(KEY_ELIMINACIONES, enemigosAsesinados);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (!string.IsNullOrEmpty(nombreEscena))
        {
            SceneManager.LoadScene(nombreEscena);
        }
    }
}