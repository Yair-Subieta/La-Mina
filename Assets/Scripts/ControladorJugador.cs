using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ControladorJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 5f;
    public float velocidadCargando = 3.5f;
    public float velocidadCargandoCorreindo = 6f;
    public float velocidadAgachado = 2.5f;
    public float sensibilidadMouse = 2f;
    public float fuerzaSalto = 5f;

    [Header("Stamina")]
    public float staminaMax = 800f;
    public float stamina = 800f;
    public float consumoStamina = 6f;
    public float recuperacionStamina = 40f;
    public float staminaMinimaParaCorrer = 15f;

    [Header("Linterna")]
    public Light linterna;
    public float bateriaMax = 100f;
    public float bateria = 100f;
    public float consumoBateria = 5f;
    public float recargaBateria = 2.5f;

    [Header("HUD")]
    public Slider sliderStamina;
    public Slider sliderBateria;

    [Header("Referencias")]
    public Inventario inventario;

    private CharacterController controller;
    private float rotacionVertical = 0f;
    private Transform camara;
    private float velocidadVertical = 0f;
    private bool agachado = false;
    private float alturaOriginal;
    private float alturaCamara;
    private bool puedeCorrer = true;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        camara = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        alturaOriginal = controller.height;
        alturaCamara = camara.localPosition.y;

        if (sliderStamina != null) sliderStamina.value = 1f;
        if (sliderBateria != null) sliderBateria.value = 1f;
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        Mover();
        Rotar();
        ManejarAgacharse();
        ManejarLinterna();
        ActualizarBateria();

        if (Keyboard.current.eKey.wasPressedThisFrame)
            Interactuar();

        if (Keyboard.current.gKey.wasPressedThisFrame)
            SoltarOfrenda();
    }

    void Mover()
    {
        Vector2 moveInput = Vector2.zero;
        if (Keyboard.current.wKey.isPressed) moveInput.y += 1;
        if (Keyboard.current.sKey.isPressed) moveInput.y -= 1;
        if (Keyboard.current.aKey.isPressed) moveInput.x -= 1;
        if (Keyboard.current.dKey.isPressed) moveInput.x += 1;

        bool intentaCorrer = Keyboard.current.leftShiftKey.isPressed && !agachado && moveInput != Vector2.zero;
        bool corriendo = intentaCorrer && puedeCorrer;

        ActualizarStamina(corriendo);

        float velocidadActual;
        bool cargando = inventario != null && inventario.cargando;

        if (agachado)
            velocidadActual = velocidadAgachado;
        else if (corriendo && cargando)
            velocidadActual = velocidadCargandoCorreindo;
        else if (corriendo)
            velocidadActual = velocidad * 1.8f;
        else if (cargando)
            velocidadActual = velocidadCargando;
        else
            velocidadActual = velocidad;

        Vector3 movimiento = (transform.right * moveInput.x + transform.forward * moveInput.y).normalized;

        if (controller.isGrounded)
        {
            velocidadVertical = -1f;
            if (Keyboard.current.spaceKey.wasPressedThisFrame && !agachado)
                velocidadVertical = fuerzaSalto;
        }
        else
        {
            velocidadVertical -= 20f * Time.deltaTime;
        }

        Vector3 movFinal = movimiento * velocidadActual;
        movFinal.y = velocidadVertical;
        controller.Move(movFinal * Time.deltaTime);
    }

    void ActualizarStamina(bool corriendo)
    {
        if (corriendo)
        {
            stamina -= consumoStamina * Time.deltaTime;
            stamina = Mathf.Clamp(stamina, 0f, staminaMax);
            if (stamina <= 0f) puedeCorrer = false;
        }
        else
        {
            stamina += recuperacionStamina * Time.deltaTime;
            stamina = Mathf.Clamp(stamina, 0f, staminaMax);
            if (stamina >= staminaMinimaParaCorrer) puedeCorrer = true;
        }

        if (sliderStamina != null) sliderStamina.value = stamina / staminaMax;
    }

    void ActualizarBateria()
    {
        if (linterna != null && linterna.enabled)
        {
            bateria -= consumoBateria * Time.deltaTime;
            bateria = Mathf.Clamp(bateria, 0f, bateriaMax);
            if (bateria <= 0f) linterna.enabled = false;
        }
        else
        {
            bateria += recargaBateria * Time.deltaTime;
            bateria = Mathf.Clamp(bateria, 0f, bateriaMax);
        }

        if (sliderBateria != null) sliderBateria.value = bateria / bateriaMax;
    }

    void Rotar()
    {
        Vector2 mouseInput = Mouse.current.delta.ReadValue() * sensibilidadMouse * 0.1f;
        rotacionVertical -= mouseInput.y;
        rotacionVertical = Mathf.Clamp(rotacionVertical, -90f, 90f);
        camara.localRotation = Quaternion.Euler(rotacionVertical, 0f, 0f);
        transform.Rotate(Vector3.up * mouseInput.x);
    }

    void ManejarAgacharse()
    {
        if (Keyboard.current.leftCtrlKey.wasPressedThisFrame)
        {
            agachado = !agachado;
            if (agachado)
            {
                controller.height = alturaOriginal * 0.5f;
                controller.center = new Vector3(0, controller.height / 2f, 0);
                camara.localPosition = new Vector3(0, alturaCamara * 0.5f, 0);
            }
            else
            {
                controller.height = alturaOriginal;
                controller.center = new Vector3(0, controller.height / 2f, 0);
                camara.localPosition = new Vector3(0, alturaCamara, 0);
            }
        }
    }

    void ManejarLinterna()
    {
        if (Keyboard.current.fKey.wasPressedThisFrame && linterna != null)
        {
            if (!linterna.enabled && bateria <= 0f) return;
            linterna.enabled = !linterna.enabled;
        }
    }

    void Interactuar()
    {
        Collider[] cercanos = Physics.OverlapSphere(transform.position, 3f);

        Puerta puertaEncontrada = null;
        Ofrenda ofrendaEncontrada = null;
        Nota notaEncontrada = null;

        foreach (Collider col in cercanos)
        {
            if (puertaEncontrada == null) puertaEncontrada = col.GetComponent<Puerta>();
            if (ofrendaEncontrada == null) ofrendaEncontrada = col.GetComponent<Ofrenda>();
            if (notaEncontrada == null) notaEncontrada = col.GetComponent<Nota>();
        }

        if (puertaEncontrada != null) { puertaEncontrada.Interactuar(); return; }
        if (ofrendaEncontrada != null && inventario != null && !inventario.cargando)
        {
            ofrendaEncontrada.Recoger(); return;
        }
        if (notaEncontrada != null) { notaEncontrada.Leer(); return; }
    }

    void SoltarOfrenda()
    {
        if (inventario == null || !inventario.cargando) return;

        Vector3 origen = transform.position + transform.forward * 1.2f;
        origen.y += 1f;

        if (Physics.Raycast(origen, Vector3.down, out RaycastHit hit, 5f))
        {
            Vector3 posicionFinal = hit.point + Vector3.up * 0.3f;
            inventario.SoltarOfrenda(posicionFinal);
        }
        else
        {
            Vector3 posicionFinal = transform.position + transform.forward * 1.2f;
            posicionFinal.y = transform.position.y - (controller.height / 2f) + 0.3f;
            inventario.SoltarOfrenda(posicionFinal);
        }
    }

    public void ResetearEstado()
    {
        bateria = bateriaMax;
        stamina = staminaMax;
        puedeCorrer = true;
        agachado = false;
        controller.height = alturaOriginal;
        controller.center = new Vector3(0, alturaOriginal / 2f, 0);
        camara.localPosition = new Vector3(0, alturaCamara, 0);

        if (linterna != null) linterna.enabled = false;
        if (sliderStamina != null) sliderStamina.value = 1f;
        if (sliderBateria != null) sliderBateria.value = 1f;
    }

    public bool EstaAgachado() => agachado;
    public bool LinternaEncendida() => linterna != null && linterna.enabled;
    public float GetStamina() => stamina;
    public float GetBateria() => bateria;
}