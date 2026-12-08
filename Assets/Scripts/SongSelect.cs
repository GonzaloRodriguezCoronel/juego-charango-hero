
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using System.IO;

public class SongSelect : MonoBehaviour
{
    public Session session;
    public List<SongScanning.SongInfo> songs;
    public SongBlock songblockPrefab;
    public GameObject selectScreen;
    public RawImage fade;

    [Header("Video del escenario")]
    public VideoPlayer videoEscenario;
    [Header("Pantalla del concierto")]
    public bool mostrarLogoEnPantalla = true; // El vídeo original sigue en Assets.
    private Material materialLogoTemporal;
    private FestivalMultijugadorUI festivalUI;
    private FileInfo ultimaCancionCargada;
    public int cantidadJugadores = 1;
    // NORMAL: ataques acentuados (~2 pulsaciones/s). FÁCIL: menos pulsaciones.
    public Song.Difficulty dificultad = Song.Difficulty.Expert;

    public void Awake()
    {
        songs = SongScanning.allSongs;
        if (songs == null || songs.Count == 0)
            songs = RefrescarCanciones();
        gameObject.AddComponent<VistaPreviaCanciones>();
        gameObject.AddComponent<FestivalEscenarioFX>();
        gameObject.AddComponent<FestivalEscenarioExtra>();
        gameObject.AddComponent<FestivalPublicoAndino>();
        festivalUI = gameObject.AddComponent<FestivalMultijugadorUI>();
        festivalUI.Configurar(this);
        // Fondo de escenario 3D para pantalla dividida; se apaga en modo individual.
        gameObject.AddComponent<FondoEscenarioDosJugadores>().selector = this;
        // Recuperar los musicos y tapetes de fiesta en el escenario de la escena original.
        EscenarioMusicosAndinos.InstalarSiFalta();

        // Evitar que el video comience al iniciar Unity
        if (videoEscenario != null)
        {
            videoEscenario.playOnAwake = false;
            videoEscenario.Stop();
        }
        PrepararLogoEscenario();

        fade.raycastTarget = false;
        fade.color = new Color(0, 0, 0, 1);
        StartCoroutine(FadeOutStart());

        selectScreen.SetActive(true);

        // El nuevo selector crea tarjetas propias; no duplicar botones antiguos.
        for (int i = 0; i < 0; ++i)
        {
            SongBlock newBlock = Instantiate(
                songblockPrefab.gameObject
            ).GetComponent<SongBlock>();

            newBlock.transform.SetParent(
                songblockPrefab.transform.parent
            );

            newBlock.transform.localPosition = Vector3.zero;
            newBlock.transform.localScale = Vector3.one;

            newBlock.text.text = songs[i].displayArtist;
            newBlock.fileInfo = songs[i].fileInfo;
        }

        festivalUI.MostrarInicio(songs);

        if (songs.Count == 0)
        {
            songblockPrefab.gameObject.SetActive(false);
            songblockPrefab.text.text = "No Songs found";
            songblockPrefab.GetComponent<Button>().enabled = false;
        }
        else
        {
            songblockPrefab.gameObject.SetActive(false);
        }
    }

    // Permite abrir Game.unity directamente desde el editor, sin pasar por SongScanning.
    // Nunca busca en Library o PackageCache para evitar bloqueos y listas equivocadas.
    public List<SongScanning.SongInfo> RefrescarCanciones()
    {
        var encontradas = new List<SongScanning.SongInfo>();
        var carpetas = new List<string>();
        try
        {
            string proyecto = Directory.GetParent(Application.dataPath).FullName;
            carpetas.Add(Path.Combine(proyecto, "Place Songs Here"));
            carpetas.Add(Path.Combine(proyecto, "Songs"));
            carpetas.Add(Path.Combine(Application.streamingAssetsPath, "Songs"));
            // En compilaciones Windows tambien permite canciones junto al ejecutable.
            if (!Application.isEditor)
            {
                string arriba = Directory.GetParent(proyecto) != null ? Directory.GetParent(proyecto).FullName : proyecto;
                carpetas.Add(Path.Combine(arriba, "Place Songs Here"));
            }
        }
        catch (System.Exception ex) { Debug.LogWarning("Carpeta de canciones: " + ex.Message); }

        var procesadas = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        foreach (string carpeta in carpetas)
        {
            if (!Directory.Exists(carpeta)) continue;
            try
            {
                foreach (string ini in Directory.GetFiles(carpeta, "song.ini", SearchOption.AllDirectories))
                {
                    string dir = Path.GetDirectoryName(ini);
                    if (!procesadas.Add(dir)) continue;
                    string chart = Path.Combine(dir, "notes.chart");
                    if (!File.Exists(chart)) continue;
                    string artista = "", nombre = "";
                    foreach (string line in File.ReadAllLines(ini))
                    {
                        int pos=line.IndexOf('='); if(pos<0) continue;
                        string key=line.Substring(0,pos).Trim().ToLowerInvariant();
                        string val=line.Substring(pos+1).Trim().Trim('\"');
                        if(key=="artist") artista=val;
                        if(key=="name") nombre=val;
                    }
                    if (string.IsNullOrEmpty(artista)) artista="Artista desconocido";
                    if (string.IsNullOrEmpty(nombre)) nombre=new DirectoryInfo(dir).Name;
                    encontradas.Add(new SongScanning.SongInfo {
                        fileInfo=new FileInfo(chart), artist=artista,name=nombre,
                        displayArtist=artista+" - "+nombre,displayName=nombre+" - "+artista
                    });
                }
            }
            catch(System.Exception ex) { Debug.LogWarning("No pude leer canciones de "+carpeta+": "+ex.Message); }
        }
        encontradas.Sort((a,b)=>string.Compare(a.displayArtist,b.displayArtist,System.StringComparison.OrdinalIgnoreCase));
        songs=encontradas;
        SongScanning.allSongs=encontradas;
        Debug.Log("Charango Hero: canciones encontradas = "+encontradas.Count);
        return encontradas;
    }

    void PrepararLogoEscenario()
    {
        if (!mostrarLogoEnPantalla || videoEscenario == null) return;
        var logo = Resources.Load<Texture2D>("LogoCharangoHero");
        var pantalla = videoEscenario.GetComponent<Renderer>();
        if (logo == null || pantalla == null)
        {
            Debug.LogWarning("Logo de concierto o pantalla no encontrado: se conserva el escenario.");
            return;
        }
        videoEscenario.Stop();
        videoEscenario.enabled = false; // Solo mientras esté seleccionada la opción de logo.
        Shader shader = Shader.Find("Unlit/Texture");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Standard");
        materialLogoTemporal = new Material(shader);
        materialLogoTemporal.mainTexture = logo;
        if (materialLogoTemporal.HasProperty("_BaseMap"))
            materialLogoTemporal.SetTexture("_BaseMap", logo);
        pantalla.material = materialLogoTemporal;
    }

    void OnDestroy()
    {
        if (materialLogoTemporal != null) Destroy(materialLogoTemporal);
    }

    private IEnumerator FadeOutStart()
    {
        while (fade.color.a > 0)
        {
            yield return null;

            fade.color -= new Color(
                0,
                0,
                0,
                Time.deltaTime
            );
        }

        fade.gameObject.SetActive(false);
    }

    // Esc y Enter los administra PausaJuego: nunca se abandona la canción
    // de golpe ni se omite el menu de pausa.
    public void VolverAlMenuPrincipal()
    {
        SalirDeLaPartida(true);
    }

    public void VolverAlMenuDeCanciones()
    {
        SalirDeLaPartida(false);
    }

    bool saliendo = false;
    void SalirDeLaPartida(bool inicio)
    {
        if (saliendo || session == null || session.song == null) return;
        saliendo = true;
        session.DetenerReproduccion();
        StartCoroutine(EndingSong(inicio));
    }

    // Reintento desde la pantalla de derrota: libera la sesion anterior,
    // conserva la seleccion 1P/2P y vuelve a cargar audio y notas.
    public void ReintentarCancion()
    {
        if (ultimaCancionCargada == null || !ultimaCancionCargada.Exists)
        {
            VolverAlMenuDeCanciones();
            return;
        }
        if (!saliendo && session != null && session.playing)
            StartCoroutine(ReiniciandoTrasDerrota());
    }

    private IEnumerator ReiniciandoTrasDerrota()
    {
        saliendo = true;
        session.DetenerReproduccion();
        if (videoEscenario != null) videoEscenario.Stop();
        session.EndSession();
        selectScreen.SetActive(true);
        // Unity destruye los objetos de la sesion al final del fotograma.
        yield return null;
        saliendo = false;
        LoadSong(ultimaCancionCargada);
    }

    public void LoadSong(FileInfo chartFile)
    {
        if (session.playing) return;
        ultimaCancionCargada = chartFile;
        if (festivalUI != null) festivalUI.Ocultar();
        StartCoroutine(StartingSong(chartFile));
    }

    private IEnumerator StartingSong(FileInfo chartFile)
    {
        Debug.Log("Loading " + chartFile.FullName);

        Song song = null;

        SongLoader.Instance.Load(
            chartFile.FullName,
            delegate (Song _song)
            {
                song = _song;
            }
        );

        // Iniciar transición de pantalla
        fade.color = new Color(0, 0, 0, 0);
        fade.gameObject.SetActive(true);

        while (fade.color.a < 1)
        {
            fade.color += new Color(
                0,
                0,
                0,
                Time.deltaTime
            );

            yield return null;
        }

        while (song == null)
        {
            yield return null;
        }

        Debug.Log("Loading audio");

        bool prepared = false;

        SongLoader.Instance.PrepareAudio(
            song,
            delegate ()
            {
                prepared = true;
            }
        );

        while (!prepared)
        {
            yield return null;
        }

        Session.PlayerInfo[] players = new Session.PlayerInfo[]
        {
            new Session.PlayerInfo(dificultad)
        };
        if (cantidadJugadores == 2)
            players = new Session.PlayerInfo[] { new Session.PlayerInfo(dificultad), new Session.PlayerInfo(dificultad) };
        if (ScoreManager.Instance != null) ScoreManager.Instance.ReiniciarPartida();

        // Preparar la sesión
        session.Initialize(song, players);

        // Ocultar selección de canciones
        selectScreen.SetActive(false);

        Debug.Log("Ready to play");

        // Quitar pantalla negra
        while (fade.color.a > 0)
        {
            fade.color -= new Color(
                0,
                0,
                0,
                Time.deltaTime
            );

            yield return null;
        }

        fade.gameObject.SetActive(false);

        System.GC.Collect();

        // Iniciar la canción
        session.StartPlaying();

        // En esta versión se muestra el logo. Se conserva el VideoPlayer/MP4
        // para que el usuario pueda reactivarlo desmarcando la opción.
        if (videoEscenario != null && !mostrarLogoEnPantalla)
        {
            videoEscenario.enabled = true;
            videoEscenario.Stop();
            videoEscenario.Play();
        }
    }

    private IEnumerator EndingSong(bool volverAlInicio)
    {
        // Iniciar transición de salida
        fade.color = new Color(0, 0, 0, 0);
        fade.gameObject.SetActive(true);

        while (fade.color.a < 1)
        {
            fade.color += new Color(
                0,
                0,
                0,
                Time.deltaTime
            );

            yield return null;
        }

        // Detener el video
        if (videoEscenario != null)
        {
            videoEscenario.Stop();

            Debug.Log("Video del escenario detenido");
        }

        // Finalizar la partida
        session.EndSession();

        // Volver a selección de canciones
        selectScreen.SetActive(true);
        if (festivalUI != null)
        {
            if (volverAlInicio) festivalUI.MostrarInicio(songs);
            else festivalUI.MostrarCanciones();
        }
        saliendo = false;

        while (fade.color.a > 0)
        {
            fade.color -= new Color(
                0,
                0,
                0,
                Time.deltaTime
            );

            yield return null;
        }

        fade.gameObject.SetActive(false);
    }
}
