using UnityEngine;
using TMPro;

public class PortalFinal : MonoBehaviour
{
    public int heroesNecesarios = 5;
    public string nombreEscenaFinal = "EscenaVictoria";

    public TextMeshProUGUI textoAviso; 
    public float tiempoVisible = 3f;

    private void Start()
    {
        if (textoAviso != null) textoAviso.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            MovimientoEnemigo jugador = collision.GetComponent<MovimientoEnemigo>();

            if (jugador != null)
            {
                int bajasActuales = jugador.GetBajasHeroes();

                if (bajasActuales >= heroesNecesarios)
                {
                    jugador.GanarNivel();
                }
                else
                {
                    int faltantes = heroesNecesarios - bajasActuales;
                    MostrarMensaje(faltantes);
                }
            }
        }
    }

    void MostrarMensaje(int cantidad)
    {
        if (textoAviso != null)
        {
            textoAviso.text = "Te falta eliminar a " + cantidad + " héroes.";
            textoAviso.gameObject.SetActive(true);
            CancelInvoke("OcultarMensaje");
            Invoke("OcultarMensaje", tiempoVisible);
        }
    }

    void OcultarMensaje()
    {
        if (textoAviso != null) textoAviso.gameObject.SetActive(false);
    }
}