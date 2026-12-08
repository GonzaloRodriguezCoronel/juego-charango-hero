using System.Collections;

using System.Collections.Generic;

using UnityEngine;

public class Player : MonoBehaviour

{

    public int playerNumber;

    public PlayerInput playerInput;

    public int layerMask;

    public Song.Difficulty difficulty;

    public NoteCounter noteCounter;

    public RenderTexture output;

    public Song song;

    public List<Song.Note> notes;

    public Transform cam, board;

    public PoolIndex index;

    public Pool pool;

    public List<NoteInstance> activeNotes, willRemove;

    public List<BarInstance> activeBars, willRemoveBars;

    public Line nextLine;

    public Animation2D[] flame;

    public GameObject[] fredHighlight;

    public uint resolution;

    public float speed;

    public uint nextBar;

    public bool lastNoteHit = true; //mute guitar track?


    [Header("Energia Andina - Lineas largas")]
    public Material materialLineaAzul;

    [System.Serializable]

    public class Pool

    {

        public int noteSize;

        public int barSize;

        public int noteInstanceSize;

        public NoteModel[][] note;

        public NoteInstance[] noteInstance;

        public BarInstance[] bar;

    }

    [System.Serializable]

    public class PoolIndex

    {

        public int note;

        public int[] noteModel;

        public int bar;

        public int noteInstance;

    }

    [System.Serializable]

    public class NoteInstance

    {

        public void Update(NoteModel _noteModel, uint _timestamp, uint _fred, uint _duration, bool _star, bool _hammeron)

        {

            noteModel = _noteModel;

            timestamp = _timestamp;

            fred = _fred;

            duration = _duration;

            star = _star;

            hammeron = _hammeron;
            // El pool recicla NoteInstance: limpiar el estado del sostenido.
            sustainIniciado = false;
            ultimoTickSustain = _timestamp;
            puntosTickAcumulados = 0d;

        }

        public NoteModel noteModel;

        public uint timestamp;

        public bool seen, star, hammeron;

        public uint fred;

        public uint duration;
        // La cabeza ya fue acertada y el jugador debe mantener la tecla.
        public bool sustainIniciado;
        public double ultimoTickSustain;
        public double puntosTickAcumulados;

    }

    [System.Serializable]

    public class Line

    {

        public bool available;

        public int number;

        public int lowestFred;

        public double timestamp;

        public bool[] fred;

        public List<NoteInstance> note;

        public bool strumPressed, succes, fail,  isHammerOn;

        public void Clear()

        {

            available = succes = fail = isHammerOn = strumPressed = false;

            timestamp = 0;

            lowestFred = 4;

            note.Clear();

            for (int i = 0; i < fred.Length; ++i)

            {

                fred[i] = false;

            }

        }

    }

    public RenderTexture Initialize(int _playerNumber,Song _song, Song.Difficulty _difficulty,Vector2 _output, Pool _pool, PoolIndex _poolIndex, uint _resolution, float _speed)

    {

        playerNumber = _playerNumber;

        layerMask= 1 << (10 + playerNumber);

        song = _song;

        switch (_difficulty)

        {

            case Song.Difficulty.Easy:

                notes = song.data.notes.easy;

                break;

            case Song.Difficulty.Medium:

                notes = song.data.notes.medium;

                break;

            case Song.Difficulty.Hard:

                notes = song.data.notes.hard;

                break;

            case Song.Difficulty.Expert:

                notes = song.data.notes.expert;

                break;

        }

        pool = _pool;

        index = new PoolIndex();

        resolution = _resolution;

        nextBar = resolution;

        speed = _speed;

        index = _poolIndex;

        lastNoteHit = true;

        activeNotes = new List<NoteInstance>();

        activeBars = new List<BarInstance>();

        willRemove = new List<NoteInstance>();

        willRemoveBars = new List<BarInstance>();

        nextLine = new Line();

        nextLine.note = new List<NoteInstance>();

        nextLine.fred = new bool[5];

        noteCounter.Initialize();

        output = new RenderTexture(Mathf.CeilToInt(_output.x), Mathf.CeilToInt(_output.y), 16, RenderTextureFormat.ARGB32);

        cam.GetComponent<Camera>().targetTexture = output;

        cam.GetComponent<Camera>().cullingMask = layerMask;

        SetLayerRecursive(transform,10+ playerNumber);

        playerInput = new PlayerInput(PlayerInput.Device.Xinput, playerNumber);

        return output;

    }

    // Solo las pistas originales. Las teclas controlan notas y sustain,
    // sin reproducir sonidos artificiales al presionarlas.
    public void GetInput()
    {
        playerInput.Update();
    }

    public void SetLayerRecursive(Transform t, int layerMask)

    {

        foreach (Transform child in t)

        {

            //Debug.Log(child.name);

            child.gameObject.layer = layerMask;

            SetLayerRecursive(child, layerMask);

        }

    }

    public NoteModel[] MakePool(int size, GameObject prefab)

    {

        NoteModel[] newPool = new NoteModel[size];

        GameObject poolObject = new GameObject("Pool " + prefab.name);

        poolObject.transform.SetParent(transform);

        for (int i = 0; i < newPool.Length; ++i)

        {

            GameObject g = Instantiate(prefab);

            g.SetActive(false);

            g.transform.SetParent(poolObject.transform);

            newPool[i] = g.GetComponent<NoteModel>();

            if (newPool[i].line != null)

            {

                newPool[i].materialInstance = newPool[i].line.material;

            }

        }

        return newPool;

    }

    public void SpawnObjects(double tick, double beatsPerSecond)

    {

        if (index.note >= notes.Count) return; //end of song

        Song.Note nextNote = notes[index.note];

        double tenSecondsInTicks = beatsPerSecond * 3 * resolution;

        if (nextNote.timestamp < tick + MetersToTickDistance(4f)) //spawn tick + 10 seconds?

        {

            //Debug.Log("New Note");

            try

            {

                bool longNote = (nextNote.duration > 0);

                int poolNumber = (int)nextNote.fred + (longNote ? 5 : 0);

                NoteModel noteModel = pool.note[poolNumber][index.noteModel[poolNumber] % pool.noteSize];

                GameObject newNote = noteModel.gameObject;

                noteModel.myTransform.rotation = cam.rotation;

                newNote.SetActive(true);

                NoteInstance noteInstance = pool.noteInstance[index.noteInstance % pool.noteInstanceSize];

                index.noteInstance++;

                bool esEspecial = nextNote.star || ((index.note + 1) % 12 == 0);

                noteInstance.Update(

                    noteModel,

                    nextNote.timestamp,

                    nextNote.fred,

                    nextNote.duration,

                    esEspecial,

                    nextNote.hammerOn

                );

                noteInstance.seen = false;

                activeNotes.Add(noteInstance);

                index.note++;

                index.noteModel[poolNumber]++;

                SpawnObjects(tick, beatsPerSecond);

            }

            catch (System.Exception e)

            {

                Debug.LogError(e.Message + " - " + e.StackTrace);

            }

        }

    }

    public void Dispose()

    {

        song = null;

        foreach (Transform child in transform)

        {

            if (child.name.ToLower().Contains("pool"))

            {

                Destroy(child.gameObject);

            }

        }

        cam.gameObject.SetActive(false);

        pool = null;

        index = null;

        Destroy(gameObject);

    }

    public void UpdateObjects(double smoothTick, NoteRenderer noteRenderer, int frameIndex)

    {

        Vector3 boardPosition = board.localPosition;

        boardPosition.z = (float)((TickDistanceToMeters(smoothTick) % 2) * -1f + 4);

        if (!float.IsNaN(boardPosition.z))

        {

            board.localPosition = boardPosition;

        }

        for (int i = 0; i < activeNotes.Count; ++i)

        {

            NoteInstance noteInstance = activeNotes[i];

            Transform noteTransform = noteInstance.noteModel.transform;

            Vector3 pos = noteTransform.localPosition;

            double tickDistance = noteInstance.timestamp - smoothTick;

            double distanceInMeters = TickDistanceToMeters(tickDistance);

            // En una nota larga acertada, su cabeza se queda en el punto de golpeo
            // y la cola va disminuyendo mientras se mantiene presionada.
            if (noteInstance.sustainIniciado && noteInstance.duration > 0)
                pos.z = Mathf.Max(0f, (float)distanceInMeters);
            else
                pos.z = (float)distanceInMeters;

            noteTransform.localPosition = pos;

            double noteDistance = tickDistance;

            double noteDistanceInMeters = TickDistanceToMeters(noteDistance);

            double endOfNoteDistance = tickDistance + noteInstance.duration;

            double endOfNoteInMeters = TickDistanceToMeters(endOfNoteDistance);

            if (noteInstance.duration > 0)

            {

                //update long note length

                float length = noteInstance.sustainIniciado
                    ? Mathf.Max(0.001f, (float)endOfNoteInMeters)
                    : Mathf.Max(0.001f, (float)(endOfNoteInMeters - distanceInMeters));

                noteInstance.noteModel.SetLengt(length);

            }

            // Seleccionar el sprite de la nota sin duplicar variables.
            SpriteRenderer spriteRenderer = noteInstance.noteModel.spriteRenderer;
            NoteRenderer.FredSpriteData fredSpriteData = noteRenderer.spriteData.fred[noteInstance.fred];

            bool energiaActiva = ScoreManager.Instance != null && ScoreManager.Instance.PoderActivo(playerNumber);

            
if (noteInstance.duration > 0 &&
    noteInstance.noteModel.line != null &&
    noteInstance.noteModel.materialInstance != null &&
    materialLineaAzul != null)
{
    Material materialOriginal =
        noteInstance.noteModel.materialInstance;

    MaterialPropertyBlock propiedades =
        new MaterialPropertyBlock();

    noteInstance.noteModel.line.GetPropertyBlock(propiedades);

    if (energiaActiva)
    {
        // Usar la textura azul sin reemplazar el material original
        propiedades.SetTexture(
            "_MainTex",
            materialLineaAzul.mainTexture
        );
    }
    else
    {
        // Recuperar la textura original
        propiedades.SetTexture(
            "_MainTex",
            materialOriginal.mainTexture
        );
    }

    noteInstance.noteModel.line.SetPropertyBlock(propiedades);
}



            if (energiaActiva)
            {
                // Usar el sprite azul fijo para todos los carriles.
                // El indice 3 corresponde al carril azul en el orden habitual.
                NoteRenderer.FredSpriteData spriteAzul = noteRenderer.spriteData.fred[3];
                spriteRenderer.sprite = spriteAzul.normal;
            }
            else if (noteInstance.star)
            {
                spriteRenderer.sprite = noteInstance.hammeron
                    ? fredSpriteData.starHammerOn[frameIndex % 16]
                    : fredSpriteData.star[frameIndex % 16];
            }
            else
            {
                spriteRenderer.sprite = noteInstance.hammeron
                    ? fredSpriteData.hammerOn
                    : fredSpriteData.normal;
            }

            // Sin tintes: se muestra el color real de cada imagen.
            spriteRenderer.color = Color.white;

            if (endOfNoteInMeters < -1) //out of view

            {

                willRemove.Add(noteInstance);

            }

        }

    }

    public void CreateBar(double tick)

    {

        if (nextBar < tick + MetersToTickDistance(4f)) //spawn tick + 10 seconds?

        {

            BarInstance newBar = pool.bar[index.bar % pool.barSize];

            index.bar++;

            newBar.gameObject.SetActive(true);

            newBar.timestamp = nextBar;

            activeBars.Add(newBar);

            nextBar += resolution;

        }

    }

    public void UpdateActiveBars(double smoothTick)

    {

        for (int i = 0; i < activeBars.Count; ++i)

        {

            BarInstance barInstance = activeBars[i];

            double tickDistance = barInstance.timestamp - smoothTick;

            double distanceInMeters = TickDistanceToMeters(tickDistance);

            Vector3 pos = barInstance.myTransform.localPosition;

            pos.z = (float)distanceInMeters;

            barInstance.myTransform.localPosition = pos;

            if (tickDistance < 0)

            {

                willRemoveBars.Add(barInstance);

            }

        }

        for (int i = willRemoveBars.Count - 1; i > -1; --i)

        {

            activeBars.Remove(willRemoveBars[i]);

            willRemoveBars[i].gameObject.SetActive(false);

            willRemoveBars.RemoveAt(i);

        }

    }

    public void RegisterAndRemove(double smoothTick)

    {

        bool missedThisFrame = false;

        //highlighting player input

        for (int i = 0; i < playerInput.fred.Length; ++i)

        {

            fredHighlight[i].SetActive(playerInput.fred[i]);

        }

        double window = resolution/4;

        //check if new line needs to be created

        if (!nextLine.available)

        {

            //check if strum bar is hit while there is no new line. this breaks combo

            if (playerInput.strumPressed)

            {

                noteCounter.number = 0;

                //Debug.Log("Strummed without a new line being available");

            }

            //check if notes are available

            //only create line when it is a bit closer 

            int siguiente = activeNotes.FindIndex(n => !n.sustainIniciado);
            if (siguiente >= 0 && (activeNotes[siguiente].timestamp < (smoothTick + (window * 2))))

            {
                nextLine.note.Add(activeNotes[siguiente]);

                nextLine.timestamp = activeNotes[siguiente].timestamp;

                nextLine.isHammerOn = activeNotes[siguiente].hammeron;

                //Debug.Log("Creating new line with timestamp "+nextLine.timestamp);

                int i = siguiente + 1;

                while (nextLine.note.Count < 5) //check if more notes are on the same timestamp

                {

                    if (i >= activeNotes.Count)

                    {

                        //Debug.Log("No more active notes");

                        break; //out of range

                    }

                    if (activeNotes[i].timestamp != nextLine.timestamp)

                    {

                        //Debug.Log("active note "+i+" has a different timestamp of "+activeNotes[i].timestamp);

                        break; //different line

                    }

                    //Debug.Log("Adding one more note");

                    nextLine.note.Add(activeNotes[i]);

                    i++;

                }

                nextLine.lowestFred = 4;

                for (int j = 0; j < nextLine.note.Count; ++j)

                {

                    uint fred = nextLine.note[j].fred;

                    nextLine.lowestFred = Mathf.Min(nextLine.lowestFred, (int)fred);

                    nextLine.fred[fred] = true;

                }

                nextLine.available = true;

                //string debugNotes = "";

                //for (int j = 0; j < nextLine.note.Count; ++j)

                //{

                //  debugNotes += nextLine.note[j].fred.ToString() + " ";

                //}

                //Debug.Log("Creating new line with notes "+ debugNotes);

            }

            else

            {

                //Debug.Log("No New Notes");

            }

        }

        //Check if next line is available now

        if (nextLine.available)

        {

            bool correctColors = true;

            //ignore freds lower than the lowest one in the next line, these are allowed to be pressed

            for (int i = nextLine.lowestFred; i < playerInput.fred.Length; ++i)

            {

                //Debug.Log("fred "+i+" "+playerInput.fred[i] + " needs to equal " + nextLine.fred[i]);

                correctColors &= (playerInput.fred[i] == nextLine.fred[i]);

            }

            //Debug.Log("Holding correct colors " + correctColors);

            //Check if strum has already been pressed, 

            //if the colors are pressed on time afterwards it will register and exit here

            //also check if hammerOn, then no strum will be necessary

            if ((nextLine.strumPressed || nextLine.isHammerOn) && correctColors)

            {

                nextLine.succes = true;

                //Debug.Log("Pressed strum after holding correct colors");

            }

            else

            {

                //check for strum input

                if (playerInput.strumPressed)

                {

                    //Debug.Log("Strum Pressed");

                    //check if inside window

                    if (Mathf.Abs((float)(nextLine.timestamp - smoothTick)) <= window)

                    {

                        //Debug.Log("Inside of window! correct colors yet: " + correctColors);

                        //check if double strum pressed, this is a fail

                        if (nextLine.strumPressed) nextLine.fail = true;

                        nextLine.strumPressed = true;

                        if (correctColors && !nextLine.fail) nextLine.succes = true;

                    }

                    else

                    {

                        //strummed too early

                        //Debug.Log("Strummed too early");

                        noteCounter.number = 0;

                    }

                }

                else

                {

                    //Debug.Log("Strum not pressed");

                }

            }

            if ((nextLine.timestamp - smoothTick) < -window)

            {

                nextLine.fail = true;

                //Debug.Log("Too late. note: " + nextLine.timestamp + ". strum: " + smoothTick);

                //Redo this function again when too late to see if the next set of notes is hit

                //RegisterHits(smoothTick);

            }

            //Check if next line is succes or fail

            if (nextLine.fail)

            {

                //Debug.Log("MISS");

                // NUEVO: registrar el fallo en nuestro sistema

                if (ScoreManager.Instance != null)

                {

                    ScoreManager.Instance.NotaFallada(playerNumber);

                }

                for (int i = 0; i < nextLine.note.Count; ++i)

                {

                    willRemove.Add(nextLine.note[i]);

                }

                nextLine.Clear();

                noteCounter.number = 0;

                lastNoteHit = false;

                missedThisFrame = true;

            }

            if (nextLine.succes && !nextLine.fail)

            {

                //Debug.Log("HIT");

                // Registrar puntaje y recargar energia por notas especiales.

                if (ScoreManager.Instance != null)

                {

                    ScoreManager.Instance.NotaPerfecta(playerNumber);

                    Debug.Log("PRUEBA: Nota acertada correctamente");

                    int notasEspeciales = 0;

                    for (int i = 0; i < nextLine.note.Count; i++)

                    {

                        if (nextLine.note[i].star)

                        {

                            notasEspeciales++;

                            Debug.Log("NOTA ESPECIAL DETECTADA");

                        }

                        else

                        {

                            Debug.Log("Nota normal detectada");

                        }

                    }

                    if (notasEspeciales > 0)

                    {

                        float energiaGanada = notasEspeciales * 10f;

                        ScoreManager.Instance.AgregarEnergia(energiaGanada, playerNumber);

                        Debug.Log("Notas especiales acertadas: " + notasEspeciales +

                                  ". Energia solicitada: +" + energiaGanada);

                    }

                }

                for (int i = 0; i < nextLine.note.Count; ++i)

                {

                    NoteInstance acertada = nextLine.note[i];
                    if (acertada.duration > 0)
                    {
                        acertada.sustainIniciado = true;
                        acertada.ultimoTickSustain = smoothTick;
                    }
                    else
                    {
                        willRemove.Add(acertada);
                    }

                    uint fred = acertada.fred;

                    flame[fred].gameObject.SetActive(true);

                    flame[fred].Reset();

                    flame[fred].seconds = (1f / 60f * 8f);

                }

                nextLine.Clear();

                noteCounter.number++;

                lastNoteHit = true;

            }

        }

        // Procesar notas largas ya acertadas: mantener hasta el final o hasta soltar.
        // Estas notas se omiten en la deteccion de nuevas lineas (siguiente),
        // por lo que no pueden registrarse como nuevos golpes repetidos.
        foreach (NoteInstance sostenida in activeNotes)
        {
            if (!sostenida.sustainIniciado || sostenida.duration == 0) continue;
            double fin = (double)sostenida.timestamp + sostenida.duration;
            double hasta = System.Math.Min(smoothTick, fin);
            bool mantiene = playerInput.fred[(int)sostenida.fred];
            if (mantiene && hasta > sostenida.ultimoTickSustain)
            {
                double avance = hasta - sostenida.ultimoTickSustain;
                sostenida.ultimoTickSustain = hasta;
                sostenida.puntosTickAcumulados += avance;
                // 25 puntos por pulso completo, repartidos en 4 fragmentos.
                double cuartoDePulso = System.Math.Max(1.0, resolution / 4.0);
                int fragmentos = (int)(sostenida.puntosTickAcumulados / cuartoDePulso);
                if (fragmentos > 0)
                {
                    sostenida.puntosTickAcumulados -= fragmentos * cuartoDePulso;
                    if (ScoreManager.Instance != null)
                        ScoreManager.Instance.SumarSostenido(playerNumber, fragmentos * 5);
                }
            }
            if (smoothTick >= fin)
            {
                // Nota mantenida hasta el final: se retira cuando termina su cola.
                if (!willRemove.Contains(sostenida)) willRemove.Add(sostenida);
            }
            else if (!mantiene)
            {
                // Se solto antes: cortar nota, combo y suma de puntos.
                if (ScoreManager.Instance != null)
                    ScoreManager.Instance.NotaFallada(playerNumber);
                noteCounter.number = 0;
                lastNoteHit = false;
                if (!willRemove.Contains(sostenida)) willRemove.Add(sostenida);
            }
        }

        for (int i = willRemove.Count - 1; i > -1; --i)

        {

            activeNotes.Remove(willRemove[i]);

            willRemove[i].noteModel.transform.gameObject.SetActive(false);

            willRemove.RemoveAt(i);

        }

        //update note counter

        //noteCounter.gameObject.SetActive(noteCounter.number > 30);

        noteCounter.UpdateCounter();

        //if missed a note, do function again to check if next note is hit instead. but break combo

        if (missedThisFrame) RegisterAndRemove(smoothTick);

    }

    public double TickDistanceToMeters(double tickDistance)

    {

        return (tickDistance / resolution) * speed;

    }

    private double MetersToTickDistance(double meters)

    {

        return (meters / speed * resolution);

    }

}
