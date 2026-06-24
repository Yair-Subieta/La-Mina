using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Pantallas")]
    public CanvasGroup pantallaIntro;
    public CanvasGroup pantallaMenu;
    public CanvasGroup pantallaCreditos;
    public Image pantallaNegra;

    [Header("Textos — Intro")]
    public TextMeshProUGUI textoTitulo;

    [Header("Textos — Menú")]
    public TextMeshProUGUI textoHistoria;
    public TextMeshProUGUI textoVersion;

    [Header("Botones — Menú")]
    public Button btnJugar;
    public Button btnCreditos;
    public Button btnSalir;

    [Header("Pantalla Créditos")]
    public TextMeshProUGUI textoCreditos;
    public Button btnVolverCreditos;

    [Header("Audio")]
    public AudioClip sonidoAmbiente;
    public AudioClip sonidoClick;
    public AudioClip sonidoTitulo;

    [Header("Config")]
    public string escenaJuego = "Mina_Principal";
    public string version = "v1.0";

    private AudioSource audioSource;
    private bool transicionando = false;

    readonly string HISTORIA =
        "Las minas de Bolivia guardan secretos\n" +
        "que los vivos no deben conocer.\n\n" +
        "<color=#BB8844>El Tío</color> — dueño de las profundidades —\n" +
        "exige respeto.\n\n" +
        "Un grupo de mineros ignoró el ritual sagrado.\n" +
        "Ninguno salió.\n\n" +
        "Tú eres el último. Atrapado en las profundidades.\n" +
        "Encuentra las ofrendas. Llévalas al altar.\n" +
        "<color=#882222>O quédate con ellos... para siempre.</color>";

    readonly string CREDITOS =
        "<size=130%><color=#BB8844>CRÉDITOS</color></size>\n\n" +
        "<color=#888888>Desarrollo</color>\n" +
        "Equipo Multimedia Hito 4\n\n" +
        "<color=#888888>Assets</color>\n" +
        "Garshasp · Blood Decal Pack\n" +
        "Yughues Free Materials\n\n" +
        "<color=#888888>Motor</color>\n" +
        "Unity 2022 LTS\n\n\n" +
        "<size=80%><color=#555555>Inspirado en el folclore minero boliviano.\n" +
        "El Tío vive en cada mina del Cerro Rico.</color></size>";

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.volume = 0f;
        if (sonidoAmbiente != null) audioSource.clip = sonidoAmbiente;

        SetAlpha(pantallaIntro, 0f);
        SetAlpha(pantallaMenu, 0f);
        SetAlpha(pantallaCreditos, 0f);
        SetInteractable(pantallaMenu, false);
        SetInteractable(pantallaCreditos, false);
        if (pantallaNegra != null) SetImageAlpha(pantallaNegra, 1f);

        if (textoVersion != null) textoVersion.text = version;
        if (textoHistoria != null) textoHistoria.text = "";
        if (textoCreditos != null) textoCreditos.text = CREDITOS;

        if (btnJugar != null)          btnJugar.onClick.AddListener(OnJugar);
        if (btnCreditos != null)       btnCreditos.onClick.AddListener(OnCreditos);
        if (btnSalir != null)          btnSalir.onClick.AddListener(OnSalir);
        if (btnVolverCreditos != null) btnVolverCreditos.onClick.AddListener(OnVolverCreditos);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(SecuenciaInicio());
    }

    IEnumerator SecuenciaInicio()
    {
        yield return StartCoroutine(FadeImage(pantallaNegra, 1f, 0f, 1.5f));
        yield return StartCoroutine(FadeGroup(pantallaIntro, 0f, 1f, 1f));

        if (textoTitulo != null)
        {
            textoTitulo.alpha = 0f;
            textoTitulo.transform.localScale = Vector3.one * 1.15f;
            yield return new WaitForSeconds(0.3f);

            if (sonidoTitulo != null) audioSource.PlayOneShot(sonidoTitulo);

            float t = 0f;
            while (t < 0.7f)
            {
                t += Time.deltaTime;
                float p = t / 0.7f;
                textoTitulo.alpha = p;
                textoTitulo.transform.localScale = Vector3.Lerp(Vector3.one * 1.15f, Vector3.one, p);
                yield return null;
            }
            textoTitulo.alpha = 1f;
            textoTitulo.transform.localScale = Vector3.one;
        }

        yield return new WaitForSeconds(2f);

        if (sonidoAmbiente != null)
        {
            audioSource.Play();
            yield return StartCoroutine(FadeAudio(0f, 0.5f, 2f));
        }

        yield return StartCoroutine(FadeGroup(pantallaIntro, 1f, 0f, 1.2f));
        yield return StartCoroutine(FadeGroup(pantallaMenu, 0f, 1f, 1f));
        SetInteractable(pantallaMenu, true);

        if (textoHistoria != null)
            yield return StartCoroutine(EscribirTextoRich(textoHistoria, HISTORIA, 0.025f));
    }

    IEnumerator EscribirTextoRich(TextMeshProUGUI tmp, string texto, float delay)
    {
        tmp.text = "";
        string acumulado = "";
        bool enTag = false;
        string tagBuffer = "";

        foreach (char c in texto)
        {
            if (c == '<') { enTag = true; tagBuffer = "<"; continue; }
            if (enTag)
            {
                tagBuffer += c;
                if (c == '>') { enTag = false; acumulado += tagBuffer; tagBuffer = ""; tmp.text = acumulado; }
                continue;
            }
            acumulado += c;
            tmp.text = acumulado;
            yield return new WaitForSeconds(delay);
        }
    }

    void OnJugar()
    {
        if (transicionando) return;
        PlayClick();
        StartCoroutine(CargarEscena());
    }

    IEnumerator CargarEscena()
    {
        transicionando = true;
        SetInteractable(pantallaMenu, false);
        yield return StartCoroutine(FadeGroup(pantallaMenu, 1f, 0f, 0.8f));
        yield return StartCoroutine(FadeImage(pantallaNegra, 0f, 1f, 1f));
        yield return StartCoroutine(FadeAudio(audioSource.volume, 0f, 0.8f));
        SceneManager.LoadScene(escenaJuego);
    }

    void OnCreditos()
    {
        if (transicionando) return;
        PlayClick();
        StartCoroutine(MostrarCreditos());
    }

    IEnumerator MostrarCreditos()
    {
        transicionando = true;
        SetInteractable(pantallaMenu, false);
        yield return StartCoroutine(FadeGroup(pantallaMenu, 1f, 0f, 0.5f));
        yield return StartCoroutine(FadeGroup(pantallaCreditos, 0f, 1f, 0.5f));
        SetInteractable(pantallaCreditos, true);
        transicionando = false;
    }

    void OnVolverCreditos()
    {
        if (transicionando) return;
        PlayClick();
        StartCoroutine(OcultarCreditos());
    }

    IEnumerator OcultarCreditos()
    {
        transicionando = true;
        SetInteractable(pantallaCreditos, false);
        yield return StartCoroutine(FadeGroup(pantallaCreditos, 1f, 0f, 0.5f));
        yield return StartCoroutine(FadeGroup(pantallaMenu, 0f, 1f, 0.5f));
        SetInteractable(pantallaMenu, true);
        transicionando = false;
    }

    void OnSalir()
    {
        PlayClick();
        StartCoroutine(Salir());
    }

    IEnumerator Salir()
    {
        transicionando = true;
        SetInteractable(pantallaMenu, false);
        yield return StartCoroutine(FadeGroup(pantallaMenu, 1f, 0f, 0.6f));
        yield return StartCoroutine(FadeImage(pantallaNegra, 0f, 1f, 0.8f));
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void PlayClick() { if (sonidoClick != null) audioSource.PlayOneShot(sonidoClick); }
    void SetAlpha(CanvasGroup cg, float a) { if (cg) cg.alpha = a; }
    void SetInteractable(CanvasGroup cg, bool v) { if (!cg) return; cg.interactable = v; cg.blocksRaycasts = v; }
    void SetImageAlpha(Image img, float a) { if (!img) return; Color c = img.color; c.a = a; img.color = c; }

    IEnumerator FadeGroup(CanvasGroup cg, float from, float to, float dur)
    {
        if (!cg) yield break;
        float t = 0f; cg.alpha = from;
        while (t < dur) { t += Time.deltaTime; cg.alpha = Mathf.Lerp(from, to, t / dur); yield return null; }
        cg.alpha = to;
    }

    IEnumerator FadeImage(Image img, float from, float to, float dur)
    {
        if (!img) yield break;
        float t = 0f; SetImageAlpha(img, from);
        while (t < dur) { t += Time.deltaTime; SetImageAlpha(img, Mathf.Lerp(from, to, t / dur)); yield return null; }
        SetImageAlpha(img, to);
    }

    IEnumerator FadeAudio(float from, float to, float dur)
    {
        float t = 0f; audioSource.volume = from;
        while (t < dur) { t += Time.deltaTime; audioSource.volume = Mathf.Lerp(from, to, t / dur); yield return null; }
        audioSource.volume = to;
    }
}