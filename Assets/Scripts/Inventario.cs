using UnityEngine;
using TMPro;

public class Inventario : MonoBehaviour
{
    public static Inventario instancia;

    public bool cargando = false;
    public string ofrendaActual = "";

    [HideInInspector] public GameObject ofrendaObjetoActual = null;

    private bool tieneCoca = false;
    private bool tieneAlcohol = false;
    private bool tieneVela = false;

    public TextMeshProUGUI textoHUD;

    [Header("Ofrendas en altar")]
    public GameObject ofrendaAltarCoca;
    public GameObject ofrendaAltarAlcohol;
    public GameObject ofrendaAltarVela;

    void Awake() { instancia = this; }

    void Start() { ActualizarHUD(); }

    public void RecogerOfrenda(string tipo, GameObject objetoFisico)
    {
        cargando = true;
        ofrendaActual = tipo;
        ofrendaObjetoActual = objetoFisico;
        ActualizarHUD();
    }

    public void SoltarOfrenda(Vector3 posicion)
    {
        if (!cargando || ofrendaObjetoActual == null) return;

        ofrendaObjetoActual.GetComponent<Ofrenda>().Soltar(posicion);
        ofrendaObjetoActual = null;
        cargando = false;
        ofrendaActual = "";
        ActualizarHUD();
    }

    public void EntregarOfrenda()
    {
        if (!cargando) return;

        if (ofrendaActual == "coca")
        {
            tieneCoca = true;
            if (ofrendaAltarCoca != null) ofrendaAltarCoca.SetActive(true);
        }
        if (ofrendaActual == "alcohol")
        {
            tieneAlcohol = true;
            if (ofrendaAltarAlcohol != null) ofrendaAltarAlcohol.SetActive(true);
        }
        if (ofrendaActual == "vela")
        {
            tieneVela = true;
            if (ofrendaAltarVela != null) ofrendaAltarVela.SetActive(true);
        }

        if (ofrendaObjetoActual != null)
            ofrendaObjetoActual.SetActive(false);

        ofrendaObjetoActual = null;
        cargando = false;
        ofrendaActual = "";
        ActualizarHUD();

        if (TieneTodo())
            GestorFinales.instancia.ActivarFinalBueno();
    }

    // posicionMuerte = posicion del jugador cuando El Tio lo atrapo
    public void Resetear(Vector3 posicionMuerte)
    {
        // Si moría cargando, suelta la ofrenda donde murió el jugador
        if (cargando && ofrendaObjetoActual != null)
        {
            ofrendaObjetoActual.GetComponent<Ofrenda>().Soltar(posicionMuerte);
            ofrendaObjetoActual = null;
        }

        // Las ofrendas ya entregadas al altar SE QUEDAN
        // tieneCoca / tieneAlcohol / tieneVela NO se tocan
        // Los objetos del altar NO se tocan
        cargando = false;
        ofrendaActual = "";
        ofrendaObjetoActual = null;

        ActualizarHUD();
    }

    public bool TieneTodo() => tieneCoca && tieneAlcohol && tieneVela;

    void ActualizarHUD()
    {
        if (textoHUD == null) return;

        string c = tieneCoca
            ? "<color=#FFD700>COCA [OK]</color>"
            : (cargando && ofrendaActual == "coca" ? "<color=#FFFFFF>COCA [cargando]</color>" : "<color=#555555>COCA</color>");

        string a = tieneAlcohol
            ? "<color=#FFD700>ALCOHOL [OK]</color>"
            : (cargando && ofrendaActual == "alcohol" ? "<color=#FFFFFF>ALCOHOL [cargando]</color>" : "<color=#555555>ALCOHOL</color>");

        string v = tieneVela
            ? "<color=#FFD700>VELA [OK]</color>"
            : (cargando && ofrendaActual == "vela" ? "<color=#FFFFFF>VELA [cargando]</color>" : "<color=#555555>VELA</color>");

        string portando = cargando ? $"\n<size=14><color=#AAAAAA>Portando: {ofrendaActual.ToUpper()}</color></size>" : "";
        textoHUD.text = c + "\n" + a + "\n" + v + portando;
    }
}