using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class GestorFinales : MonoBehaviour
{
    public static GestorFinales instancia;

    public GameObject pantallaFinal;
    public TextMeshProUGUI textoFinal;
    public Transform jugador;

    [HideInInspector] public bool finalActivado = false;

    void Awake() { instancia = this; }

    public void ActivarFinalBueno()
    {
        if (finalActivado) return;
        finalActivado = true;
        StartCoroutine(MostrarFinal(
            "Las ofrendas fueron aceptadas.\nLas almas descansan en paz.\nEl Tío te dejó ir… esta vez.",
            new Color(0.8f, 0.6f, 0.1f)
        ));
    }

    public void ActivarFinalMalo(string razon = "")
    {
        if (finalActivado) return;
        finalActivado = true;
        string texto = razon == "tiempo"
            ? "El tiempo se acabó.\nEl Tío no perdona a quienes llegan tarde."
            : "El Tío cobró su deuda de sangre.";
        StartCoroutine(MostrarFinal(texto, new Color(0.8f, 0f, 0f)));
    }

    public void Resetear()
    {
        finalActivado = false;
        pantallaFinal.SetActive(false);
    }

    IEnumerator MostrarFinal(string texto, Color color)
    {
        pantallaFinal.SetActive(true);
        textoFinal.text = texto;
        textoFinal.color = color;

        CanvasGroup cg = pantallaFinal.GetComponent<CanvasGroup>();
        if (cg == null) cg = pantallaFinal.AddComponent<CanvasGroup>();

        cg.alpha = 0f;
        float tiempo = 0f;
        while (tiempo < 3f)
        {
            tiempo += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Clamp01(tiempo / 3f);
            yield return null;
        }

        cg.alpha = 1f;
        textoFinal.text = texto + "\n\n<size=18>[M] Volver al menú</size>";
        Cursor.lockState = CursorLockMode.None;

        while (true)
        {
            if (Keyboard.current.mKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene("MenuPrincipal");
                yield break;
            }
            yield return null;
        }
    }
}