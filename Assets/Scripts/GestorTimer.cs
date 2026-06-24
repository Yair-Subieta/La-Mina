using UnityEngine;
using TMPro;

public class GestorTimer : MonoBehaviour
{
    public static GestorTimer instancia;

    public TextMeshProUGUI textoTimer;
    public float tiempoTotal = 180f;

    private float tiempoRestante;
    private bool activo = false;

    void Awake() { instancia = this; }

    void Start()
    {
        tiempoRestante = tiempoTotal;
        ActualizarTexto();
    }

    void Update()
    {
        if (!activo) return;

        tiempoRestante -= Time.deltaTime;
        tiempoRestante = Mathf.Max(0f, tiempoRestante);
        ActualizarTexto();

        if (textoTimer != null)
            textoTimer.color = tiempoRestante <= 30f ? Color.red : Color.white;

        if (tiempoRestante <= 0f)
        {
            activo = false;
            if (GestorFinales.instancia != null)
                GestorFinales.instancia.ActivarFinalMalo("tiempo");
        }
    }

    public void Iniciar()  { activo = true; }
    public void Detener()  { activo = false; }
    public void Reanudar() { activo = true; }

    public void Reiniciar()
    {
        tiempoRestante = tiempoTotal;
        activo = true;
        if (textoTimer != null) textoTimer.color = Color.white;
        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        if (textoTimer == null) return;
        int minutos  = Mathf.FloorToInt(tiempoRestante / 60f);
        int segundos = Mathf.FloorToInt(tiempoRestante % 60f);
        textoTimer.text = $"{minutos}:{segundos:D2}";
    }
}