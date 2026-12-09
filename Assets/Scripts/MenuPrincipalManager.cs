using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipalManager : MonoBehaviour
{
    [Header("Paneles del Menú")]
    public GameObject panelMenuPrincipal;
    public GameObject panelControles;

    [Header("Escena a Cargar")]
    public string nombreEscenaJuego = "Prueba";

    [Header("Audio del Menú")]
    public AudioSource audioSource;
    public AudioClip sonidoLinterna;

    void Start()
    {
        Time.timeScale = 1f; // Asegura que el tiempo corra normal al volver del juego
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        MostrarMenuPrincipal();
    }

    public void ReproducirSonidoBoton()
    {
        if (audioSource != null && sonidoLinterna != null)
        {
            audioSource.PlayOneShot(sonidoLinterna);
        }
    }

    public void Jugar()
    {
        ReproducirSonidoBoton();
        // Al venir desde el menú principal, la cinemática DEBE reproducirse
        ControlJuegoUI.saltarCinematicaAlReiniciar = false;
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void MostrarControles()
    {
        ReproducirSonidoBoton();
        panelMenuPrincipal.SetActive(false);
        panelControles.SetActive(true);
    }

    public void MostrarMenuPrincipal()
    {
        panelMenuPrincipal.SetActive(true);
        panelControles.SetActive(false);
    }

    public void SalirDelJuego()
    {
        ReproducirSonidoBoton();
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}

