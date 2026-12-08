using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Decoracion ADITIVA: no cambia camaras, pistas, jugadores, audio ni la escena original.
// Los efectos se dibujan en los margenes laterales y solo aparecen durante la partida.
public class FestivalEscenarioFX : MonoBehaviour
{
    private SongSelect selector;
    private GameObject raiz;
    private Canvas canvas;
    private readonly List<RectTransform> llamas = new List<RectTransform>();
    private readonly List<RawImage> haces = new List<RawImage>();
    private readonly List<RectTransform> destellos = new List<RectTransform>();
    private readonly List<Image> luces = new List<Image>();
    private readonly Color[] tejido = {
        new Color(.84f,.13f,.26f), new Color(1f,.69f,.17f),
        new Color(.11f,.73f,.76f), new Color(.26f,.65f,.34f),
        new Color(.51f,.32f,.78f), new Color(1f,.79f,.23f)
    };
    private float reloj;
    private int modo = -1;

    void Awake() { selector = GetComponent<SongSelect>(); }
    RectTransform Rect(string nombre, Transform padre, Vector2 min, Vector2 max)
    {
        GameObject g = new GameObject(nombre, typeof(RectTransform));
        var r = g.GetComponent<RectTransform>();
        r.SetParent(padre, false); r.anchorMin=min; r.anchorMax=max;
        r.offsetMin=Vector2.zero; r.offsetMax=Vector2.zero;
        return r;
    }
    Image ColorRect(string nombre,Transform padre,Color color,Vector2 min,Vector2 max)
    {
        var r=Rect(nombre,padre,min,max);
        var img=r.gameObject.AddComponent<Image>(); img.color=color; img.raycastTarget=false;
        return img;
    }
    RawImage Textura(string nombre, Transform padre, string recurso, Vector2 min, Vector2 max, Color color)
    {
        var r=Rect(nombre,padre,min,max);
        var img=r.gameObject.AddComponent<RawImage>();
        img.texture=Resources.Load<Texture2D>(recurso);
        img.color=color; img.raycastTarget=false;
        return img;
    }
    void Start()
    {
        raiz = new GameObject("Charango Hero - Luces y tejidos del escenario (solo visual)",
            typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
        raiz.transform.SetParent(null,false);
        canvas = raiz.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder=75; // Debajo de HUD (150) y menus de pausa.
        var scaler=raiz.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1600,900);
        scaler.screenMatchMode=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight=.5f;
        Construir();
        raiz.SetActive(false);
    }
    void Construir()
    {
        foreach(int lado in new[]{-1,1})
        {
            float izquierda=lado==-1?0.003f:.928f;
            float derecha=lado==-1?.072f:.997f;
            // Cenefas geométricas de aguayo que enmarcan el escenario, no las notas.
            ColorRect("Banda textil oscura",canvas.transform,new Color(.024f,.065f,.102f,.65f),
                new Vector2(izquierda,.16f),new Vector2(derecha,.81f));
            for(int i=0;i<12;i++)
            {
                float y=.18f+i*.049f;
                Color c=tejido[i%tejido.Length]; c.a=.72f;
                ColorRect("Franja de tejido boliviano",canvas.transform,c,
                    new Vector2(izquierda+.008f,y),new Vector2(derecha-.008f,y+.010f));
                var rombo=ColorRect("Rombo de aguayo",canvas.transform,
                    new Color(1f,.90f,.52f,.80f),
                    new Vector2(izquierda+.021f,y+.014f),new Vector2(izquierda+.043f,y+.037f));
                rombo.rectTransform.localRotation=Quaternion.Euler(0,0,45);
            }
            // Luminarias de escenario: brillan solo durante las canciones.
            for(int j=0;j<3;j++)
            {
                float x=(lado<0?.067f:.933f);
                float y=.22f+j*.24f;
                var dest=Textura("Destello de reflector andino",canvas.transform,"DestelloFestival",
                    new Vector2(x-.030f,y-.032f),new Vector2(x+.030f,y+.032f),Color.white);
                destellos.Add(dest.rectTransform);
                luces.Add(ColorRect("Centro LED",canvas.transform,
                    j==1?new Color(.16f,.87f,.96f,.85f):new Color(1f,.77f,.25f,.90f),
                    new Vector2(x-.005f,y-.009f),new Vector2(x+.005f,y+.009f)));
            }
            // Fuego lateral del concierto, en las zonas vacías de los extremos.
            for(int j=0;j<2;j++)
            {
                float x=lado<0?.09f:.91f;
                float y=.075f+j*.22f;
                var img=Textura("Antorcha festival - llama animada",canvas.transform,
                    "LlamaFestival",new Vector2(x-.037f,y),new Vector2(x+.037f,y+.175f),
                    new Color(1f,1f,1f,.79f));
                llamas.Add(img.rectTransform);
                ColorRect("Base de antorcha de cobre",canvas.transform,
                    new Color(.69f,.35f,.12f,.95f),new Vector2(x-.023f,y-.012f),new Vector2(x+.023f,y+.009f));
            }
            // Haces suaves en el tercio superior; no tocan la zona de pulsación.
            for(int i=0;i<2;i++)
            {
                float x=lado<0?.105f:.895f;
                float y=.47f;
                var haz=Textura("Haz de luz de escenario",canvas.transform,"LuzFestivalHaz",
                    new Vector2(x-.032f,y),new Vector2(x+.032f,.96f),
                    new Color(1f,1f,1f,.26f));
                haz.rectTransform.localRotation=Quaternion.Euler(0,0,lado*(13f+i*14f));
                haces.Add(haz);
            }
        }
        // Guirnaldas discretas sobre las zonas laterales, sin tapar el vídeo central.
        for(int lado=0;lado<2;lado++)
        for(int i=0;i<10;i++)
        {
            float x= (lado==0 ? .04f : .77f)+i*.019f;
            float y= .87f+.028f*Mathf.Sin(i*.65f);
            Color c=tejido[(i+lado)%tejido.Length]; c.a=.8f;
            ColorRect("Bombilla de fiesta",canvas.transform,c,
                new Vector2(x-.003f,y-.008f),new Vector2(x+.003f,y+.008f));
        }
    }
    void LateUpdate()
    {
        if(raiz==null || selector==null || selector.session==null) return;
        bool partida=selector.session.playing;
        if(raiz.activeSelf!=partida) raiz.SetActive(partida);
        if(!partida) return;
        reloj+=Time.deltaTime;
        // El escenario reacciona al combo y a la Energia Andina sin alterar su logica.
        float intensidad = 1f;
        if (ScoreManager.Instance != null)
        {
            var puntos = ScoreManager.Instance;
            int comboTotal = puntos.Combo(0) +
                (selector.cantidadJugadores == 2 ? puntos.Combo(1) : 0);
            intensidad += Mathf.Clamp(comboTotal / 100f, 0f, .35f);
            if (puntos.PoderActivo(0) || (selector.cantidadJugadores == 2 && puntos.PoderActivo(1)))
                intensidad += .22f;
        }
        for(int i=0;i<llamas.Count;i++)
        {
            var r=llamas[i]; if(r==null) continue;
            float s=intensidad*(1f+.06f*Mathf.Sin(reloj*9f+i*1.7f));
            r.localScale=new Vector3(s,1f+.11f*Mathf.Sin(reloj*6.7f+i),1f);
        }
        for(int i=0;i<haces.Count;i++)
        {
            var h=haces[i]; if(h==null) continue;
            h.color=new Color(1f,1f,1f,Mathf.Min(.39f, (.17f+.08f*Mathf.Sin(reloj*1.3f+i))*intensidad));
        }
        for(int i=0;i<destellos.Count;i++)
        {
            var r=destellos[i]; if(r!=null) r.localScale=Vector3.one*(1f+.19f*Mathf.Sin(reloj*3f+i));
        }
    }
    void OnDestroy(){ if(raiz!=null) Destroy(raiz); }
}
