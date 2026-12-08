using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

// Vista previa segura, con archivos WAV ligeros para que ESCUCHAR responda
// sin tener que decodificar los varios minutos de song.ogg.
public class VistaPreviaCanciones : MonoBehaviour
{
    SongSelect selector;
    AudioSource reproductor;
    AudioClip clip;
    Coroutine carga;
    string rutaActual;
    public string ultimoError = "";
    public string Estado { get; private set; } = "";
    [Range(0f,1f)] public float volumen = 0.92f;

    void Awake()
    {
        selector = GetComponent<SongSelect>();
        reproductor = gameObject.AddComponent<AudioSource>();
        reproductor.playOnAwake = false;
        reproductor.loop = false;
        reproductor.spatialBlend = 0f;
        reproductor.volume = volumen;
        reproductor.ignoreListenerPause = true;
        reproductor.bypassEffects = true;
    }

    public bool Reproduciendo(string rutaChart)
    {
        return !string.IsNullOrEmpty(rutaActual) &&
            string.Equals(rutaActual, rutaChart, StringComparison.OrdinalIgnoreCase) &&
            (carga != null || (reproductor != null && reproductor.isPlaying));
    }

    public bool Alternar(FileInfo chart)
    {
        if (chart == null || (selector != null && selector.session != null && selector.session.playing)) return false;
        if (Reproduciendo(chart.FullName)) { Detener(); return false; }
        Seleccionar(chart);
        return Reproduciendo(chart.FullName);
    }

    public void Seleccionar(FileInfo chart)
    {
        if (chart == null || (selector != null && selector.session != null && selector.session.playing)) return;
        string archivo = Path.Combine(chart.DirectoryName, "preview.wav");
        AudioType tipo = AudioType.WAV;
        if (!File.Exists(archivo)) { archivo = Path.Combine(chart.DirectoryName, "preview.ogg"); tipo = AudioType.OGGVORBIS; }
        if (!File.Exists(archivo)) { archivo = Path.Combine(chart.DirectoryName, "song.ogg"); tipo = AudioType.OGGVORBIS; }
        Detener();
        ultimoError = "";
        if (!File.Exists(archivo))
        {
            ultimoError = "Falta audio para vista previa: " + chart.DirectoryName;
            Estado = "No se encuentra la muestra";
            Debug.LogWarning(ultimoError);
            return;
        }
        rutaActual = chart.FullName;
        Estado = "Cargando vista previa...";
        carga = StartCoroutine(Cargar(archivo, chart.FullName, tipo));
    }

    IEnumerator Cargar(string ruta, string identificador, AudioType tipo)
    {
        string uri = new Uri(Path.GetFullPath(ruta)).AbsoluteUri;
        using (UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(uri,tipo))
        {
            DownloadHandlerAudioClip handler = req.downloadHandler as DownloadHandlerAudioClip;
            if (handler != null) handler.streamAudio = false;
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
            {
                ultimoError = req.error + " | " + ruta;
                Estado = "No se pudo reproducir";
                Debug.LogError("Charango Hero, ESCUCHAR: " + ultimoError);
                rutaActual = null;
                carga = null;
                yield break;
            }
            if (rutaActual != identificador || (selector != null && selector.session != null && selector.session.playing))
            {
                carga = null;
                yield break;
            }
            AudioClip nuevo = DownloadHandlerAudioClip.GetContent(req);
            if (nuevo == null || nuevo.length < 0.5f)
            {
                Estado = "Muestra vacia";
                rutaActual = null;
                carga = null;
                yield break;
            }
            clip = nuevo;
            reproductor.Stop();
            reproductor.clip = nuevo;
            reproductor.mute = false;
            reproductor.volume = volumen;
            reproductor.time = Path.GetFileName(ruta).Equals("song.ogg",StringComparison.OrdinalIgnoreCase)
                ? Mathf.Min(28f,Mathf.Max(0f,nuevo.length - 14f)) : 0f;
            // Al volver de la pausa, reactivar el sonido en el menu.
            if (selector == null || selector.session == null || !selector.session.playing)
                AudioListener.pause = false;
            reproductor.Play();
            Estado = "Escuchando muestra";
            Debug.Log("Charango Hero vista previa: " + ruta);
        }
        carga = null;
    }

    public void AlPasarCursor(FileInfo chart)
    {
        // No iniciar descargas al desplazar una lista de muchas canciones.
        // El usuario pulsa el boton ESCUCHAR o la nota musical explicitamente.
    }
    public void CancelarHover() { }

    void Update()
    {
        if (selector != null && selector.session != null && selector.session.playing)
        { Detener(); return; }
        if (clip != null && carga == null && !reproductor.isPlaying && rutaActual != null) Detener();
    }

    public void Detener()
    {
        if (carga != null) { StopCoroutine(carga); carga = null; }
        rutaActual = null;
        if (reproductor != null) { reproductor.Stop(); reproductor.clip = null; }
        if (clip != null) { Destroy(clip); clip = null; }
        Estado = "";
    }
    void OnDisable() { Detener(); }
    void OnDestroy() { Detener(); }
}
