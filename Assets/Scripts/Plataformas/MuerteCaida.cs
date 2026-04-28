using UnityEngine;

public class MuerteCaida : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            MovimientoEnemigo jugador = collision.GetComponent<MovimientoEnemigo>();
            if (jugador != null)
            {
                jugador.CaidaAlVacio();
            }
        }
    }
}