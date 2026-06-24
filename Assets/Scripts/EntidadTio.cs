using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class EntidadTio : MonoBehaviour
{
    [Header("Detección")]
    public Transform jugador;
    public float distanciaDeteccion = 12f;
    public float distanciaAtaque = 1.2f;

    [Header("Movimiento")]
    public float velocidadPatrulla = 1.5f;
    public float velocidadPersecucion = 4.5f;

    [Header("UI")]
    public GameObject pantallaMuerte;
    public Sprite sangre;

    private Vector3[] puntosPatrulla;
    private int puntoActual = 0;
    private bool persiguiendo = false;
    private bool atrapo = false;
    private bool activo = false;
    private CharacterController controller;
    private Vector3 posicionCheckpoint = new Vector3(0, 1, 2);

    private float tiempoSinVer = 0f;
    private float tiempoMaxSinVer = 4f;

    private Vector3 posicionMuerteJugador; // donde murió el jugador

    void Start()
    {
        controller = GetComponent<CharacterController>();
        pantallaMuerte.SetActive(false);

        puntosPatrulla = new Vector3[]
        {
            new Vector3(0, 1, 160),
            new Vector3(0, 1, 170),
            new Vector3(0, 1, 180),
            new Vector3(0, 1, 190)
        };

        Invoke("Activar", 30f);
    }

    void Update()
    {
        if (!activo) return;

        if (atrapo)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
                Continuar();
            return;
        }

        float distancia = Vector3.Distance(transform.position, jugador.position);

        if (distancia < distanciaDeteccion)
        {
            persiguiendo = true;
            tiempoSinVer = 0f;
        }
        else if (persiguiendo)
        {
            tiempoSinVer += Time.deltaTime;
            if (tiempoSinVer >= tiempoMaxSinVer)
            {
                persiguiendo = false;
                tiempoSinVer = 0f;
            }
        }

        if (persiguiendo) Perseguir();
        else Patrullar();

        float distanciaX = Mathf.Abs(transform.position.x - jugador.position.x);
        float distanciaZ = Mathf.Abs(transform.position.z - jugador.position.z);
        if (distanciaX < 1f && distanciaZ < 1.2f)
            Atrapar();

        controller.Move(Vector3.down * 9.8f * Time.deltaTime);
    }

    void Activar()
    {
        activo = true;
        GestorTimer.instancia.Iniciar();

        if (GestorAudio.instancia != null)
            GestorAudio.instancia.ReproducirSonidoTio();
    }

    void Patrullar()
    {
        Vector3 destino = puntosPatrulla[puntoActual];
        destino.y = transform.position.y;
        Vector3 direccion = (destino - transform.position).normalized;
        controller.Move(direccion * velocidadPatrulla * Time.deltaTime);
        transform.LookAt(new Vector3(destino.x, transform.position.y, destino.z));

        if (Vector3.Distance(transform.position, destino) < 0.5f)
            puntoActual = (puntoActual + 1) % puntosPatrulla.Length;
    }

    void Perseguir()
    {
        ControladorJugador ctrl = jugador.GetComponent<ControladorJugador>();

        if (ctrl != null && ctrl.EstaAgachado() && !ctrl.LinternaEncendida())
        {
            float dist = Vector3.Distance(transform.position, jugador.position);
            if (dist > 8f)
            {
                tiempoSinVer += Time.deltaTime;
                if (tiempoSinVer >= 3f)
                {
                    persiguiendo = false;
                    tiempoSinVer = 0f;
                }
                return;
            }
        }

        tiempoSinVer = 0f;
        Vector3 destino = jugador.position;
        destino.y = transform.position.y;
        Vector3 direccion = (destino - transform.position).normalized;
        controller.Move(direccion * velocidadPersecucion * Time.deltaTime);
        transform.LookAt(new Vector3(destino.x, transform.position.y, destino.z));
    }

    void Atrapar()
    {
        if (atrapo) return;
        atrapo = true;

        // Guardar donde murió el jugador ANTES de moverlo al checkpoint
        posicionMuerteJugador = jugador.position;

        jugador.GetComponent<ControladorJugador>().enabled = false;
        Cursor.lockState = CursorLockMode.None;

        if (GestorAudio.instancia != null)
        {
            GestorAudio.instancia.PararTodo();
            GestorAudio.instancia.ReproducirAtaque();
        }

        GestorTimer.instancia.Detener();
        StartCoroutine(FadeMuerte());
    }

    IEnumerator FadeMuerte()
    {
        pantallaMuerte.SetActive(true);

        UnityEngine.UI.Image img = pantallaMuerte.transform.Find("ImagenSangre")
            ?.GetComponent<UnityEngine.UI.Image>();
        if (img != null && sangre != null) img.sprite = sangre;

        CanvasGroup cg = pantallaMuerte.GetComponent<CanvasGroup>();
        if (cg == null) cg = pantallaMuerte.AddComponent<CanvasGroup>();

        cg.alpha = 0f;
        float tiempo = 0f;
        while (tiempo < 2.5f)
        {
            tiempo += Time.unscaledDeltaTime;
            cg.alpha = Mathf.Clamp01(tiempo / 2.5f);
            yield return null;
        }
        cg.alpha = 1f;

        TMPro.TextMeshProUGUI tmp = pantallaMuerte.GetComponentInChildren<TMPro.TextMeshProUGUI>();
        if (tmp != null)
            tmp.text = "El Tío cobró su deuda de sangre.\n\n<size=18>[R] Continuar</size>";
    }

    void Continuar()
    {
        pantallaMuerte.SetActive(false);

        ControladorJugador ctrl = jugador.GetComponent<ControladorJugador>();
        CharacterController jugadorCC = jugador.GetComponent<CharacterController>();

        ctrl.enabled = false;
        jugadorCC.enabled = false;
        jugador.position = posicionCheckpoint;
        jugadorCC.enabled = true;
        ctrl.ResetearEstado();
        ctrl.enabled = true;

        // Pasa la posicion donde murió — la ofrenda queda ahí, no vuelve al cuarto
        if (Inventario.instancia != null)
            Inventario.instancia.Resetear(posicionMuerteJugador);

        // Reset El Tío
        CharacterController mioCC = GetComponent<CharacterController>();
        mioCC.enabled = false;
        transform.position = new Vector3(0, 1, 180);
        mioCC.enabled = true;
        persiguiendo = false;
        tiempoSinVer = 0f;
        atrapo = false;

        GestorTimer.instancia.Reanudar();
        Cursor.lockState = CursorLockMode.Locked;

        if (GestorAudio.instancia != null)
            GestorAudio.instancia.ReiniciarAudio();
    }

    public void ReiniciarJuego()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}