using UnityEngine;

public class TriggerAltar : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Inventario inv = Inventario.instancia;
        if (inv != null && inv.cargando)
            inv.EntregarOfrenda();
    }
}