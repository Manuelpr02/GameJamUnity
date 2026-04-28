using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PantallaVictoria : MonoBehaviour
{
    public TextMeshProUGUI textoCiudadanos;
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoMuertes;

    void Start()
    {
        int ciudadanos = PlayerPrefs.GetInt("FinalCiudadanos", 0);
        float tiempoTotal = PlayerPrefs.GetFloat("FinalTiempo", 0f);
        int muertes = PlayerPrefs.GetInt("FinalMuertes", 0);

        int minutos = Mathf.FloorToInt(tiempoTotal / 60);
        int segundos = Mathf.FloorToInt(tiempoTotal % 60);

        if (textoCiudadanos != null) textoCiudadanos.text = "Ciudadanos eliminados: " + ciudadanos;
        if (textoTiempo != null) textoTiempo.text = "Tiempo total: " + string.Format("{0:00}:{1:00}", minutos, segundos);
        if (textoMuertes != null) textoMuertes.text = "Veces muerto: " + muertes;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ReiniciarJuego()
    {
        PlayerPrefs.DeleteAll();

        SceneManager.LoadScene("Nivel1");
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void SalirDelJuego()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }
}