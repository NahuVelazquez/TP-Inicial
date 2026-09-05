using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausaPanel;
public GameObject opcionesPanel;
    private bool pausado = false;

    public static bool volverDesdePausa = false;

    private void Start()
    {
        if (volverDesdePausa)
        {
            volverDesdePausa = false;
            Pausar();
        }
        else
        {
            pausaPanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (pausado)
                Continuar();
            else
                Pausar();
        }
    }

    public void Pausar()
    {
        pausado = true;
        pausaPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Continuar()
    {
        pausado = false;
        pausaPanel.SetActive(false);
        Time.timeScale = 1f;
    }

public void IrMenuPrinc()
{
    Time.timeScale = 1f;
    SceneManager.LoadScene("MenuInicial");
}
}