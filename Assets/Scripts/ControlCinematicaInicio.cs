using UnityEngine;
using UnityEngine.Playables;

public class ControlCinematicaInicio : MonoBehaviour
{
    [Header("Referencias de la Cinemática")]
    public PlayableDirector directorCinematica;
    public GameObject playerCinematica;
    public GameObject novia;

    [Header("Referencias del Gameplay")]
    public GameObject playerJuego;

    void Awake()
    {
        if (directorCinematica == null)
            directorCinematica = GetComponent<PlayableDirector>();

        if (ControlJuegoUI.saltarCinematicaAlReiniciar)
        {
            SaltarCinematica();
        }
        else
        {
            IniciarCinematica();
        }
    }

    void IniciarCinematica()
    {
        if (playerCinematica != null) playerCinematica.SetActive(true);
        if (novia != null) novia.SetActive(true);
        if (playerJuego != null) playerJuego.SetActive(false);

        if (directorCinematica != null)
        {
            directorCinematica.stopped += OnCinematicaFinalizada;
            directorCinematica.Play();
        }
    }

    void OnCinematicaFinalizada(PlayableDirector pd)
    {
        ActivarGameplay();
    }

    void SaltarCinematica()
    {
        if (directorCinematica != null)
        {
            directorCinematica.Stop();
            directorCinematica.gameObject.SetActive(false);
        }

        ActivarGameplay();
    }

    void ActivarGameplay()
    {
        if (playerCinematica != null) playerCinematica.SetActive(false);
        if (novia != null) novia.SetActive(false);

        if (playerJuego != null)
        {
            playerJuego.SetActive(true);
        }
    }
}

