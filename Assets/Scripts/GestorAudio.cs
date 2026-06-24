using UnityEngine;

public class GestorAudio : MonoBehaviour
{
    public static GestorAudio instancia;

    public AudioClip ambiente;
    public AudioClip pasos;
    public AudioClip respiracion;
    public AudioClip sonidoTio;
    public AudioClip sonidoAtaque;

    private AudioSource srcAmbiente;
    private AudioSource srcJugador;
    private AudioSource srcTio;
    private AudioSource srcAtaque;
    private Transform jugador;
    private Transform tio;
    private float tiempoUltimoPaso = 0f;
    private bool muerto = false;

    void Awake()
    {
        instancia = this;
        srcAmbiente = gameObject.AddComponent<AudioSource>();
        srcJugador = gameObject.AddComponent<AudioSource>();
        srcTio = gameObject.AddComponent<AudioSource>();
        srcAtaque = gameObject.AddComponent<AudioSource>();
    }

    void Start()
    {
        jugador = GameObject.FindWithTag("Player").transform;
        tio = GameObject.Find("ElTio").transform;

        srcAmbiente.clip = ambiente;
        srcAmbiente.loop = true;
        srcAmbiente.volume = 0.4f;
        srcAmbiente.Play();
    }

    void Update()
    {
        if (muerto) return;
        ManejarPasos();
        ManejarTio();
    }

    void ManejarPasos()
    {
        if (jugador == null) return;
        CharacterController cc = jugador.GetComponent<CharacterController>();
        bool moviendose = cc.velocity.magnitude > 0.5f && cc.isGrounded;
        if (moviendose && Time.time - tiempoUltimoPaso > 0.5f)
        {
            tiempoUltimoPaso = Time.time;
            srcJugador.PlayOneShot(pasos, 0.6f);
        }
    }

    void ManejarTio()
    {
        if (tio == null || jugador == null) return;
        float distancia = Vector3.Distance(tio.position, jugador.position);

        if (distancia < 10f && !srcJugador.isPlaying)
            srcJugador.PlayOneShot(respiracion, 0.8f);

        if (distancia < 40f)
        {
            if (!srcTio.isPlaying)
            {
                srcTio.clip = sonidoTio;
                srcTio.loop = true;
                srcTio.Play();
            }
            srcTio.volume = Mathf.Lerp(0f, 1f, 1f - distancia / 40f);
        }
        else
        {
            srcTio.Stop();
        }
    }

    public void ReproducirSonidoTio()
    {
        if (sonidoTio != null)
            srcAtaque.PlayOneShot(sonidoTio, 1f);
    }

    public void PararTodo()
    {
        muerto = true;
        srcAmbiente.Stop();
        srcJugador.Stop();
        srcTio.Stop();
    }

    public void ReproducirAtaque()
    {
        if (sonidoAtaque != null)
            srcAtaque.PlayOneShot(sonidoAtaque, 1f);
    }

    public void ReiniciarAudio()
    {
        muerto = false;
        srcAmbiente.Play();
    }
}