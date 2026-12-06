using UnityEngine;

public class PoliciaController : MonoBehaviour
{
    [Header("Referencias")]
    public Transform jugador;
    public LayerMask capaObstaculos;

    [Header("Rangos y Visión")]
    public float distanciaCercaJugador = 5f; // Distancia máxima para considerar que está "al lado del player"
    public float rangoVisionAsaltante = 10f; // Qué tan lejos puede ver a un asaltante
    public float anguloVision = 120f;

    [Header("Estado del Policía")]
    public Transform asaltanteDetectado;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (jugador == null) return;

        float distanciaAlJugador = Vector3.Distance(transform.position, jugador.position);
        bool estaAlLadoDelPlayer = distanciaAlJugador <= distanciaCercaJugador;

        // Buscar asaltantes cercanos en el campo de visión
        Transform asaltanteCercano = BuscarAsaltanteEnVision();

        if (estaAlLadoDelPlayer && asaltanteCercano != null)
        {
            // Apuntar al asaltante
            asaltanteDetectado = asaltanteCercano;
            ApuntarAAsaltante(asaltanteDetectado);
        }
        else
        {
            // Volver a Idle
            asaltanteDetectado = null;
            if (animator != null)
            {
                animator.SetBool("Apuntando", false);
            }
        }
    }

    Transform BuscarAsaltanteEnVision()
    {
        // Busca a cualquier objeto que tenga el script EnemigoIAAvanzado adjunto
        EnemigoIAAvanzado[] asaltantes = Object.FindObjectsByType<EnemigoIAAvanzado>(FindObjectsSortMode.None);

        foreach (EnemigoIAAvanzado asaltante in asaltantes)
        {
            float distancia = Vector3.Distance(transform.position, asaltante.transform.position);

            if (distancia <= rangoVisionAsaltante)
            {
                // Retorna directamente al asaltante si está en el rango
                return asaltante.transform;
            }
        }
        return null;
    }

    void ApuntarAAsaltante(Transform objetivo)
    {
        // Girar suavemente hacia el asaltante sin mover el cuerpo de sitio
        Vector3 direccion = (objetivo.position - transform.position).normalized;
        direccion.y = 0; // Mantener plano horizontal
        if (direccion != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direccion), Time.deltaTime * 5f);
        }

        // Activar animación de apuntar
        if (animator != null)
        {
            animator.SetBool("Apuntando", true);
        }

        // Notificar al asaltante que está siendo encañonado
        EnemigoIAAvanzado scriptAsaltante = objetivo.GetComponent<EnemigoIAAvanzado>();
        if (scriptAsaltante != null)
        {
            scriptAsaltante.SerEncañonadoPorPolicia(transform.position);
        }
    }

    void OnDrawGizmosSelected()
    {
        // Visualizar rangos en el editor cuando seleccionas al policía
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, distanciaCercaJugador);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoVisionAsaltante);
    }
    
}