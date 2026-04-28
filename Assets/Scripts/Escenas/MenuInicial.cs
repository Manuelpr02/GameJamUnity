using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuInicial : MonoBehaviour
{
    public string nombreDelPrimerNivel = "Nivel1";

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void Jugar()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(nombreDelPrimerNivel);
    }

    // FUNCIÓN PARA SALIR
    public void Salir()
    {

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}