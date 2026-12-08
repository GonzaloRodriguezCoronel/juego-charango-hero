using System.Collections.Generic;
using UnityEngine;

// Elementos ADITIVOS: no mueve camaras, notas, músicos, vídeo ni HUD.
// Una escenografía más llena para 1P y 2P: telares, luces, guirnaldas y brillo.
public class FestivalEscenarioExtra : MonoBehaviour
{
    SongSelect selector;
    GameObject decoracion;
    readonly Dictionary<string, Material> materiales = new Dictionary<string, Material>();
    readonly List<Transform> colgantes = new List<Transform>();
    readonly List<Transform> destellos = new List<Transform>();
    float reloj;

    Material Mat(Color color)
    {
        string clave = ColorUtility.ToHtmlStringRGBA(color);
        Material material;
        if (materiales.TryGetValue(clave, out material)) return material;
        Shader shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Standard");
        material = new Material(shader);
        material.color = color;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        materiales[clave] = material;
        return material;
    }

    Transform Pieza(string nombre, PrimitiveType tipo, Transform padre,
        Vector3 posicion, Vector3 escala, Color color, float giro = 0f)
    {
        var objeto = GameObject.CreatePrimitive(tipo);
        objeto.name = nombre;
        objeto.layer = 14; // La cámara del escenario; no invade carriles.
        objeto.transform.SetParent(padre,false);
        objeto.transform.localPosition = posicion;
        objeto.transform.localScale = escala;
        objeto.transform.localRotation = Quaternion.Euler(0f,0f,giro);
        Collider collider = objeto.GetComponent<Collider>();
        if (collider != null) Destroy(collider);
        var renderer = objeto.GetComponent<Renderer>();
        renderer.sharedMaterial = Mat(color);
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return objeto.transform;
    }

    void Start()
    {
        selector = GetComponent<SongSelect>();
        var escenario = GameObject.Find("EscenarioAndino");
        decoracion = new GameObject("Charango Hero - Festival escenografico adicional 3.0");
        decoracion.layer = 14;
        if (escenario != null) decoracion.transform.SetParent(escenario.transform,false);
        Construir();
        decoracion.SetActive(false);
    }

    void Construir()
    {
        var padre = decoracion.transform;
        var oro = new Color(1f,.77f,.21f);
        var rojo = new Color(.91f,.12f,.22f);
        var turquesa = new Color(.06f,.79f,.85f);
        var violeta = new Color(.49f,.24f,.83f);
        var madera = new Color(.31f,.15f,.11f);
        var azul = new Color(.035f,.11f,.23f);
        Color[] tramas = {rojo,oro,turquesa,new Color(.22f,.79f,.38f),violeta};

        foreach(int lado in new [] {-1,1})
        {
            // Telar vertical, fuera del ángulo donde caen las notas.
            for (int i=0;i<3;i++)
            {
                float x=lado*(12.4f+i*3.9f);
                float z=15.0f+i*6f;
                Pieza("Mastil tejido",PrimitiveType.Cube,padre,
                    new Vector3(x,-.15f,z),new Vector3(.18f,7.0f,.18f),madera);
                Pieza("Bandera aguayo oscura",PrimitiveType.Cube,padre,
                    new Vector3(x+lado*.85f,.3f,z),new Vector3(1.66f,4.5f,.08f),azul);
                for(int q=0;q<7;q++)
                {
                    Color c=tramas[(i+q)%tramas.Length];
                    Pieza("Tejido - color",PrimitiveType.Cube,padre,
                        new Vector3(x+lado*.85f,-1.54f+q*.57f,z-.09f),
                        new Vector3(1.54f,.20f,.10f),c);
                }
                for(int q=0;q<3;q++)
                    Pieza("Chakana - rombo de aguayo",PrimitiveType.Cube,padre,
                        new Vector3(x+lado*.85f,-1f+q*1.24f,z-.16f),
                        new Vector3(.38f,.38f,.05f),oro,45f);
            }

            // LED truss y columnas altas sobre los costados para llenar el fondo.
            for (int i=0;i<3;i++)
            {
                float z=22f+i*9f, x=lado*(9f+i*2.3f);
                Pieza("Columna celeste",PrimitiveType.Cube,padre,
                    new Vector3(x,.9f,z),new Vector3(.17f,9.5f,.18f),turquesa);
                Pieza("Marco superior dorado",PrimitiveType.Cube,padre,
                    new Vector3(x+lado*1.2f,5.55f,z),new Vector3(2.5f,.17f,.20f),oro);
                for(int j=0;j<4;j++)
                {
                    var lampara=Pieza("Lampara luminosa",PrimitiveType.Sphere,padre,
                        new Vector3(x+lado*(j*.68f),5.30f,z-.3f),
                        Vector3.one*.33f,tramas[(i+j)%tramas.Length]);
                    destellos.Add(lampara);
                }
            }

            // Piso de piedra y cenefas lateral. Zona central libre para pistas.
            Pieza("Borde piedra lateral",PrimitiveType.Cube,padre,
                new Vector3(lado*16.2f,-4.55f,29f),
                new Vector3(3f,.30f,25f),madera);
            for(int i=0;i<10;i++)
            {
                float z=18.0f+i*2.4f;
                Pieza("Franja piso festival",PrimitiveType.Cube,padre,
                    new Vector3(lado*16.2f,-4.37f,z),
                    new Vector3(2.65f,.035f,.18f),tramas[i%tramas.Length]);
            }
            // Cuerda de estrellas de fiesta arriba de los laterales, animada.
            Pieza("Cuerda guirnalda",PrimitiveType.Cube,padre,
                new Vector3(lado*14.1f,6.9f,34f),
                new Vector3(.10f,.10f,32f),oro);
            for(int i=0;i<13;i++)
            {
                float z=18f+i*2.5f;
                Color color=tramas[i%tramas.Length];
                var farol=Pieza("Farol fiesta colgante",PrimitiveType.Sphere,padre,
                    new Vector3(lado*14.1f,6.6f,z),Vector3.one*(i%3==0?.5f:.31f),color);
                colgantes.Add(farol);
            }

            // Arcos decorativos similares a una fiesta de los Andes.
            for(int i=0;i<2;i++)
            {
                float x=lado*(11f+i*2.8f);
                float z=48f+i*5f;
                Pieza("Marco arco lateral",PrimitiveType.Cube,padre,
                    new Vector3(x,.1f,z),new Vector3(.35f,9f,.36f),oro);
                Pieza("Remate marco festival",PrimitiveType.Cube,padre,
                    new Vector3(x+lado*1.5f,4.8f,z),new Vector3(3.2f,.24f,.30f),turquesa);
            }
        }
        // Puntos luminosos de fondo. Evitar el centro de la pantalla del logo.
        for(int i=0;i<42;i++)
        {
            float x=(((i*71)%45)-22)*1.15f;
            if(Mathf.Abs(x)<7.8f) continue;
            float y=4f+((i*31)%13)*.62f;
            float z=49f+((i*17)%17);
            var luz=Pieza("Cielo de escenario - punto luminoso",PrimitiveType.Sphere,padre,
                new Vector3(x,y,z),Vector3.one*(.09f+.035f*(i%3)),
                (i%4==0)?oro:(i%4==1?turquesa:new Color(.73f,.70f,1f)));
            destellos.Add(luz);
        }
    }

    void LateUpdate()
    {
        if (decoracion == null || selector == null || selector.session == null) return;
        bool jugando=selector.session.playing;
        if (decoracion.activeSelf != jugando) decoracion.SetActive(jugando);
        if (!jugando) return;
        reloj += Time.deltaTime;
        float energia=1f;
        if(ScoreManager.Instance != null &&
          (ScoreManager.Instance.PoderActivo(0) ||
           (selector.cantidadJugadores==2 && ScoreManager.Instance.PoderActivo(1))))
            energia = 1.19f;
        for(int i=0;i<colgantes.Count;i++)
            if(colgantes[i]!=null)
                colgantes[i].localScale=Vector3.one*(.30f+.045f*Mathf.Sin(reloj*2+i*.6f))*energia;
        for(int i=0;i<destellos.Count;i++)
            if(destellos[i]!=null)
                destellos[i].localScale=Vector3.one*(.25f+.085f*Mathf.Sin(reloj*2.8f+i*.9f))*energia;
    }

    void OnDestroy()
    {
        if (decoracion != null) Destroy(decoracion);
        foreach(var mat in materiales.Values) if(mat!=null) Destroy(mat);
    }
}
