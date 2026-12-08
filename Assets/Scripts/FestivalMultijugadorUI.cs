using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Interfaz local de Charango Hero. No toca la escena 3D ni sus musicos.
public class FestivalMultijugadorUI : MonoBehaviour
{
    SongSelect selector;
    Canvas canvas;
    GameObject raiz;
    GameObject panel;
    GameObject panelJugador1;
    GameObject panelJugador2;
    Text puntos1, puntos2, combo1, combo2, multi1, multi2, precision1, precision2, energia1, energia2;
    Text avisoPoder1, avisoPoder2;
    Image rellenoPoder1, rellenoPoder2;
    RectTransform umbralPoder1, umbralPoder2;
    GameObject fondoAviso1, fondoAviso2;
    Text rendimientoTxt1, rendimientoTxt2;
    Image barraRendimiento1, barraRendimiento2;
    GameObject indicadorEliminado1, indicadorEliminado2;
    readonly Color verdeRendimiento = new Color(.15f,.88f,.53f);
    readonly Color ambarRendimiento = new Color(1f,.75f,.20f);
    readonly Color rojoRendimiento = new Color(1f,.20f,.27f);
    readonly Color cianPoder = new Color(.27f, .92f, 1f);
    readonly Color oroPoder = new Color(1f, .82f, .20f);
    int ultimoModoHUD = -1;
    List<SongScanning.SongInfo> canciones = new List<SongScanning.SongInfo>();
    readonly Dictionary<string,Text> etiquetasPrevia = new Dictionary<string,Text>();
    Font fuente;
    readonly Color oro = new Color(1f, .73f, .23f);
    readonly Color crema = new Color(.98f, .95f, .87f);
    readonly Color fondo = new Color(.047f, .079f, .137f);
    readonly Color azul = new Color(.11f, .22f, .34f);
    readonly Color arena = new Color(.72f, .48f, .26f);
    public void Configurar(SongSelect s)
    {
        selector=s;
        fuente=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        raiz=new GameObject("Charango Hero - Menu Principal y Multijugador",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        raiz.transform.SetParent(null,false);
        raiz.transform.localScale=Vector3.one;
        canvas=raiz.GetComponent<Canvas>();
        canvas.renderMode=RenderMode.ScreenSpaceOverlay; canvas.sortingOrder=150;
        CanvasScaler scaler=raiz.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1600,900);
        scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight=.5f;
        AsegurarEventSystem();
    }
    void AsegurarEventSystem()
    {
        // El EventSystem no puede quedar dentro de SelectScreen: se apaga al jugar.
        EventSystem[] sistemas=FindObjectsByType<EventSystem>(FindObjectsInactive.Include,FindObjectsSortMode.None);
        EventSystem elegido=null;
        foreach(var e in sistemas)
            if(e!=null && e.gameObject.activeInHierarchy && e.enabled && e.GetComponent<BaseInputModule>()!=null) { elegido=e; break; }
        if(elegido==null)
        {
            foreach(var e in sistemas) if(e!=null && e.GetComponent<BaseInputModule>()!=null) { elegido=e; break; }
        }
        if(elegido==null)
        {
            GameObject es=new GameObject("Charango Hero EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
            elegido=es.GetComponent<EventSystem>();
        }
        elegido.transform.SetParent(null,true);
        elegido.gameObject.SetActive(true);
        elegido.enabled=true;
        foreach(var module in elegido.GetComponents<BaseInputModule>()) module.enabled=true;
        foreach(var e in sistemas) if(e!=null && e!=elegido) e.enabled=false;
    }
    void OnDestroy() { if(raiz!=null) Destroy(raiz); }
    RectTransform Colocar(GameObject go,Transform padre,Vector2 a,Vector2 b,Vector2 offMin,Vector2 offMax)
    {
        go.transform.SetParent(padre,false);
        RectTransform r=go.GetComponent<RectTransform>();
        r.anchorMin=a; r.anchorMax=b; r.offsetMin=offMin; r.offsetMax=offMax;
        r.localScale=Vector3.one; return r;
    }
    GameObject Caja(string nombre,Transform padre,Color c,Vector2 min,Vector2 max)
    {
        var go=new GameObject(nombre,typeof(RectTransform),typeof(Image));
        Colocar(go,padre,min,max,Vector2.zero,Vector2.zero);
        go.GetComponent<Image>().color=c; return go;
    }
    Text Texto(string contenido,Transform padre,int tam,Color color,TextAnchor alineacion,Vector2 min,Vector2 max)
    {
        var go=new GameObject("Texto - "+contenido,typeof(RectTransform),typeof(Text));
        Colocar(go,padre,min,max,Vector2.zero,Vector2.zero);
        Text t=go.GetComponent<Text>(); t.font=fuente; t.text=contenido; t.fontSize=tam;
        t.color=color; t.alignment=alineacion; t.raycastTarget=false;
        t.resizeTextForBestFit=true; t.resizeTextMinSize=12; t.resizeTextMaxSize=tam;
        if (padre == (panelJugador1 != null ? panelJugador1.transform : null) ||
            padre == (panelJugador2 != null ? panelJugador2.transform : null))
        {
            t.fontStyle = FontStyle.Bold;
            Shadow sombra = go.AddComponent<Shadow>();
            sombra.effectColor = new Color(0f,0f,0f,.93f);
            sombra.effectDistance = new Vector2(1.4f,-1.4f);
        }
        return t;
    }
    Button Boton(string texto,Transform padre,Color color,Action accion,Vector2 min,Vector2 max,int tam=32)
    {
        GameObject go=Caja("Boton - "+texto,padre,color,min,max);
        Button b=go.AddComponent<Button>(); b.targetGraphic=go.GetComponent<Image>();
        var cs=b.colors; cs.highlightedColor=Color.Lerp(color,Color.white,.22f); cs.pressedColor=oro;
        cs.selectedColor=Color.Lerp(color,Color.white,.12f); b.colors=cs;
        Texto(texto,go.transform,tam,crema,TextAnchor.MiddleCenter,Vector2.zero,Vector2.one);
        b.onClick.AddListener(()=>accion()); return b;
    }
    GameObject NuevaPantalla(Color color)
    {
        if(panel!=null) Destroy(panel);
        panel=Caja("Pantalla Charango Hero",canvas.transform,color,Vector2.zero,Vector2.one);

        return panel;
    }
    void Marco(string titulo)
    {
        NuevaPantalla(fondo);
        Caja("Franja dorada superior",panel.transform,oro,new Vector2(0,.985f),Vector2.one);
        Caja("Franja roja inferior",panel.transform,new Color(.69f,.20f,.19f),Vector2.zero,new Vector2(1,.012f));
        Texto("CHARANGO HERO",panel.transform,62,oro,TextAnchor.MiddleCenter,new Vector2(.08f,.82f),new Vector2(.92f,.96f));
        Texto(titulo,panel.transform,29,crema,TextAnchor.MiddleCenter,new Vector2(.10f,.74f),new Vector2(.90f,.84f));
        Texto("MUSICA  •  TRADICION  •  DESAFIO",panel.transform,18,new Color(.68f,.73f,.82f),TextAnchor.MiddleCenter,new Vector2(.13f,.025f),new Vector2(.87f,.095f));
    }
    public void MostrarInicio(List<SongScanning.SongInfo> lista)
    {
        DetenerVistaPrevia();
        canciones=lista??new List<SongScanning.SongInfo>();
        NuevaPantalla(new Color(.055f,.070f,.12f));
        // Paisaje del menu original como textura: evita que desaparezca por el renderizado
        // del Graphic procedimental en algunas configuraciones de Unity/Canvas.
        Texture2D paisajeTextura = Resources.Load<Texture2D>("MenuFestivalAndino");
        if (paisajeTextura != null)
        {
            var fondoIlustrado = new GameObject("Fondo de montanas y festival", typeof(RectTransform), typeof(RawImage));
            Colocar(fondoIlustrado, panel.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var imagenFondo = fondoIlustrado.GetComponent<RawImage>();
            imagenFondo.texture = paisajeTextura;
            imagenFondo.raycastTarget = false;
        }
        else
        {
            var paisaje = new GameObject("Montanas y festival andino", typeof(RectTransform), typeof(FestivalLandscapeGraphic));
            Colocar(paisaje, panel.transform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            paisaje.GetComponent<FestivalLandscapeGraphic>().raycastTarget = false;
        }
        // Mantener el menu principal: titulo, escenario andino, JUGAR y lema.
        Texto("CHARANGO HERO",panel.transform,76,Color.white,TextAnchor.MiddleCenter,new Vector2(.1f,.66f),new Vector2(.9f,.84f));
        Texto("FESTIVAL DE LOS ANDES  |  BOLIVIA",panel.transform,31,oro,TextAnchor.MiddleCenter,new Vector2(.1f,.56f),new Vector2(.9f,.67f));
        Boton("JUGAR",panel.transform,new Color(.20f,.10f,.085f),()=>MostrarModos(canciones),new Vector2(.37f,.34f),new Vector2(.63f,.44f),40);
        Texto("EL RITMO DE BOLIVIA EN TUS MANOS",panel.transform,21,crema,TextAnchor.MiddleCenter,new Vector2(.13f,.115f),new Vector2(.87f,.20f));
    }
    public void MostrarModos(List<SongScanning.SongInfo> lista)
    {
        DetenerVistaPrevia();
        canciones=lista??new List<SongScanning.SongInfo>();
        Marco("ELIGE COMO QUIERES JUGAR");
        Boton("1 JUGADOR",panel.transform,new Color(.13f,.39f,.48f),()=>Elegir(1),new Vector2(.14f,.36f),new Vector2(.47f,.65f),42);
        Boton("2 JUGADORES",panel.transform,new Color(.55f,.25f,.29f),()=>Elegir(2),new Vector2(.53f,.36f),new Vector2(.86f,.65f),42);
        Texto("A   S   D   F   G",panel.transform,25,crema,TextAnchor.MiddleCenter,new Vector2(.14f,.27f),new Vector2(.47f,.35f));
        Texto("J   K   L   ;   '\u00a0(J2)",panel.transform,25,crema,TextAnchor.MiddleCenter,new Vector2(.53f,.27f),new Vector2(.86f,.35f));
        Boton("VOLVER AL INICIO",panel.transform,new Color(.20f,.23f,.33f),()=>MostrarInicio(canciones),new Vector2(.035f,.08f),new Vector2(.24f,.155f),20);
    }
    void Elegir(int n) { selector.cantidadJugadores=n; MostrarCanciones(); }
    public void MostrarCanciones()
    {
        DetenerVistaPrevia();
        etiquetasPrevia.Clear();
        Marco("SELECCIONA TU CANCION   |   "+selector.cantidadJugadores+(selector.cantidadJugadores==1?" JUGADOR":" JUGADORES"));
        Boton("VOLVER",panel.transform,new Color(.32f,.25f,.32f),()=>MostrarModos(canciones),new Vector2(.085f,.10f),new Vector2(.28f,.18f),24);
        // Elegir densidad de notas sin alterar la velocidad del audio ni las pistas.
        Button botonDificultad = null;
        botonDificultad = Boton(selector.dificultad == Song.Difficulty.Medium ? "RITMO: FACIL" :
                selector.dificultad == Song.Difficulty.Hard ? "RITMO: DIFICIL" : "RITMO: NORMAL",
            panel.transform,new Color(.22f,.32f,.44f),()=>
            {
                // Dificultades reales del notes.chart; no se altera la velocidad de la canción.
                if (selector.dificultad == Song.Difficulty.Medium) selector.dificultad = Song.Difficulty.Expert;
                else if (selector.dificultad == Song.Difficulty.Expert) selector.dificultad = Song.Difficulty.Hard;
                else selector.dificultad = Song.Difficulty.Medium;
                Text txt = botonDificultad.GetComponentInChildren<Text>();
                if (txt != null) txt.text = selector.dificultad == Song.Difficulty.Medium ? "RITMO: FACIL" :
                    selector.dificultad == Song.Difficulty.Hard ? "RITMO: DIFICIL" : "RITMO: NORMAL";
            },new Vector2(.70f,.10f),new Vector2(.90f,.18f),20);
        var marco=Caja("Marco canciones",panel.transform,new Color(.12f,.19f,.29f),new Vector2(.10f,.215f),new Vector2(.90f,.72f));
        var area=new GameObject("Vista lista",typeof(RectTransform),typeof(Image),typeof(RectMask2D));
        Colocar(area,marco.transform,new Vector2(.012f,.025f),new Vector2(.988f,.975f),Vector2.zero,Vector2.zero);
        area.GetComponent<Image>().color=new Color(.075f,.12f,.19f,1f);
        ScrollRect scroll=marco.AddComponent<ScrollRect>(); scroll.horizontal=false; scroll.vertical=true;
        scroll.movementType=ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity=70; scroll.inertia=false;
        RectTransform view=area.GetComponent<RectTransform>(); scroll.viewport=view;
        int n=(canciones==null?0:canciones.Count);
        int altoFila = 84; // Cinco canciones a la vista sin desplazarse ni cargar audio
        var content=new GameObject("Canciones - contenido",typeof(RectTransform));
        RectTransform cr=Colocar(content,view,new Vector2(0,1),new Vector2(1,1),Vector2.zero,Vector2.zero);
        cr.pivot=new Vector2(.5f,1f); cr.anchoredPosition=Vector2.zero;
        cr.sizeDelta=new Vector2(0,Mathf.Max(150,n*altoFila+12));
        scroll.content=cr;
        if(n==0)
        {
            Texto("NO SE ENCONTRARON CANCIONES",content.transform,31,oro,TextAnchor.MiddleCenter,new Vector2(.05f,.56f),new Vector2(.95f,.90f));
            Texto("Revisa la carpeta Place Songs Here del proyecto.",content.transform,22,crema,TextAnchor.MiddleCenter,new Vector2(.05f,.22f),new Vector2(.95f,.55f));
            Boton("BUSCAR OTRA VEZ",panel.transform,new Color(.19f,.37f,.46f),()=>{ canciones=selector.RefrescarCanciones(); MostrarCanciones(); },new Vector2(.66f,.11f),new Vector2(.89f,.18f),20);
        }
        else
        {
            for(int i=0;i<n;i++)
            {
                SongScanning.SongInfo item=canciones[i];
                if(item==null || item.fileInfo==null) continue;
                int index=i;
                string artista=string.IsNullOrEmpty(item.artist)?"ARTISTA":item.artist;
                string nombre=string.IsNullOrEmpty(item.name)?item.fileInfo.Directory.Name:item.name;
                var fila=new GameObject("Cancion "+(i+1)+" - "+nombre,typeof(RectTransform),typeof(Image));
                Colocar(fila,cr,new Vector2(0,1),new Vector2(1,1),new Vector2(14,-(i+1)*altoFila+4),new Vector2(-14,-i*altoFila-4));
                fila.GetComponent<Image>().color=(i%2==0)?new Color(.13f,.25f,.35f):new Color(.11f,.22f,.32f);
                // El icono de la nota TAMBIÉN es un botón audible.
                Boton("♪",fila.transform,new Color(.12f,.29f,.35f),
                    ()=>{ var pre=selector.GetComponent<VistaPreviaCanciones>(); if(pre!=null) pre.Alternar(item.fileInfo); },
                    new Vector2(.020f,.13f),new Vector2(.093f,.87f),31);
                Texto(artista.ToUpperInvariant(),fila.transform,24,oro,TextAnchor.MiddleLeft,new Vector2(.105f,.51f),new Vector2(.63f,.93f));
                Texto(nombre,fila.transform,25,crema,TextAnchor.MiddleLeft,new Vector2(.105f,.09f),new Vector2(.63f,.57f));
                var escuchar=Boton("▶ ESCUCHAR",fila.transform,new Color(.16f,.39f,.47f),
                    ()=>{ var v=selector.GetComponent<VistaPreviaCanciones>(); if(v!=null)v.Alternar(item.fileInfo); },
                    new Vector2(.64f,.23f),new Vector2(.815f,.78f),18);
                Text etiqueta=escuchar.GetComponentInChildren<Text>();
                if (etiqueta != null) etiquetasPrevia[item.fileInfo.FullName]=etiqueta;
                Boton("TOCAR",fila.transform,new Color(.43f,.26f,.18f),
                    ()=>selector.LoadSong(item.fileInfo),new Vector2(.83f,.23f),new Vector2(.972f,.78f),20);
                // Hover solo resalta: reproducir se hace de forma fiable al pulsar ▶.
                var disparador = fila.AddComponent<EventTrigger>();
                var alEntrar = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
                alEntrar.callback.AddListener((datosEvento) =>
                {
                    fila.GetComponent<Image>().color = new Color(.18f,.36f,.46f);
                    var pre=selector.GetComponent<VistaPreviaCanciones>();
                    if (pre!=null) pre.AlPasarCursor(item.fileInfo);
                });
                disparador.triggers.Add(alEntrar);
                var alSalir = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
                Color normal = (i % 2 == 0) ? new Color(.13f,.25f,.35f) : new Color(.11f,.22f,.32f);
                alSalir.callback.AddListener((datosEvento) => { if(fila != null) fila.GetComponent<Image>().color = normal;
                    var pre=selector.GetComponent<VistaPreviaCanciones>();
                    if(pre!=null) pre.CancelarHover(); });
                disparador.triggers.Add(alSalir);
            }
        }
        scroll.verticalNormalizedPosition=1f;
        Texto("PULSA ▶ ESCUCHAR O ♪ PARA OÍR CADA CANCIÓN  •  TOCAR PARA JUGAR",panel.transform,18,crema,TextAnchor.MiddleCenter,new Vector2(.30f,.125f),new Vector2(.69f,.19f));
    }
    // Marcador responsivo y unico: en 1P solo J1 y en 2P ambos.
    // Las barras comparten ScoreManager con el poder, sin duplicar estados.
    void CrearPanelesPuntaje()
    {
        Color fondoHud = new Color(.025f, .055f, .105f, .92f);
        panelJugador1 = Caja("HUD J1 + PODER", canvas.transform, fondoHud,
            new Vector2(.14f,.45f),new Vector2(.31f,.958f));
        panelJugador2 = Caja("HUD J2 + PODER", canvas.transform, fondoHud,
            new Vector2(.69f,.45f),new Vector2(.86f,.958f));
        panelJugador1.GetComponent<Image>().raycastTarget = false;
        panelJugador2.GetComponent<Image>().raycastTarget = false;

        // Acabado de paneles: grabados, brillo, aguayos y bordes inspirados en Bolivia.
        // Se coloca DEBAJO de los textos y de las barras ya existentes.
        FondoOrnamental(panelJugador1.transform, "HUDAndino_J1");
        FondoOrnamental(panelJugador2.transform, "HUDAndino_J2");

        var acento1 = Caja("Borde azul",panelJugador1.transform,cianPoder,
            new Vector2(0,.974f),Vector2.one);
        var acento2 = Caja("Borde dorado",panelJugador2.transform,oro,
            new Vector2(0,.974f),Vector2.one);
        acento1.GetComponent<Image>().raycastTarget = false;
        acento2.GetComponent<Image>().raycastTarget = false;

        Texto("JUGADOR 1",panelJugador1.transform,23,cianPoder,TextAnchor.MiddleCenter,
            new Vector2(.04f,.86f),new Vector2(.96f,.96f));
        Texto("JUGADOR 2",panelJugador2.transform,23,oro,TextAnchor.MiddleCenter,
            new Vector2(.04f,.86f),new Vector2(.96f,.96f));
        puntos1 = Texto("PUNTAJE\n000000",panelJugador1.transform,25,crema,TextAnchor.MiddleCenter,
            new Vector2(.04f,.65f),new Vector2(.96f,.86f));
        puntos2 = Texto("PUNTAJE\n000000",panelJugador2.transform,25,crema,TextAnchor.MiddleCenter,
            new Vector2(.04f,.65f),new Vector2(.96f,.86f));
        combo1 = Texto("COMBO  x0",panelJugador1.transform,19,crema,TextAnchor.MiddleCenter,
            new Vector2(.04f,.55f),new Vector2(.96f,.65f));
        combo2 = Texto("COMBO  x0",panelJugador2.transform,19,crema,TextAnchor.MiddleCenter,
            new Vector2(.04f,.55f),new Vector2(.96f,.65f));
        multi1 = Texto("MULT.  x1",panelJugador1.transform,19,oro,TextAnchor.MiddleCenter,
            new Vector2(.04f,.45f),new Vector2(.96f,.55f));
        multi2 = Texto("MULT.  x1",panelJugador2.transform,19,oro,TextAnchor.MiddleCenter,
            new Vector2(.04f,.45f),new Vector2(.96f,.55f));
        precision1 = Texto("PRECISION 0%",panelJugador1.transform,18,crema,TextAnchor.MiddleCenter,
            new Vector2(.04f,.35f),new Vector2(.96f,.45f));
        precision2 = Texto("PRECISION 0%",panelJugador2.transform,18,crema,TextAnchor.MiddleCenter,
            new Vector2(.04f,.35f),new Vector2(.96f,.45f));

        // Barra real (Image.Filled) y porcentaje, no solo el numero de energia.
        energia1 = Texto("ENERGIA 0%",panelJugador1.transform,19,cianPoder,TextAnchor.MiddleCenter,
            new Vector2(.04f,.268f),new Vector2(.96f,.345f));
        energia2 = Texto("ENERGIA 0%",panelJugador2.transform,19,oro,TextAnchor.MiddleCenter,
            new Vector2(.04f,.268f),new Vector2(.96f,.345f));
        rellenoPoder1 = CrearBarraPoder(panelJugador1.transform,"J1",cianPoder,out umbralPoder1);
        rellenoPoder2 = CrearBarraPoder(panelJugador2.transform,"J2",oro,out umbralPoder2);

        fondoAviso1 = CrearAvisoPoder(panelJugador1.transform,"J1",cianPoder,out avisoPoder1);
        fondoAviso2 = CrearAvisoPoder(panelJugador2.transform,"J2",oro,out avisoPoder2);
        rendimientoTxt1 = Texto("RITMO 72%",panelJugador1.transform,19,verdeRendimiento,
            TextAnchor.MiddleCenter,new Vector2(.04f,.135f),new Vector2(.96f,.205f));
        rendimientoTxt2 = Texto("RITMO 72%",panelJugador2.transform,19,verdeRendimiento,
            TextAnchor.MiddleCenter,new Vector2(.04f,.135f),new Vector2(.96f,.205f));
        barraRendimiento1 = CrearBarraRendimiento(panelJugador1.transform,"J1");
        barraRendimiento2 = CrearBarraRendimiento(panelJugador2.transform,"J2");
        indicadorEliminado1 = CrearIndicadorEliminado(panelJugador1.transform);
        indicadorEliminado2 = CrearIndicadorEliminado(panelJugador2.transform);
        panelJugador1.SetActive(false);
        panelJugador2.SetActive(false);
    }

    void FondoOrnamental(Transform padre, string textura)
    {
        Texture2D fondoTextura = Resources.Load<Texture2D>(textura);
        if (fondoTextura == null) return;
        var go = new GameObject("Marco artesanal andino - " + textura, typeof(RectTransform), typeof(RawImage));
        Colocar(go, padre, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        RawImage imagen = go.GetComponent<RawImage>();
        imagen.texture = fondoTextura; imagen.raycastTarget = false;
        go.transform.SetAsFirstSibling();
    }

    Image CrearBarraPoder(Transform padre, string jugador, Color color, out RectTransform marcaUmbral)
    {
        var fondoBarra = Caja("ENERGIA "+jugador+" - marco",padre,
            new Color(.04f,.075f,.12f,1f),new Vector2(.065f,.210f),new Vector2(.935f,.262f));
        fondoBarra.GetComponent<Image>().raycastTarget = false;
        var relleno = Caja("ENERGIA "+jugador+" - relleno",fondoBarra.transform,
            color,new Vector2(.015f,.13f),new Vector2(.985f,.87f)).GetComponent<Image>();
        // Usar Image.Simple ajustando el RectTransform: funciona aunque
        // Unity no tenga asignado un sprite al componente Image.
        relleno.type = Image.Type.Simple;
        relleno.raycastTarget = false;
        relleno.GetComponent<RectTransform>().anchorMax = new Vector2(.015f,.87f);
        // La marca sigue el umbral real del ScoreManager, no un 50% fijo.
        var umbral = Caja("Linea umbral de activacion",fondoBarra.transform,
            new Color(1f,1f,1f,.82f),new Vector2(.495f,.02f),new Vector2(.505f,.98f));
        umbral.GetComponent<Image>().raycastTarget = false;
        marcaUmbral = umbral.GetComponent<RectTransform>();
        return relleno;
    }

    GameObject CrearAvisoPoder(Transform padre, string jugador, Color color, out Text textoAviso)
    {
        var aviso = Caja("AVISO PODER "+jugador,padre,
            new Color(.025f,.14f,.23f,.96f),new Vector2(.025f,-.25f),new Vector2(.975f,-.02f));
        aviso.GetComponent<Image>().raycastTarget = false;
        textoAviso = Texto("",aviso.transform,21,color,TextAnchor.MiddleCenter,
            new Vector2(.03f,.04f),new Vector2(.97f,.96f));
        textoAviso.fontStyle = FontStyle.Bold;
        textoAviso.resizeTextMinSize = 15;
        // Borde negro: las letras se leen incluso frente al videoclip brillante.
        Outline borde = textoAviso.gameObject.AddComponent<Outline>();
        borde.effectColor = new Color(0f,0f,0f,.95f);
        borde.effectDistance = new Vector2(1.2f,-1.2f);
        aviso.SetActive(false);
        return aviso;
    }

    Image CrearBarraRendimiento(Transform padre, string jugador)
    {
        var marco = Caja("MEDIDOR RITMO " + jugador, padre,
            new Color(.04f,.07f,.12f,1f),new Vector2(.065f,.075f),new Vector2(.935f,.128f));
        marco.GetComponent<Image>().raycastTarget = false;
        var lleno = Caja("Relleno RITMO " + jugador, marco.transform,verdeRendimiento,
            new Vector2(.015f,.14f),new Vector2(.985f,.86f)).GetComponent<Image>();
        lleno.raycastTarget = false;
        // Franja roja de advertencia: muestra la zona de peligro sin tapar el valor real.
        var marca = Caja("Marca zona roja", marco.transform,
            new Color(1f,.20f,.24f,.90f),new Vector2(.244f,0),new Vector2(.255f,1));
        marca.GetComponent<Image>().raycastTarget = false;
        return lleno;
    }

    GameObject CrearIndicadorEliminado(Transform padre)
    {
        var indicador = Caja("Estado eliminado",padre,new Color(.38f,.045f,.075f,.96f),
            new Vector2(.03f,.28f),new Vector2(.97f,.70f));
        indicador.GetComponent<Image>().raycastTarget = false;
        Text t = Texto("FUERA DE JUEGO",indicador.transform,25,Color.white,
            TextAnchor.MiddleCenter,new Vector2(.02f,.04f),new Vector2(.98f,.96f));
        t.fontStyle = FontStyle.Bold;
        indicador.SetActive(false);
        return indicador;
    }

    void ActualizarRendimientoHUD(int jugador, ScoreManager datos)
    {
        bool eliminado = datos.EstaEliminado(jugador);
        float nivel = Mathf.Clamp01(datos.NivelRendimiento(jugador) / 100f);
        Color col = nivel <= datos.zonaRoja / 100f ? rojoRendimiento :
            (nivel <= .52f ? ambarRendimiento : verdeRendimiento);
        Text etiqueta = jugador == 0 ? rendimientoTxt1 : rendimientoTxt2;
        Image barra = jugador == 0 ? barraRendimiento1 : barraRendimiento2;
        GameObject eliminadoUI = jugador == 0 ? indicadorEliminado1 : indicadorEliminado2;
        RectTransform r = barra.rectTransform;
        r.anchorMax = new Vector2(.015f + .97f * nivel,.86f);
        barra.color = col;
        etiqueta.color = col;
        if (eliminado) etiqueta.text = "RITMO: ELIMINADO";
        else if (nivel <= datos.zonaRoja / 100f)
            etiqueta.text = "¡PELIGRO! " + Mathf.Max(0f, datos.segundosRojosParaPerder - datos.TiempoEnRojo(jugador)).ToString("0.0") + "s";
        else etiqueta.text = "RITMO " + Mathf.RoundToInt(nivel * 100f) + "%";
        if (eliminadoUI.activeSelf != eliminado) eliminadoUI.SetActive(eliminado);
    }

    void ActualizarPoderHUD(int jugador, ScoreManager datos)
    {
        bool activo = datos.PoderActivo(jugador);
        bool disponible = datos.PoderDisponible(jugador);
        float energia = datos.Energia(jugador);
        Image barra = jugador == 0 ? rellenoPoder1 : rellenoPoder2;
        Text porcentaje = jugador == 0 ? energia1 : energia2;
        Text avisoTexto = jugador == 0 ? avisoPoder1 : avisoPoder2;
        GameObject aviso = jugador == 0 ? fondoAviso1 : fondoAviso2;
        Color colorJugador = jugador == 0 ? cianPoder : oro;

        float porcentajeCarga = Mathf.Clamp01(energia / 100f);
        RectTransform barraRect = barra.GetComponent<RectTransform>();
        barraRect.anchorMax = new Vector2(.015f + .97f * porcentajeCarga,.87f);
        barra.color = activo ? oroPoder : colorJugador;
        RectTransform marca = jugador == 0 ? umbralPoder1 : umbralPoder2;
        float xUmbral = .015f + .97f * Mathf.Clamp01(datos.energiaMinima / 100f);
        marca.anchorMin = new Vector2(xUmbral - .005f,.02f);
        marca.anchorMax = new Vector2(xUmbral + .005f,.98f);
        porcentaje.text = "ENERGIA " + Mathf.RoundToInt(energia) + "%";
        porcentaje.color = activo ? oroPoder : colorJugador;

        bool mostrar = activo || disponible;
        if (aviso.activeSelf != mostrar) aviso.SetActive(mostrar);
        if (activo)
        {
            avisoTexto.text = "¡ENERGIA ANDINA!\nPUNTOS x2";
            avisoTexto.color = oroPoder;
        }
        else if (disponible)
        {
            avisoTexto.text = jugador == 0
                ? "¡PRESIONA ESPACIO!\nPODER DISPONIBLE"
                : "¡SHIFT DERECHO!\nPODER DISPONIBLE";
            avisoTexto.color = colorJugador;
        }
    }

    void ReposicionarHud(int jugadores)
    {
        if (panelJugador1 == null || panelJugador2 == null || ultimoModoHUD == jugadores) return;
        ultimoModoHUD = jugadores;
        RectTransform j1 = panelJugador1.GetComponent<RectTransform>();
        RectTransform j2 = panelJugador2.GetComponent<RectTransform>();
        // Con la vista Game al 140%, los paneles quedan dentro de la zona central.
        // En Fit tambien son legibles y no interfieren con las pistas inferiores.
        j1.anchorMin = jugadores == 1 ? new Vector2(.69f,.45f) : new Vector2(.14f,.45f);
        j1.anchorMax = jugadores == 1 ? new Vector2(.86f,.958f) : new Vector2(.31f,.958f);
        j2.anchorMin = new Vector2(.69f,.45f);
        j2.anchorMax = new Vector2(.86f,.958f);
        j1.offsetMin = j1.offsetMax = Vector2.zero;
        j2.offsetMin = j2.offsetMax = Vector2.zero;
    }

    void DetenerVistaPrevia()
    {
        if (selector == null) return;
        var previa = selector.GetComponent<VistaPreviaCanciones>();
        if (previa != null) previa.Detener();
    }
    public void Ocultar()
    {
        DetenerVistaPrevia();
        if(panel!=null) panel.SetActive(false);
    }
    float proximaActualizacionPrevia;
    void Update()
    {
        if (Time.unscaledTime >= proximaActualizacionPrevia && selector != null && panel != null && panel.activeSelf && etiquetasPrevia.Count > 0)
        {
            VistaPreviaCanciones v=selector.GetComponent<VistaPreviaCanciones>();
            proximaActualizacionPrevia = Time.unscaledTime + 0.25f;
            if (v != null) foreach (var par in etiquetasPrevia)
                if (par.Value != null)
                {
                    string nuevoTexto = v.Reproduciendo(par.Key) ? "■ DETENER" : "▶ ESCUCHAR";
                    if (par.Value.text != nuevoTexto) par.Value.text = nuevoTexto;
                }
        }
        if (selector == null || selector.session == null) return;
        bool jugando = selector.session.playing;
        bool dos = selector.cantidadJugadores == 2;
        if (jugando && panelJugador1 == null) CrearPanelesPuntaje();
        if (panelJugador1 == null) return;
        ReposicionarHud(dos ? 2 : 1);
        panelJugador1.SetActive(jugando);
        panelJugador2.SetActive(jugando && dos);
        if (!jugando || ScoreManager.Instance == null) return;

        ScoreManager puntos = ScoreManager.Instance;
        puntos1.text = "PUNTAJE\n" + puntos.Puntaje(0).ToString("D6");
        combo1.text = "COMBO  x" + puntos.Combo(0);
        multi1.text = "MULT.  x" + puntos.Multiplicador(0);
        precision1.text = "PRECISION " + puntos.Precision(0).ToString("0") + "%";
        ActualizarPoderHUD(0, puntos);
        ActualizarRendimientoHUD(0, puntos);
        if (dos)
        {
            puntos2.text = "PUNTAJE\n" + puntos.Puntaje(1).ToString("D6");
            combo2.text = "COMBO  x" + puntos.Combo(1);
            multi2.text = "MULT.  x" + puntos.Multiplicador(1);
            precision2.text = "PRECISION " + puntos.Precision(1).ToString("0") + "%";
            ActualizarPoderHUD(1, puntos);
            ActualizarRendimientoHUD(1, puntos);
        }
    }
}
