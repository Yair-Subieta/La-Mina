using UnityEngine;

public class Puerta : MonoBehaviour
{
    public bool abierta = false;
    public float velocidad = 2f;

    private bool animando = false;
    private Vector3 posicionCerrada;
    private Vector3 posicionAbierta;

    void Start()
    {
        posicionCerrada = transform.position;
        posicionAbierta = posicionCerrada + Vector3.up * 4f;
    }

    void Update()
    {
        if (!animando) return;

        Vector3 objetivo = abierta ? posicionAbierta : posicionCerrada;
        transform.position = Vector3.MoveTowards(transform.position, objetivo, velocidad * Time.deltaTime);

        if (Vector3.Distance(transform.position, objetivo) < 0.01f)
        {
            transform.position = objetivo;
            animando = false;
        }
    }

    public void Interactuar()
    {
        if (animando) return;
        abierta = !abierta;
        animando = true;
    }

    public void SerDestruida()
    {
        gameObject.SetActive(false);
    }
}