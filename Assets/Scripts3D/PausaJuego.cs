using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.EventSystems;

// Menu de pausa local: Enter o Esc. Se muestra solo mientras hay una partida.
// No modifica los controles ni la apariencia del HUD del modo individual.
public class PausaJuego : MonoBehaviour
{
    [Header("Texto de pausa existente (opcional)")]
    public TMPro.TextMeshProUGUI textoPausa;
    [Header("Video del escenario")]
    public VideoPlayer videoEscenario;

    private SongSelect selector;
    private bool estaPausado;
    private bool videoEstabaReproduciendose;
    private GameObject menuPausa;
    private GameObject menuDerrota;
    private GameObject menuVictoria;
    private bool mostrandoDerrota;
    private bool mostrandoVictoria;
    private Text textoDerrota;
    private Text textoVictoria;
    private Canvas pausaCanvas;
    private Font fuente;

    void Start()
    {
        selector = FindFirstObjectByType<SongSelect>();
        fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        RestaurarTiempo();
        if (textoPausa != null) textoPausa.gameObject.SetActive(false);
        CrearMenu();
        menuPausa.SetActive(false);
        if (menuDerrota != null) menuDerrota.SetActive(false);
        if (menuVictoria != null) menuVictoria.SetActive(false);
    }

    void Update()
    {
        if (mostrandoDerrota || mostrandoVictoria) return; // No continuar desde resultados.
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)
            || Input.GetKeyDown(KeyCode.Escape))
        {
            if (estaPausado) Continuar();
            else if (selector != null && selector.session != null && selector.session.playing)
                Pausar();
        }
    }

    void RestaurarTiempo()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
    }

    void Pausar()
    {
        if (estaPausado || mostrandoDerrota || mostrandoVictoria) return;
        estaPausado = true;
        videoEstabaReproduciendose = videoEscenario != null && videoEscenario.isPlaying;
        if (videoEstabaReproduciendose) videoEscenario.Pause();
        AudioListener.pause = true;
        Time.timeScale = 0f;
        if (menuPausa != null) menuPausa.SetActive(true);
        // El texto antiguo se mantiene oculto para que no tape los botones.
        if (textoPausa != null) textoPausa.gameObject.SetActive(false);
    }

    public void Continuar()
    {
        if (mostrandoDerrota || mostrandoVictoria || !estaPausado) return;
        estaPausado = false;
        RestaurarTiempo();
        if (videoEstabaReproduciendose && videoEscenario != null && videoEscenario.isPaused)
            videoEscenario.Play();
        videoEstabaReproduciendose = false;
        if (menuPausa != null) menuPausa.SetActive(false);
    }

    // Aparece solamente cuando todos los jugadores disponibles quedaron eliminados.
    // El valor de rendimiento se calcula por separado para J1 y J2 en ScoreManager.
    public void MostrarDerrota(int numeroJugadores)
    {
        if (mostrandoDerrota || selector == null || selector.session == null || !selector.session.playing)
            return;
        mostrandoDerrota = true;
        estaPausado = false;
        if (menuPausa != null) menuPausa.SetActive(false);
        videoEstabaReproduciendose = videoEscenario != null && videoEscenario.isPlaying;
        if (videoEstabaReproduciendose) videoEscenario.Pause();
        AudioListener.pause = true;
        Time.timeScale = 0f;
        if (textoDerrota != null)
            textoDerrota.text = numeroJugadores == 1 ?
                "EL RITMO SE APAGÓ\n¡PERDISTE LA CANCIÓN!" :
                "LOS DOS JUGADORES QUEDARON FUERA\n¡FIN DE LA PARTIDA!";
        if (menuDerrota != null) menuDerrota.SetActive(true);
        if (textoPausa != null) textoPausa.gameObject.SetActive(false);
    }

    // Se muestra solo al finalizar el AudioClip. No es la pantalla de derrota.
    public void MostrarVictoria(int numeroJugadores)
    {
        if (mostrandoVictoria || mostrandoDerrota || selector == null ||
            selector.session == null || !selector.session.playing) return;
        mostrandoVictoria = true;
        estaPausado = false;
        if (menuPausa != null) menuPausa.SetActive(false);
        if (menuDerrota != null) menuDerrota.SetActive(false);
        if (videoEscenario != null && videoEscenario.isPlaying) videoEscenario.Pause();
        AudioListener.pause = true;
        Time.timeScale = 0f;
        if (textoVictoria != null)
        {
            ScoreManager puntuacion = ScoreManager.Instance;
            if (puntuacion != null && numeroJugadores == 2)
                textoVictoria.text = "¡CANCIÓN COMPLETADA!\n" +
                    "JUGADOR 1: " + puntuacion.Puntaje(0).ToString("N0") +
                    "   (" + puntuacion.Precision(0).ToString("0") + "%)\n" +
                    "JUGADOR 2: " + puntuacion.Puntaje(1).ToString("N0") +
                    "   (" + puntuacion.Precision(1).ToString("0") + "%)";
            else if (puntuacion != null)
                textoVictoria.text = "¡CANCIÓN COMPLETADA!\n" +
                    "PUNTAJE: " + puntuacion.Puntaje(0).ToString("N0") +
                    "\nPRECISIÓN: " + puntuacion.Precision(0).ToString("0") + "%";
            else textoVictoria.text = "¡CANCIÓN COMPLETADA!";
        }
        if (menuVictoria != null) menuVictoria.SetActive(true);
    }

    void CerrarVictoria()
    {
        mostrandoVictoria = false;
        if (menuVictoria != null) menuVictoria.SetActive(false);
        RestaurarTiempo();
    }

    void CerrarDerrota()
    {
        mostrandoDerrota = false;
        estaPausado = false;
        if (menuDerrota != null) menuDerrota.SetActive(false);
        videoEstabaReproduciendose = false;
        RestaurarTiempo();
    }

    public void Reintentar()
    {
        if (selector == null) return;
        if (mostrandoVictoria) CerrarVictoria();
        else CerrarDerrota();
        selector.ReintentarCancion();
    }

    public void SalirACanciones()
    {
        if (selector == null) return;
        if (mostrandoVictoria) CerrarVictoria();
        else if (mostrandoDerrota) CerrarDerrota();
        else Continuar();
        selector.VolverAlMenuDeCanciones();
    }

    public void SalirAlPrincipal()
    {
        if (selector == null) return;
        if (mostrandoVictoria) CerrarVictoria();
        else if (mostrandoDerrota) CerrarDerrota();
        else Continuar();
        selector.VolverAlMenuPrincipal();
    }

    RectTransform Anclar(GameObject g, Transform parent, Vector2 min, Vector2 max)
    {
        g.transform.SetParent(parent, false);
        RectTransform rect = g.GetComponent<RectTransform>();
        rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        rect.localScale = Vector3.one;
        return rect;
    }

    GameObject Rectangulo(string nombre, Transform parent, Color color, Vector2 min, Vector2 max)
    {
        GameObject g = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        Anclar(g, parent, min, max);
        Image imagen = g.GetComponent<Image>();
        imagen.color = color; imagen.raycastTarget = false;
        return g;
    }

    Text Texto(string texto, Transform parent, int size, Color color, Vector2 min, Vector2 max)
    {
        GameObject g = new GameObject(texto, typeof(RectTransform), typeof(Text));
        Anclar(g, parent, min, max);
        Text t = g.GetComponent<Text>();
        t.font = fuente; t.text = texto; t.fontSize = size; t.color = color;
        t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        t.resizeTextForBestFit = true; t.resizeTextMinSize = 18; t.resizeTextMaxSize = size;
        return t;
    }

    void Boton(string etiqueta, Color color, UnityEngine.Events.UnityAction accion, float y, GameObject destino = null)
    {
        GameObject g = Rectangulo(etiqueta, destino != null ? destino.transform : menuPausa.transform, color,
            new Vector2(.345f, y), new Vector2(.655f, y + .085f));
        g.GetComponent<Image>().raycastTarget = true;
        Button b = g.AddComponent<Button>();
        b.targetGraphic = g.GetComponent<Image>();
        var estado = b.colors;
        estado.highlightedColor = Color.Lerp(color, Color.white, .18f);
        estado.pressedColor = new Color(1f,.72f,.27f);
        b.colors = estado;
        b.onClick.AddListener(accion);
        Texto(etiqueta, g.transform, 29, Color.white, Vector2.zero, Vector2.one);
    }

    void CrearMenu()
    {
        GameObject root = new GameObject("Charango Hero - Menu de Pausa",typeof(RectTransform),
            typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        root.transform.SetParent(null,false);
        pausaCanvas = root.GetComponent<Canvas>();
        pausaCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        pausaCanvas.sortingOrder = 400;
        CanvasScaler scale = root.GetComponent<CanvasScaler>();
        scale.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scale.referenceResolution = new Vector2(1600,900);
        scale.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scale.matchWidthOrHeight = .5f;
        menuPausa = Rectangulo("Panel Pausa",root.transform,
            new Color(.015f,.027f,.055f,.91f),Vector2.zero,Vector2.one);
        // Panel de fondo captura los clicks para evitar jugar por accidente.
        menuPausa.GetComponent<Image>().raycastTarget = true;
        Rectangulo("Banda oro",menuPausa.transform,new Color(1f,.74f,.24f),
            new Vector2(.32f,.825f),new Vector2(.68f,.834f));
        Texto("CHARANGO HERO", menuPausa.transform,45,new Color(1f,.74f,.24f),
            new Vector2(.24f,.74f),new Vector2(.76f,.84f));
        Texto("PARTIDA EN PAUSA", menuPausa.transform,37,Color.white,
            new Vector2(.24f,.62f),new Vector2(.76f,.73f));
        Boton("CONTINUAR CANCIÓN",new Color(.16f,.40f,.47f),Continuar,.49f);
        Boton("VOLVER A CANCIONES",new Color(.29f,.30f,.43f),SalirACanciones,.37f);
        Boton("MENÚ PRINCIPAL",new Color(.52f,.24f,.25f),SalirAlPrincipal,.25f);
        Texto("ENTER / ESC PARA CONTINUAR", menuPausa.transform,22,
            new Color(.76f,.80f,.86f),new Vector2(.18f,.11f),new Vector2(.82f,.18f));

        // Pantalla independiente: no reutilizar CONTINUAR después de perder.
        menuDerrota = Rectangulo("Panel DERROTA",root.transform,
            new Color(.018f,.025f,.055f,.97f),Vector2.zero,Vector2.one);
        menuDerrota.GetComponent<Image>().raycastTarget = true;
        Rectangulo("Banda roja derrota", menuDerrota.transform,
            new Color(.95f,.22f,.25f),new Vector2(.25f,.84f),new Vector2(.75f,.85f));
        Texto("CHARANGO HERO", menuDerrota.transform,46,new Color(1f,.76f,.27f),
            new Vector2(.20f,.73f),new Vector2(.80f,.83f));
        textoDerrota = Texto("¡PERDISTE LA CANCIÓN!",menuDerrota.transform,37,Color.white,
            new Vector2(.18f,.56f),new Vector2(.82f,.73f));
        textoDerrota.fontStyle = FontStyle.Bold;
        Boton("REINTENTAR CANCIÓN",new Color(.16f,.43f,.39f),Reintentar,.43f,menuDerrota);
        Boton("VOLVER A CANCIONES",new Color(.29f,.30f,.43f),SalirACanciones,.31f,menuDerrota);
        Boton("MENÚ PRINCIPAL",new Color(.52f,.24f,.25f),SalirAlPrincipal,.19f,menuDerrota);
        Texto("FALLAR NOTAS BAJA EL RITMO · MANTENTE FUERA DEL ROJO",menuDerrota.transform,
            21,new Color(.76f,.80f,.86f),new Vector2(.1f,.065f),new Vector2(.9f,.13f));

        // Nuevo resultado de VICTORIA, independiente de derrota y pausa.
        menuVictoria = Rectangulo("Panel VICTORIA",root.transform,
            new Color(.012f,.043f,.070f,.97f),Vector2.zero,Vector2.one);
        menuVictoria.GetComponent<Image>().raycastTarget = true;
        Rectangulo("Franja de victoria turquesa", menuVictoria.transform,
            new Color(.15f,.89f,.77f),new Vector2(.24f,.84f),new Vector2(.76f,.85f));
        Texto("CHARANGO HERO",menuVictoria.transform,48,new Color(1f,.79f,.31f),
            new Vector2(.16f,.74f),new Vector2(.84f,.84f));
        textoVictoria = Texto("¡CANCIÓN COMPLETADA!",menuVictoria.transform,36,Color.white,
            new Vector2(.14f,.49f),new Vector2(.86f,.735f));
        textoVictoria.fontStyle = FontStyle.Bold;
        Boton("REINTENTAR CANCIÓN",new Color(.12f,.46f,.42f),Reintentar,.37f,menuVictoria);
        Boton("VOLVER A CANCIONES",new Color(.28f,.34f,.49f),SalirACanciones,.25f,menuVictoria);
        Boton("MENÚ PRINCIPAL",new Color(.50f,.27f,.26f),SalirAlPrincipal,.13f,menuVictoria);
        Texto("¡VIVE EL RITMO DE BOLIVIA!",menuVictoria.transform,22,
            new Color(.72f,.90f,.91f),new Vector2(.2f,.035f),new Vector2(.8f,.10f));
    }

    void OnDisable()
    {
        estaPausado = false;
        mostrandoDerrota = false;
        mostrandoVictoria = false;
        RestaurarTiempo();
        if (textoPausa != null) textoPausa.gameObject.SetActive(false);
        if (menuPausa != null) menuPausa.SetActive(false);
        if (menuDerrota != null) menuDerrota.SetActive(false);
        if (menuVictoria != null) menuVictoria.SetActive(false);
    }

    void OnDestroy()
    {
        RestaurarTiempo();
        if (pausaCanvas != null) Destroy(pausaCanvas.gameObject);
    }
}
