using UnityEngine;

public class PlataformaMovil : MonoBehaviour
{
    public float velocidad = 3f;
    public float distanciaX = 5f;
    public bool empezarDerecha = true;

    private Vector3 puntoA;
    private Vector3 puntoB;
    private Vector3 destinoActual;

    void Start()
    {
        puntoA = transform.position;
        puntoB = new Vector3(transform.position.x + distanciaX, transform.position.y, transform.position.z);

        destinoActual = empezarDerecha ? puntoB : puntoA;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, destinoActual, velocidad * Time.deltaTime);

        if (Vector3.Distance(transform.position, destinoActual) < 0.1f)
        {
            destinoActual = (destinoActual == puntoA) ? puntoB : puntoA;
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (collision.contactCount > 0 && collision.GetContact(0).normal.y < -0.5f)
            {
                collision.transform.SetParent(transform);
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}