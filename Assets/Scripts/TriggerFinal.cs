using UnityEngine;

public class TriggerFinal : MonoBehaviour
{
    public bool esFinalBueno = false;
    public float distancia = 3f;
    private Transform jugador;

    void Start()
    {
        jugador = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (jugador == null) return;
        if (Vector3.Distance(transform.position, jugador.position) < distancia)
        {
            if (esFinalBueno && Inventario.instancia.cargando)
                Inventario.instancia.EntregarOfrenda();
            else if (esFinalBueno && Inventario.instancia.TieneTodo())
                GestorFinales.instancia.ActivarFinalBueno();
            else if (!esFinalBueno)
                GestorFinales.instancia.ActivarFinalMalo();
        }
    }
}