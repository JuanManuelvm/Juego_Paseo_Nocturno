using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemigoIAAvanzado : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public LayerMask capaObstaculos;
    public LayerMask capaJugador;

    [Header("Campo de Visión (FOV)")]
    public float rangoDeteccion = 12f;
    public float anguloVision = 110f;

    [Header("Patrullaje")]
    public List<Transform> puntosPatrulla;
    public float tiempoEsperaEnPunto = 2f;
    public float velocidadPatrulla = 2f;
    public float velocidadPersecucion = 5.5f;
    private int indicePuntoActual = 0;
    private float temporizadorEspera = 0f;

    [Header("Ataque")]
    public float distanciaAtaque = 2f;
    private bool yaAtaco = false;

    [Header("Reacción al Policía")]
    private bool encañonadoPorPolicia = false;
    private float temporizadorEncañonado = 0f;
    public float tiempoHuidaPolicia = 4f; // Tiempo que pasa huyendo antes de volver a patrullar

    [Header("Audio del Enemigo")]
    public AudioSource audioSource;
    public AudioClip sonidoPasosPatrulla;
    public AudioClip sonidoPasosPersecucion;
    public AudioClip sonidoGritoAlerta;
    public AudioClip sonidoAtaque;

    private NavMeshAgent agente;
    private Animator animator;
    private bool yaGrito = false;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        encañonadoPorPolicia = false; // Resetear explícitamente al iniciar
        temporizadorEncañonado = 0f;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        IrAlSiguientePuntoPatrulla();
    }

    void Update()
    {
        if (jugador == null) return;

        // Prioridad 1: Si lo encañonan, huye al siguiente punto de patrulla alejado
        if (encañonadoPorPolicia)
        {
            temporizadorEncañonado += Time.deltaTime;
            if (temporizadorEncañonado >= tiempoHuidaPolicia)
            {
                encañonadoPorPolicia = false;
                temporizadorEncañonado = 0f;
            }
            // En estado de encañonado sigue patrullando o alejándose sin atacar al jugador
        }
        else
        {
            float distanciaAlJugador = Vector3.Distance(transform.position, jugador.position);

            if (distanciaAlJugador <= distanciaAtaque)
            {
                AtacarJugador();
            }
            else if (ViendoAlJugador(distanciaAlJugador))
            {
                PerseguirJugador();
            }
            else
            {
                Patrullar();
            }
        }

        if (animator != null && animator.runtimeAnimatorController != null)
        {
            animator.SetFloat("Velocidad", agente.velocity.magnitude);
        }

        GestionarSonidoPasos();
    }

    // Método que activa el Policía cuando le apunta
    public void SerEncañonadoPorPolicia(Vector3 posicionPolicia)
    {
        if (!encañonadoPorPolicia)
        {
            encañonadoPorPolicia = true;
            temporizadorEncañonado = 0f;
            yaGrito = false; // Cancela grito de persecución

            // Cambiar inmediatamente al punto de patrulla más distante
            CambiarDePuntoDePatrulla();
        }
    }

    void CambiarDePuntoDePatrulla()
    {
        if (puntosPatrulla == null || puntosPatrulla.Count == 0) return;

        // Salta al siguiente punto de patrulla de los 3 que tiene asignados
        indicePuntoActual = (indicePuntoActual + 1) % puntosPatrulla.Count;
        agente.speed = velocidadPersecucion; // Huye rápido al nuevo punto
        agente.isStopped = false;
        agente.SetDestination(puntosPatrulla[indicePuntoActual].position);
    }

    void Patrullar()
    {
        if (yaGrito) yaGrito = false;

        agente.speed = velocidadPatrulla;
        agente.isStopped = false;

        if (puntosPatrulla == null || puntosPatrulla.Count == 0) return;

        if (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance)
        {
            temporizadorEspera += Time.deltaTime;
            if (temporizadorEspera >= tiempoEsperaEnPunto)
            {
                IrAlSiguientePuntoPatrulla();
                temporizadorEspera = 0f;
            }
        }
    }

    void IrAlSiguientePuntoPatrulla()
    {
        if (puntosPatrulla.Count == 0) return;

        agente.destination = puntosPatrulla[indicePuntoActual].position;
        indicePuntoActual = (indicePuntoActual + 1) % puntosPatrulla.Count;
    }

    void PerseguirJugador()
    {
        if (agente.isOnNavMesh)
        {
            agente.isStopped = false;
            agente.speed = velocidadPersecucion;
            agente.SetDestination(jugador.position);
        }

        if (!yaGrito)
        {
            if (audioSource != null && sonidoGritoAlerta != null)
            {
                audioSource.PlayOneShot(sonidoGritoAlerta, 1.0f);
            }
            yaGrito = true;
        }
    }

    void GestionarSonidoPasos()
    {
        if (audioSource == null || yaAtaco) return;

        bool estaEnMovimiento = agente.velocity.magnitude > 0.2f && !agente.isStopped;

        if (estaEnMovimiento)
        {
            AudioClip clipDeseado = (yaGrito || encañonadoPorPolicia) ? sonidoPasosPersecucion : sonidoPasosPatrulla;

            if (clipDeseado != null)
            {
                if (!audioSource.isPlaying || audioSource.clip != clipDeseado)
                {
                    audioSource.clip = clipDeseado;
                    audioSource.volume = (yaGrito || encañonadoPorPolicia) ? 0.8f : 0.4f;
                    audioSource.loop = true;
                    audioSource.Play();
                }
            }
        }
        else
        {
            if (audioSource.isPlaying && (audioSource.clip == sonidoPasosPatrulla || audioSource.clip == sonidoPasosPersecucion))
            {
                audioSource.Stop();
            }
        }
    }

    bool ViendoAlJugador(float distancia)
    {
        if (distancia > rangoDeteccion) return false;

        // 1. Tomar la posición real a la altura del pecho/cabeza del jugador (incluso si está agachado)
        Vector3 origenRaycast = transform.position + Vector3.up * 1.5f;
        Vector3 objetivoJugador = jugador.position + Vector3.up * 1.0f; 

        Vector3 direccionHaciaJugador = (objetivoJugador - origenRaycast).normalized;
        float angulo = Vector3.Angle(transform.forward, direccionHaciaJugador);

        if (angulo < anguloVision / 2f)
        {
            RaycastHit hit;

            // 2. Usar capaObstaculos para que el Raycast NO se bloquee con triggers o zonas invisibles
            if (Physics.Raycast(origenRaycast, direccionHaciaJugador, out hit, rangoDeteccion))
            {
                // 3. Comprobar si golpeó al Jugador o a cualquiera de sus objetos hijos (Cámara, Body, etc.)
                if (hit.transform.CompareTag("Player") || hit.transform.root == jugador.root || hit.transform == jugador)
                {
                    return true;
                }
            }
        }

        return false;
    }

    void AtacarJugador()
    {
        if (yaAtaco) return;

        agente.isStopped = true;

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        Vector3 direccion = (jugador.position - transform.position).normalized;
        direccion.y = 0;
        transform.rotation = Quaternion.LookRotation(direccion);

        if (animator != null)
        {
            animator.SetTrigger("Atacar");
        }

        if (audioSource != null && sonidoAtaque != null)
        {
            audioSource.PlayOneShot(sonidoAtaque, 1.0f);
        }

        yaAtaco = true;
        Invoke(nameof(DispararGameOver), 0.8f);
    }

    void DispararGameOver()
    {
        if (ControlJuegoUI.Instance != null)
        {
            ControlJuegoUI.Instance.MostrarGameOver();
        }
    }
}