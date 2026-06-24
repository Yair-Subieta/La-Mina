using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class Nota : MonoBehaviour
{
    [TextArea(3, 10)]
    public string contenido = "Escribe el texto aquí";
    public GameObject panelNota;
    public TextMeshProUGUI textoNota;
    public AudioClip sonidoPapel;

    private bool notaAbierta = false;

    void Start()
    {
        panelNota.SetActive(false);
    }

    void Update()
    {
        if (notaAbierta && Keyboard.current.escapeKey.wasPressedThisFrame)
            CerrarNota();
    }

    public void Leer()
    {
        if (!notaAbierta) AbrirNota();
        else CerrarNota();
    }

    void AbrirNota()
    {
        notaAbierta = true;
        panelNota.SetActive(true);
        textoNota.text = contenido;
        if (sonidoPapel != null)
            AudioSource.PlayClipAtPoint(sonidoPapel, transform.position, 3f);
    }

    void CerrarNota()
    {
        notaAbierta = false;
        panelNota.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) { } // reservado si necesitas feedback visual
    }
}