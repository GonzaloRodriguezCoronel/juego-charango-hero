using UnityEngine;

// En el ZIP recibido habia escenario, montanas y video, pero NO habia modelos
// de musicos. Este complemento crea cuatro musicos estilizados con charangos
// y aguayos sobre la plataforma existente, sin sustituir la escena original.
public class EscenarioMusicosAndinos : MonoBehaviour
{
    const int CapaEscenario = 14;
    Material piel, pelo, sombrero, rojo, azul, mostaza, naranja, blanco, madera, verde, noche;
    Transform[] interpretes;

    public static void InstalarSiFalta()
    {
        GameObject original = GameObject.Find("EscenarioAndino");
        if (original == null) return;
        if (original.transform.Find("Musicos Festival Charango Hero") != null) return;
        GameObject root = new GameObject("Musicos Festival Charango Hero");
        root.layer = CapaEscenario;
        root.transform.SetParent(original.transform, false);
        root.AddComponent<EscenarioMusicosAndinos>();
    }

    Material Mat(Color color)
    {
        Shader s = Shader.Find("Unlit/Color");
        if (s == null) s = Shader.Find("Standard");
        Material m = new Material(s);
        m.color = color;
        return m;
    }
    GameObject Forma(string nombre, PrimitiveType tipo, Transform parent, Vector3 pos, Vector3 escala, Material mat, Vector3 rot)
    {
        GameObject g = GameObject.CreatePrimitive(tipo);
        g.name = nombre;
        g.layer = CapaEscenario;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(rot);
        g.transform.localScale = escala;
        Collider c = g.GetComponent<Collider>();
        if (c != null) Destroy(c);
        Renderer r = g.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
        return g;
    }
    void Awake()
    {
        piel=Mat(new Color(.68f,.39f,.23f));
        pelo=Mat(new Color(.10f,.075f,.075f));
        sombrero=Mat(new Color(.30f,.20f,.12f));
        rojo=Mat(new Color(.77f,.16f,.17f));
        azul=Mat(new Color(.12f,.45f,.74f));
        mostaza=Mat(new Color(.92f,.61f,.17f));
        naranja=Mat(new Color(.90f,.36f,.14f));
        blanco=Mat(new Color(.91f,.83f,.60f));
        madera=Mat(new Color(.59f,.34f,.12f));
        verde=Mat(new Color(.13f,.58f,.45f));
        noche=Mat(new Color(.12f,.12f,.20f));
        // DOS plataformas laterales visibles en la camara del escenario.
        // El centro queda libre para la pantalla de video y el carril.
        TarimaLateral(-8.75f, 16.8f);
        TarimaLateral( 8.75f, 16.8f);
        interp(0, -10.0f, 17.0f, rojo, mostaza);
        interp(1, -7.15f, 17.6f, azul, rojo);
        interp(2,  7.15f, 17.6f, mostaza, azul);
        interp(3,  10.0f, 17.0f, rojo, verde);
        Alfombra(-8.65f, 16.6f);
        Alfombra( 8.65f, 16.6f);
    }
    void interp(int index, float x, float z, Material poncho, Material franja)
    {
        GameObject g=new GameObject("Musico andino " + (index+1));
        g.layer = CapaEscenario;
        g.transform.SetParent(transform,false);
        g.transform.localPosition = new Vector3(x,0,z);
        Transform t=g.transform;
        if(interpretes==null) interpretes=new Transform[4];
        interpretes[index]=t;
        Forma("Pantalon izquierdo",PrimitiveType.Cylinder,t,new Vector3(-.17f,-2.1f,0),new Vector3(.13f,.34f,.13f),noche,Vector3.zero);
        Forma("Pantalon derecho",PrimitiveType.Cylinder,t,new Vector3(.17f,-2.1f,0),new Vector3(.13f,.34f,.13f),noche,Vector3.zero);
        Forma("Poncho",PrimitiveType.Cube,t,new Vector3(0,-1.28f,0),new Vector3(.76f,.99f,.30f),poncho,Vector3.zero);
        Forma("Banda aguayo 1",PrimitiveType.Cube,t,new Vector3(0,-1.36f,-.17f),new Vector3(.76f,.11f,.012f),franja,Vector3.zero);
        Forma("Banda aguayo 2",PrimitiveType.Cube,t,new Vector3(0,-1.54f,-.17f),new Vector3(.76f,.08f,.012f),blanco,Vector3.zero);
        Forma("Brazo izquierdo",PrimitiveType.Cylinder,t,new Vector3(-.50f,-1.25f,-.08f),new Vector3(.125f,.42f,.125f),poncho,new Vector3(0,0,-32));
        Forma("Brazo derecho",PrimitiveType.Cylinder,t,new Vector3(.48f,-1.25f,-.08f),new Vector3(.125f,.42f,.125f),poncho,new Vector3(0,0,32));
        Forma("Cuello",PrimitiveType.Cylinder,t,new Vector3(0,-.72f,0),new Vector3(.13f,.18f,.13f),piel,Vector3.zero);
        Forma("Cabeza",PrimitiveType.Sphere,t,new Vector3(0,-.48f,-.03f),new Vector3(.40f,.48f,.35f),piel,Vector3.zero);
        Forma("Cabello",PrimitiveType.Sphere,t,new Vector3(0,-.26f,0),new Vector3(.43f,.18f,.38f),pelo,Vector3.zero);
        Forma("Ala sombrero",PrimitiveType.Cylinder,t,new Vector3(0,-.18f,0),new Vector3(.43f,.035f,.43f),sombrero,Vector3.zero);
        Forma("Copa sombrero",PrimitiveType.Cylinder,t,new Vector3(0,.02f,0),new Vector3(.22f,.19f,.22f),sombrero,Vector3.zero);
        // Charango pequeno con caja, mastil y clavijas (visto desde la camara frontal).
        Forma("Caja charango",PrimitiveType.Sphere,t,new Vector3(.08f,-1.25f,-.33f),new Vector3(.33f,.26f,.11f),madera,Vector3.zero);
        Forma("Tapa charango",PrimitiveType.Sphere,t,new Vector3(.08f,-1.25f,-.45f),new Vector3(.26f,.21f,.018f),mostaza,Vector3.zero);
        Forma("Boca charango",PrimitiveType.Cylinder,t,new Vector3(.08f,-1.25f,-.48f),new Vector3(.046f,.009f,.046f),noche,new Vector3(90,0,0));
        Forma("Mastil",PrimitiveType.Cube,t,new Vector3(.42f,-1.08f,-.34f),new Vector3(.66f,.105f,.08f),madera,new Vector3(0,0,28));
        Forma("Clavijero",PrimitiveType.Cube,t,new Vector3(.72f,-.89f,-.34f),new Vector3(.18f,.15f,.1f),madera,new Vector3(0,0,28));
    }
    void TarimaLateral(float x, float z)
    {
        // Tarima de madera y bordes de escenario del concierto andino.
        Forma("Tarima lateral - tabla",PrimitiveType.Cube,transform,
            new Vector3(x,-2.80f,z),new Vector3(8.4f,.30f,5.2f),madera,Vector3.zero);
        Forma("Tarima lateral - cubierta",PrimitiveType.Cube,transform,
            new Vector3(x,-2.62f,z),new Vector3(8.35f,.07f,5.1f),blanco,Vector3.zero);
        for (int i=0; i<7; i++)
        {
            float dz = -2.1f + i * .70f;
            Forma("Tarima - linea de madera",PrimitiveType.Cube,transform,
                new Vector3(x,-2.575f,z+dz),new Vector3(8.35f,.018f,.035f),sombrero,Vector3.zero);
        }
        Forma("Faldon de escenario",PrimitiveType.Cube,transform,
            new Vector3(x,-3.13f,z-2.60f),new Vector3(8.45f,.40f,.13f),noche,Vector3.zero);
        // Pilares y lamparas laterales como en la referencia del escenario original.
        float extremo = x < 0 ? x-3.7f : x+3.7f;
        Forma("Torre de luces",PrimitiveType.Cylinder,transform,
            new Vector3(extremo,-.35f,z+1.3f),new Vector3(.075f,2.45f,.075f),noche,Vector3.zero);
        for (int i=0;i<3;i++)
            Forma("Lampara dorada",PrimitiveType.Sphere,transform,
                new Vector3(extremo,-2.12f,z-1.65f+i*1.7f),new Vector3(.22f,.22f,.22f),mostaza,Vector3.zero);
    }

    void Alfombra(float x, float z)
    {
        Forma("Aguayo - base",PrimitiveType.Cube,transform,new Vector3(x,-2.47f,z),new Vector3(3.0f,.035f,2.1f),madera,Vector3.zero);
        for(int i=0;i<8;i++)
        {
            Material m=(i%4==0)?azul:((i%4==1)?mostaza:((i%4==2)?rojo:verde));
            Forma("Aguayo - franja",PrimitiveType.Cube,transform,new Vector3(x-1.32f+i*.38f,-2.44f,z),new Vector3(.17f,.012f,2.1f),m,Vector3.zero);
        }
    }
    void Update()
    {
        // Movimiento sutil de concierto sin depender del audio ni del modo de juego.
        if(interpretes==null) return;
        for(int i=0;i<interpretes.Length;i++)
            if(interpretes[i]!=null)
                interpretes[i].localRotation=Quaternion.Euler(0f, Mathf.Sin(Time.time*1.6f+i)*4f, Mathf.Sin(Time.time*1.8f+i)*1.6f);
    }
    void OnDestroy()
    {
        Material[] mats={piel,pelo,sombrero,rojo,azul,mostaza,naranja,blanco,madera,verde,noche};
        foreach(Material m in mats) if(m!=null) Destroy(m);
    }
}
