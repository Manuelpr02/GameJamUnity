using UnityEngine;

public class HeroeAI : MonoBehaviour
{
    public float velocidad = 3f;
    public Transform puntoA;
    public Transform puntoB;
    private Vector3 destinoActual;

    public Transform jugador;
    public float rangoDeteccion = 10f;
    public GameObject proyectilPrefab;
    public Transform puntoDisparo;
    public float cadenciaFuego = 1.5f;
    private float cronometroDisparo;

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        destinoActual = puntoB.position;
    }

    void Update()
    {
        float distanciaAlJugador = Vector2.Distance(transform.position, jugador.position);

        if (distanciaAlJugador < rangoDeteccion)
        {
            AtacarJugador();
        }
        else
        {
            Patrullar();
        }
    }

    void Patrullar()
    {
        if (anim != null) anim.SetBool("Disparando", false);

        transform.position = Vector2.MoveTowards(transform.position, destinoActual, velocidad * Time.deltaTime);

        if (destinoActual.x > transform.position.x) transform.localScale = new Vector3(1, 1, 1);
        else transform.localScale = new Vector3(-1, 1, 1);

        if (Vector2.Distance(transform.position, destinoActual) < 0.2f)
        {
            destinoActual = (destinoActual == puntoA.position) ? puntoB.position : puntoA.position;
        }
    }

    void AtacarJugador()
    {
        if (anim != null) anim.SetBool("Disparando", true);

        if (jugador.position.x > transform.position.x) transform.localScale = new Vector3(1, 1, 1);
        else transform.localScale = new Vector3(-1, 1, 1);

        cronometroDisparo += Time.deltaTime;
        if (cronometroDisparo >= cadenciaFuego)
        {
            Instantiate(proyectilPrefab, puntoDisparo.position, Quaternion.identity);
            cronometroDisparo = 0;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
    }
}