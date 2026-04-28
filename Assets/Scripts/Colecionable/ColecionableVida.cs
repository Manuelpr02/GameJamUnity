using UnityEngine;

public class ColeccionableVida : MonoBehaviour
{
    public int cantidadCura = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            MovimientoEnemigo jugador = collision.GetComponent<MovimientoEnemigo>();

            if (jugador != null)
            {
                jugador.Curar(cantidadCura);

                Destroy(gameObject);
            }
        }
    }

    void Update()
    {
        float nuevaY = Mathf.Sin(Time.time * 3f) * 0.1f;
        transform.position += new Vector3(0, nuevaY * Time.deltaTime, 0);
    }
}