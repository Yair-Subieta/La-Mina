using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;
using UnityEngine.UI;

public class MenuPausa : MonoBehaviour
{
    [Header("Panel de Pausa")]
    public CanvasGroup panelPausa;
    public Image pantallaNegra;

    [Header("Botones")]
    public Button btnReanudar;
    public Button btnReiniciar;
    public Button btnVolverMenu;
    public Button btnSalir;

    [Header("Textos")]
    public TextMeshProUGUI textoTituloPausa;
    public TextMeshProUGUI textoControles;

    [Header("Audio")]
    public AudioClip sonidoAbrir;
    public AudioClip sonidoCerrar;
    public AudioClip sonidoClick;

    [Header("Config")]
    public string escenaMenu = "Menu_Scene";

    private AudioSource audioSource;
    private bool pausado = false;
    private bool transicionando = false;

    readonly string CONTROLES =
        "<color=#888888>MOVIMIENTO</color>      W A S D\n" +
        "<color=#888888>CORRER</color>          Shift\n" +
        "<color=#888888>AGACHARSE</color>       Ctrl\n" +
        "<color=#888888>SALTAR</color>          Espacio\n" +
        "<color=#888888>INTERACTUAR</color>     E\n" +
        "<color=#888888>SOLTAR OFRENDA</color>  G\n" +
        "<color=#888888>LINTERNA</color>        F\n" +
        "<color=#888888>PAUSA</color>           Esc";

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();

        SetAlpha(panelPausa, 0f);
        SetInteractable(panelPausa, false);
        if (pantallaNegra != null) SetImageAlpha(pantallaNegra, 0f);

        if (textoControles != null) textoControles.text = CONTROLES;
        if (textoTituloPausa != null) textoTituloPausa.text = "— PAUSADO —";

        if (btnReanudar != null)   btnReanudar.onClick.AddListener(OnReanudar);
        if (btnReiniciar != null)  btnReiniciar.onClick.AddListener(OnReiniciar);
        if (btnVolverMenu != null) btnVolverMenu.onClick.AddListener(OnVolverMenu);
        if (btnSalir != null)      btnSalir.onClick.AddListener(OnSalir);
    }

    void Update()
    {
        if (transicionando) return;
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (pausado) OnReanudar();
            else Pausar();
        }
    }

    void Pausar()
    {
        pausado = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (sonidoAbrir != null) audioSource.PlayOneShot(sonidoAbrir);
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        transicionando = true;
        float t = 0f;
        while (t < 0.25f)
        {
            t += Time.unscaledDeltaTime;
            float p = t / 0.25f;
            if (panelPausa) panelPausa.alpha = p;
            if (pantallaNegra) SetImageAlpha(pantallaNegra, p * 0.7f);
            yield return null;
        }
        if (panelPausa) panelPausa.alpha = 1f;
        if (pantallaNegra) SetImageAlpha(pantallaNegra, 0.7f);
        SetInteractable(panelPausa, true);
        transicionando = false;
    }

    void OnReanudar()
    {
        if (transicionando) return;
        PlayClick(sonidoCerrar ?? sonidoClick);
        StartCoroutine(FadeOut(() =>
        {
            pausado = false;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }));
    }

    IEnumerator FadeOut(System.Action onComplete)
    {
        transicionando = true;
        SetInteractable(panelPausa, false);
        float t = 0f;
        while (t < 0.2f)
        {
            t += Time.unscaledDeltaTime;
            float p = 1f - (t / 0.2f);
            if (panelPausa) panelPausa.alpha = p;
            if (pantallaNegra) SetImageAlpha(pantallaNegra, 0.7f * p);
            yield return null;
        }
        if (panelPausa) panelPausa.alpha = 0f;
        if (pantallaNegra) SetImageAlpha(pantallaNegra, 0f);
        onComplete?.Invoke();
        transicionando = false;
    }

    void OnReiniciar()
    {
        if (transicionando) return;
        PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnVolverMenu()
    {
        if (transicionando) return;
        PlayClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }

    void OnSalir()
    {
        PlayClick();
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void PlayClick(AudioClip clip = null)
    {
        AudioClip c = clip ?? sonidoClick;
        if (c != null) audioSource.PlayOneShot(c);
    }

    void SetAlpha(CanvasGroup cg, float a) { if (cg) cg.alpha = a; }
    void SetInteractable(CanvasGroup cg, bool v)
    {
        if (!cg) return;
        cg.interactable = v;
        cg.blocksRaycasts = v;
    }
    void SetImageAlpha(Image img, float a)
    {
        if (!img) return;
        Color c = img.color; c.a = a; img.color = c;
    }
}