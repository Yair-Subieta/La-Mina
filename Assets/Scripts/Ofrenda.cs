using UnityEngine;

public class Ofrenda : MonoBehaviour
{
    public string tipo;
    public AudioClip sonidoRecoger;

    private Vector3 posicionOriginal;
    private Quaternion rotacionOriginal;

    void Awake()
    {
        posicionOriginal = transform.position;
        rotacionOriginal = transform.rotation;
    }

    public void Recoger()
    {
        if (Inventario.instancia == null)
        {
            Debug.LogError("Inventario.instancia es NULL");
            return;
        }

        if (sonidoRecoger != null)
            AudioSource.PlayClipAtPoint(sonidoRecoger, transform.position, 10f);

        Inventario.instancia.RecogerOfrenda(tipo, gameObject);
        gameObject.SetActive(false);
    }

    public void Soltar(Vector3 posicion)
    {
        transform.position = posicion;
        gameObject.SetActive(true);
    }

    public void ResetearPosicion()
    {
        transform.position = posicionOriginal;
        transform.rotation = rotacionOriginal;
        gameObject.SetActive(true);
    }
}