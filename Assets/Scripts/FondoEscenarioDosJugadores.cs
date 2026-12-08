using System.Collections.Generic;
using UnityEngine;

// Conserva el escenario existente y rellena las zonas laterales con decoracion
// tridimensional de festival andino. Funciona igual en 1P y 2P.
public class FondoEscenarioDosJugadores : MonoBehaviour
{
    public SongSelect selector;
    Camera camaraEscenario;
    GameObject decoracion;
    readonly Dictionary<string, Material> materiales = new Dictionary<string, Material>();
    readonly List<Transform> faroles = new List<Transform>();
    float tiempo;

    void Start()
    {
        if (selector == null) selector = GetComponent<SongSelect>();
        BuscarCamara();
        RepararCamara();
        CrearDecoracion();
    }

    void BuscarCamara()
    {
        if (selector == null || selector.session == null) return;
        Transform fondo = selector.session.transform.Find("Background");
        if (fondo != null) camaraEscenario = fondo.GetComponent<Camera>();
        if (camaraEscenario == null)
            Debug.LogWarning("Charango Hero: no encontre la camara Background del escenario.");
    }

    void RepararCamara()
    {
        if (camaraEscenario == null) return;
        if (camaraEscenario.targetTexture != null) camaraEscenario.targetTexture = null;
        camaraEscenario.targetDisplay = 0;
        camaraEscenario.enabled = true;
        camaraEscenario.cullingMask |= 1 << 14;
        camaraEscenario.clearFlags = CameraClearFlags.SolidColor;
        camaraEscenario.backgroundColor = new Color(.075f, .105f, .155f, 1f);
    }

    Material CrearMaterial(Color color)
    {
        string key = ColorUtility.ToHtmlStringRGBA(color);
        Material mat;
        if (materiales.TryGetValue(key, out mat)) return mat;
        Shader shader = Shader.Find("Unlit/Color");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");
        if (shader == null) shader = Shader.Find("Standard");
        mat = new Material(shader);
        mat.color = color;
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        materiales[key] = mat;
        return mat;
    }

    Transform Cubo(string nombre, Transform padre, Vector3 pos, Vector3 escala, Color color, float anguloZ = 0f)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = nombre;
        g.layer = 14; // Solo la camara de escenario. No tapar las pistas.
        g.transform.SetParent(padre, false);
        g.transform.localPosition = pos;
        g.transform.localScale = escala;
        g.transform.localRotation = Quaternion.Euler(0f, 0f, anguloZ);
        Collider col = g.GetComponent<Collider>();
        if (col != null) Destroy(col);
        Renderer render = g.GetComponent<Renderer>();
        render.sharedMaterial = CrearMaterial(color);
        render.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return g.transform;
    }

    Transform Bola(string nombre, Transform padre, Vector3 pos, float radio, Color color)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        g.name = nombre; g.layer = 14;
        g.transform.SetParent(padre,false);
        g.transform.localPosition = pos;
        g.transform.localScale = Vector3.one * radio;
        Collider col = g.GetComponent<Collider>();
        if (col != null) Destroy(col);
        Renderer render = g.GetComponent<Renderer>();
        render.sharedMaterial = CrearMaterial(color);
        render.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return g.transform;
    }

    void Aguayo(Transform root, int lado, float x, float y, float z)
    {
        Transform bandera = new GameObject("Aguayo decorativo " + lado).transform;
        bandera.SetParent(root,false);
        bandera.localPosition = new Vector3(x,y,z);
        Color rojo = new Color(.72f,.13f,.20f);
        Color naranja = new Color(1f,.52f,.16f);
        Color turquesa = new Color(.08f,.70f,.76f);
        Color violeta = new Color(.44f,.23f,.68f);
        Color oro = new Color(.98f,.78f,.23f);
        Cubo("Tela azul profundo",bandera,Vector3.zero,new Vector3(2.0f,3.5f,.12f),new Color(.08f,.16f,.31f));
        Color[] colores = { rojo, naranja, turquesa, oro, violeta, turquesa, naranja, rojo };
        for (int i=0;i<colores.Length;i++)
        {
            float linea = -1.4f + i*.40f;
            Cubo("Franja " + (i+1), bandera,new Vector3(0,linea,-.08f),new Vector3(1.95f,.18f,.06f),colores[i]);
        }
        for (int i=0;i<3;i++)
        {
            Transform diamante = Cubo("Rombo tradicional",bandera,
                new Vector3(0,-.9f+i*.9f,-.17f),new Vector3(.33f,.33f,.04f), oro,45);
        }
        Cubo("Mastil",bandera,new Vector3(-1.12f,0f,0f),new Vector3(.13f,4.4f,.20f),
            new Color(.45f,.26f,.14f));
        Bola("Bola de mastil",bandera,new Vector3(-1.12f,2.3f,0f),.35f,oro);
    }

    void CrearDecoracion()
    {
        Transform escenario = GameObject.Find("EscenarioAndino") != null ?
            GameObject.Find("EscenarioAndino").transform : null;
        decoracion = new GameObject("Charango Hero - Decoracion Andina Extendida");
        decoracion.layer = 14;
        if (escenario != null) decoracion.transform.SetParent(escenario, false);
        Transform raiz = decoracion.transform;
        Color madera = new Color(.36f,.21f,.14f);
        Color oro = new Color(1f,.75f,.26f);
        Color cobre = new Color(.74f,.33f,.19f);
        Color azul = new Color(.08f,.47f,.63f);
        Color turquesa = new Color(.16f,.73f,.71f);
        Color oscuro = new Color(.10f,.17f,.24f);

        // Dos columnas de festival con tejidos; al fondo no tapan notas/video.
        foreach (int lado in new [] {-1,1})
        {
            Aguayo(raiz,lado, lado * 16.8f, 1.5f, 25f);
            Aguayo(raiz,lado, lado * 12.8f, 0.3f, 38f);

            // Columnas talladas y luces laterales para no dejar vacio el horizonte.
            for (int i=0;i<4;i++)
            {
                float z=10f + i * 7.1f;
                float x=lado * (10.3f+i*.65f);
                Cubo("Poste de luces",raiz,new Vector3(x,-2f,z),
                    new Vector3(.24f,4.8f,.24f),madera);
                Cubo("Soporte dorado",raiz,new Vector3(x,.52f,z),
                    new Vector3(.8f,.16f,.8f),oro);
                Transform luz = Bola("Farol encendido",raiz,
                    new Vector3(x,.84f,z),.80f,(i%2==0)?oro:turquesa);
                faroles.Add(luz);
                Cubo("Base farol",raiz,new Vector3(x,-4.3f,z),
                    new Vector3(1.25f,.20f,1.25f),oscuro);
            }
            // Tiras de cintas de color sobre las plataformas, fuera de las notas.
            for (int i=0;i<5;i++)
            {
                Color color = i%3==0 ? oro : i%3==1 ? azul : cobre;
                Cubo("Cinta festival " + i,raiz,
                    new Vector3(lado*(9.3f + i*.82f),-1.85f,30f),
                    new Vector3(.13f,5.5f,.11f),color, lado * (i%2==0 ? 16f:-16f));
            }
            // Dos grupos de marcos decorativos tipo arco en cada lateral.
            for (int i=0;i<2;i++)
            {
                float x=lado * (17.8f + i*3.8f);
                float z=26f + i * 10f;
                Cubo("Arco vertical",raiz,new Vector3(x,-1.1f,z),
                    new Vector3(.23f,6f,.25f),cobre);
                Cubo("Arco remate",raiz,new Vector3(x-lado*1.6f,1.8f,z),
                    new Vector3(3.4f,.20f,.24f),oro);
                for(int j=0;j<4;j++)
                {
                    Bola("Bombilla colgante",raiz,
                        new Vector3(x-lado*(.2f+j*.85f),1.28f,z),
                        .32f,j%2==0 ? oro : turquesa);
                }
            }
        }

        // Silueta de picos al fondo: no sustituye las montanas de la escena.
        for(int i=0;i<12;i++)
        {
            float x=(i-5.5f)*5.4f;
            // Dejar el centro libre para la pantalla del videoclip.
            if(Mathf.Abs(x)<9f) continue;
            float altura=5f+(i%4)*1.3f;
            Cubo("Silueta andina distante",raiz,new Vector3(x,-6.2f,62f),
                new Vector3(5.0f,altura,.9f),new Color(.12f,.20f,.29f));
            Cubo("Cumbre nevada",raiz,new Vector3(x,-6.2f+altura*.48f,61.4f),
                new Vector3(3.4f,.5f,1f),new Color(.60f,.74f,.78f));
        }
        decoracion.SetActive(false);
    }

    void LateUpdate()
    {
        if (camaraEscenario == null) BuscarCamara();
        if (camaraEscenario != null && (camaraEscenario.targetTexture != null || !camaraEscenario.enabled))
            RepararCamara();

        bool partida = selector != null && selector.session != null && selector.session.playing;
        if (decoracion != null && decoracion.activeSelf != partida)
            decoracion.SetActive(partida);
        if (!partida) return;
        tiempo += Time.deltaTime;
        for(int i=0;i<faroles.Count;i++)
        {
            // Un brillo leve y sutil sin crear efectos que tapen las notas.
            float v=1f + .08f * Mathf.Sin(tiempo*2.3f + i*.7f);
            if(faroles[i] != null) faroles[i].localScale = Vector3.one * (.80f*v);
        }
    }

    void OnDestroy()
    {
        if (decoracion != null) Destroy(decoracion);
        foreach (Material m in materiales.Values)
            if (m != null) Destroy(m);
    }
}
