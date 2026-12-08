using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Session : MonoBehaviour
{
	public Song song;
	public Player playerPrefab;
	public Player[] players;
	public SessionRenderer sessionRenderer;
	public Smoothing smoothing;
	public NoteRenderer noteRenderer;
	public bool playing = false;
    // Distingue el fin real del audio de la pausa y del inicio de la carga.
    private bool audioInicioCorrecto;
    private bool victoriaNotificada;
	public float speed; //meter per second
	public GameObject[] prefabs;
	public GameObject[] barPrefabs;
	public int frameIndex = 0;
	public int syncIndex = 0;
	public float boardLength = 10; //meters
	//public NoteInstance[] noteInstancePool;
	private AudioSource guitarSource, rhythmSource, songSource;
	public float time, previousTime;
	public double visualOffset;
	public double tick = 0;
	public double smoothTick = 0;
	public double starPowerDuration = 0;
	public double bpm, smoothBpm;
	public float RenderingFadeDistance = 3;
	public float RenderingFadeAmount = 1;

	public class PlayerInfo
	{
		public PlayerInfo(Song.Difficulty _difficulty)
		{
			difficulty = _difficulty;
		}
		public Song.Difficulty difficulty;
	}

	public void Initialize(Song _song, PlayerInfo[] _playerInfos)
	{
		Debug.Log("initializing ");
		song = _song;
		guitarSource = gameObject.AddComponent<AudioSource>();
		rhythmSource = gameObject.AddComponent<AudioSource>();
		songSource = gameObject.AddComponent<AudioSource>();
		guitarSource.playOnAwake = rhythmSource.playOnAwake = songSource.playOnAwake = false;
		guitarSource.clip = song.audio.guitar;
		rhythmSource.clip = song.audio.rhythm;
		songSource.clip = song.audio.song;
		Shader.SetGlobalFloat("_GH_Distance", RenderingFadeDistance);
		Shader.SetGlobalFloat("_GH_Fade", RenderingFadeAmount);
		smoothing = new Smoothing(visualOffset);
		List<RenderTexture> outputs = new List<RenderTexture>();

		players = new Player[_playerInfos.Length];
		for (int i = 0; i < _playerInfos.Length; ++i)
		{
			players[i] = Instantiate(playerPrefab.gameObject).GetComponent<Player>();
			players[i].transform.SetParent(transform);
			players[i].gameObject.SetActive(true);
		}
		XInput.SetActivePlayerCount(_playerInfos.Length);

		for (int i = 0; i < players.Length; ++i)
		{
			Player.Pool pool = new Player.Pool();
			pool.barSize = 64;
			pool.noteInstanceSize = 1024;
			pool.noteSize = 256;
			Player.PoolIndex poolIndex = new Player.PoolIndex();

			pool.noteInstance = new Player.NoteInstance[pool.noteInstanceSize];
			for (int j = 0; j < pool.noteInstanceSize; ++j)
			{
				pool.noteInstance[j] = new Player.NoteInstance();
			}

			pool.note = new NoteModel[prefabs.Length][];
			for (int j = 0; j < prefabs.Length; ++j)
			{
				pool.note[j] = players[i].MakePool(pool.noteSize, prefabs[j]);
			}

			pool.bar = new BarInstance[pool.barSize];
			poolIndex.bar = poolIndex.note = poolIndex.noteInstance = 0;
			poolIndex.noteModel = new int[prefabs.Length];

			GameObject barPoolParent = new GameObject("BarPool");
			barPoolParent.transform.SetParent(players[i].transform);
			for (int j = 0; j < pool.barSize; ++j)
			{
				//Debug.Log(j + " - "+ pool.bar.Length);
				pool.bar[j] = Instantiate(barPrefabs[j % 2]).GetComponent<BarInstance>();
				pool.bar[j].transform.SetParent(barPoolParent.transform);
				pool.bar[j].gameObject.SetActive(false);
			}

			players[i].activeNotes = new List<Player.NoteInstance>();
			players[i].willRemove = new List<Player.NoteInstance>();
			players[i].activeBars = new List<BarInstance>();
			players[i].willRemoveBars = new List<BarInstance>();

			RenderTexture output = players[i].Initialize(i,song,_playerInfos[i].difficulty, new Vector2(1024,1024),pool, poolIndex, song.data.info.resolution, speed);
            // Tanto 1P como 2P: no pintar barras negras opacas alrededor
            // del carril. Las zonas sin notas dejan ver el escenario 3D.
            Camera camaraDeNotas = players[i].cam.GetComponent<Camera>();
            camaraDeNotas.clearFlags = CameraClearFlags.SolidColor;
            camaraDeNotas.backgroundColor = new Color(0f, 0f, 0f, 0f);
			outputs.Add(output);
		}
		sessionRenderer.Initialize(outputs.ToArray());
		System.GC.Collect();
		//GcControl.GC_disable();

	}

	// Detiene inmediatamente el audio al salir desde el menu de pausa.
	public void DetenerReproduccion()
	{
		playing = false;
		if (guitarSource != null) guitarSource.Stop();
		if (rhythmSource != null) rhythmSource.Stop();
		if (songSource != null) songSource.Stop();
	}

	public void EndSession()
	{
		song = null;
		smoothing = null;
		playing = false;
        audioInicioCorrecto = false;
        victoriaNotificada = false;
		foreach (Transform child in transform)
		{
			if (child.name.ToLower().Contains("pool"))
			{
				Destroy(child.gameObject);
			}
		}
		frameIndex = 0;
		//noteInstancePool = null;
		if (guitarSource != null && guitarSource.clip != null) Destroy(guitarSource.clip);
		if (rhythmSource != null && rhythmSource.clip != null) Destroy(rhythmSource.clip);
		if (songSource != null && songSource.clip != null) Destroy(songSource.clip);
		Destroy(guitarSource);
		Destroy(rhythmSource);
		Destroy(songSource);
		guitarSource = rhythmSource = songSource = null;
		time = previousTime = 0;
		tick = 0;
		smoothTick = 0;
		starPowerDuration = 0;
		bpm = smoothBpm = 0;
		syncIndex = 0;
		for (int i = 0; i < players.Length; ++i)
		{
			players[i].Dispose();
		}
		System.GC.Collect();
	}

	public void StartPlaying()
	{
		for (int i = 0; i < players.Length; ++i)
		{
			players[i].cam.gameObject.SetActive(true);
		}
        audioInicioCorrecto = false;
        victoriaNotificada = false;
		playing = true;
	}

	
	void Update()
	{
        if (!playing || victoriaNotificada || Time.timeScale <= 0f) return;
        if (songSource != null && songSource.isPlaying)
		{
			//first get input for this frame
			for (int i = 0; i < players.Length; ++i)
			{
                if (ScoreManager.Instance == null || !ScoreManager.Instance.EstaEliminado(i))
                    players[i].GetInput();
			}
			frameIndex++;
            // El reloj del audio (muestras PCM) evita desfases de fotogramas.
            // Algunas plataformas solo ofrecen time durante la preparación.
            double tiempoAudio = songSource.clip != null && songSource.clip.frequency > 0 && songSource.timeSamples > 0
                ? (double)songSource.timeSamples / songSource.clip.frequency : songSource.time;
            time = (float)(tiempoAudio * 1000.0);
            float millisecondsPassed = time - previousTime;
			if (rhythmSource.clip != null && rhythmSource.clip.loadState == AudioDataLoadState.Loaded) rhythmSource.time = songSource.time;
			if (guitarSource.clip != null && guitarSource.clip.loadState == AudioDataLoadState.Loaded) guitarSource.time = songSource.time;

            SyncDirectoAlAudio(tiempoAudio);
            smoothBpm = smoothing.SmoothBPM(bpm);
            // Usar el mismo reloj para visualizar y evaluar pulsaciones.
            // El suavizado previo agregaba una pequeña latencia innecesaria.
            smoothTick = tick + visualOffset * 0.001d * bpm / 60d * song.data.info.resolution;
            audioInicioCorrecto = true;
			bool playGuitarMusic = false;
			for (int i = 0; i < players.Length; ++i)
			{
                // Un jugador eliminado deja de generar nuevas notas y no interfiere
                // con el otro. La camara y pista permanecen visibles.
                if (ScoreManager.Instance != null && ScoreManager.Instance.EstaEliminado(i))
                    continue;
				players[i].SpawnObjects(tick, beatsPerSecond);
				players[i].UpdateObjects(smoothTick, noteRenderer, frameIndex);
				players[i].CreateBar(tick);
				players[i].UpdateActiveBars(smoothTick);
                if (ScoreManager.Instance == null || !ScoreManager.Instance.EstaEliminado(i))
                    players[i].RegisterAndRemove(smoothTick);
                playGuitarMusic |= players[i].lastNoteHit;
			}
			guitarSource.volume = playGuitarMusic ? 1 : 0;

			previousTime = time;
		}
		else
		{
            // Unity devuelve isPlaying=false al acabar la canción. Antes el
            // Update la iniciaba otra vez sin mostrar los resultados.
            if (audioInicioCorrecto && songSource != null && songSource.clip != null
                && previousTime >= (songSource.clip.length - 0.65f) * 1000f)
            {
                victoriaNotificada = true;
                PausaJuego pausa = FindFirstObjectByType<PausaJuego>();
                if (pausa != null) pausa.MostrarVictoria(players != null ? players.Length : 1);
                else Debug.Log("Charango Hero: canción completada.");
                return;
            }
            if (!audioInicioCorrecto && songSource != null && songSource.clip != null)
            {
                if (guitarSource != null && guitarSource.clip != null) guitarSource.Play();
                if (rhythmSource != null && rhythmSource.clip != null) rhythmSource.Play();
                songSource.Play();
            }
		}
	}

	private double beatsPerSecond, secondsPassed, beatsPassed, ticksPassed;

    private void SyncDirectoAlAudio(double segundosReales)
    {
        // Convertir un tiempo ABSOLUTO de la canción a ticks de notas.
        // Soporta mapas de tempo, no depende de Time.deltaTime ni acumula errores.
        double segundos = System.Math.Max(0d, segundosReales);
        double t = 0d;
        double ticksAnteriores = 0d;
        double tempo = 120d;
        double res = song.data.info.resolution;
        for (int i = 0; i < song.data.syncTrack.Count; ++i)
        {
            Song.SyncTrack evento = song.data.syncTrack[i];
            if (evento.command != "B") continue;
            double nuevoTick = evento.timestamp;
            if (nuevoTick < ticksAnteriores) continue;
            double segundosNuevoTempo = t + ((nuevoTick - ticksAnteriores) / res) * (60d / tempo);
            if (segundos < segundosNuevoTempo) break;
            t = segundosNuevoTempo;
            ticksAnteriores = nuevoTick;
            tempo = System.Math.Max(1d, evento.value * .001d);
        }
        bpm = tempo;
        beatsPerSecond = bpm / 60d;
        tick = ticksAnteriores + (segundos - t) * beatsPerSecond * res;
    }

	public float TickDistanceToMeters(float tickDistance)
	{
		if (song == null) return 0;
		return (tickDistance / song.data.info.resolution) * speed;
	}
	public float MetersToTickDistance(float meters)
	{
		if (song == null) return 0;
		return (meters / speed * song.data.info.resolution);
	}
}
