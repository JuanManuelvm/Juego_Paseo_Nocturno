using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlJuegoUI : MonoBehaviour
{
    public static ControlJuegoUI Instance;

    // Sobrevive al recargar la escena en ReiniciarJuego()
    public static bool saltarCinematicaAlReiniciar = false;

    [Header("Paneles de UI")]
    public GameObject panelGameOver;
    public GameObject panelVictoria;

    [Header("Escena del Menú Principal")]
    public string nombreEscenaMenu = "MenuPrincipal";

    private void Awake()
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

    public void MostrarGameOver()
    {
        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
            FinalizarPartida();
        }
    }

    public void MostrarVictoria()
    {
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
            FinalizarPartida();
        }
    }

    private void FinalizarPartida()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ReiniciarJuego()
    {
        Time.timeScale = 1f;
        // Marcamos que al recargar "Prueba" se salte la cinemática
        saltarCinematicaAlReiniciar = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        // Al volver al menú, reseteamos la bandera para la próxima partida nueva
        saltarCinematicaAlReiniciar = false;
        SceneManager.LoadScene(nombreEscenaMenu);
    }
}

