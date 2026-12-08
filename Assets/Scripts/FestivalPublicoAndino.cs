using UnityEngine;
using UnityEngine.UI;

// Ambiente audiovisual ADITIVO del festival: público boliviano, aguayos y
// banderines en los huecos laterales. No altera la escena, jugadores ni notas.
public class FestivalPublicoAndino : MonoBehaviour
{
    SongSelect selector;
    GameObject fondo;
    RawImage publicoIzq, publicoDer, publicoCentral;
    float tiempo;
    int modo = -1;

    RawImage Panel(string nombre, Transform padre, Texture textura, bool reflejar)
    {
        var g = new GameObject(nombre,typeof(RectTransform),typeof(RawImage));
        g.transform.SetParent(padre,false);
        var img = g.GetComponent<RawImage>();
        img.texture = textura;
        img.color = new Color(1f,1f,1f,.90f);
        img.raycastTarget = false;
        if (reflejar) img.uvRect = new Rect(1f,0f,-1f,1f);
        return img;
    }
    void SetArea(RawImage image, Vector2 min, Vector2 max)
    {
        var r = image.rectTransform;
        r.anchorMin = min;
        r.anchorMax = max;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
        r.localScale = Vector3.one;
    }
    void Start()
    {
        selector = GetComponent<SongSelect>();
        Texture2D recurso = Resources.Load<Texture2D>("PublicoAndinoFestival");
        if (recurso == null)
        {
            Debug.LogWarning("Charango Hero: falta PublicoAndinoFestival.png. Se conserva el escenario sin este adorno.");
            enabled = false;
            return;
        }
        fondo = new GameObject("Charango Hero - Público y festival, solo durante partida",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
        var canvas = fondo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 45; // Pistas y escenario debajo, HUD, menús, pausa y derrota encima.
        CanvasScaler scaler = fondo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600f,900f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = .5f;
        publicoIzq = Panel("Público - lateral izquierdo",fondo.transform,recurso,false);
        publicoDer = Panel("Público - lateral derecho",fondo.transform,recurso,true);
        publicoCentral = Panel("Público - división entre pistas",fondo.transform,recurso,false);
        fondo.SetActive(false);
    }
    void ConfigurarAnchuras(bool multijugador)
    {
        if (multijugador)
        {
            SetArea(publicoIzq,new Vector2(.012f,.02f),new Vector2(.154f,.71f));
            SetArea(publicoDer,new Vector2(.846f,.02f),new Vector2(.988f,.71f));
            SetArea(publicoCentral,new Vector2(.456f,.08f),new Vector2(.544f,.44f));
            publicoCentral.gameObject.SetActive(true);
        }
        else
        {
            SetArea(publicoIzq,new Vector2(.028f,.02f),new Vector2(.318f,.70f));
            SetArea(publicoDer,new Vector2(.716f,.02f),new Vector2(.978f,.70f));
            publicoCentral.gameObject.SetActive(false);
        }
    }
    void LateUpdate()
    {
        if (fondo==null || selector==null || selector.session==null) return;
        bool jugando=selector.session.playing;
        if (fondo.activeSelf!=jugando) fondo.SetActive(jugando);
        if (!jugando) { modo = -1; return; }
        int actual=selector.cantidadJugadores == 2 ? 2 : 1;
        if (modo!=actual) { modo=actual; ConfigurarAnchuras(actual==2); }
        tiempo+=Time.deltaTime;
        float t=.89f+.06f*Mathf.Sin(tiempo*1.18f);
        publicoIzq.color = new Color(1f,1f,1f,t);
        publicoDer.color = new Color(1f,1f,1f,t);
        publicoCentral.color = new Color(1f,1f,1f,.76f);
    }
    void OnDestroy(){ if(fondo!=null) Destroy(fondo); }
}
