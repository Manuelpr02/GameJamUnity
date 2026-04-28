using UnityEngine;

public partial class BalaHeroe : MonoBehaviour
{
    public float velocidad = 10f;
    public float daño = 1f;
    public float tiempoVida = 3f;

    private Vector2 direccion;

    void Start()
    {
        GameObject heroe = GameObject.Find("Heroe");
        if (heroe != null && heroe.transform.localScale.x < 0)
        {
            direccion = Vector2.left;
        }
        else
        {
            direccion = Vector2.right;
        }

        Destroy(gameObject, tiempoVida);
    }

    void Update()
    {
        transform.Translate(direccion * velocidad * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            collision.GetComponent<MovimientoEnemigo>().TomarDanio(1);

            Destroy(gameObject);
        }

        if (collision.gameObject.layer == LayerMask.NameToLayer("Suelo"))
        {
            Destroy(gameObject);
        }
    }
}