using System.IO;
using UnityEditor;
using UnityEngine;

public static class GenerarMontanasAndinas
{
    private const string RootPath = "Assets/MontanasAndinas";
    private const string GeneratedPath = RootPath + "/Generados";

    [MenuItem("Tools/Charango Hero/Crear montañas andinas 3D")]
    public static void Crear()
    {
        GameObject escenario = GameObject.Find("EscenarioAndino");
        if (escenario == null)
        {
            EditorUtility.DisplayDialog("Charango Hero", "No se encontró EscenarioAndino en la escena. Abre la escena Game e inténtalo otra vez.", "Aceptar");
            return;
        }

        if (!AssetDatabase.IsValidFolder(GeneratedPath))
            AssetDatabase.CreateFolder(RootPath, "Generados");

        Transform anterior = escenario.transform.Find("MontanasAndinas");
        if (anterior != null)
        {
            bool reemplazar = EditorUtility.DisplayDialog("Montañas existentes", "Ya existe MontanasAndinas. ¿Quieres reemplazar ese grupo por la cordillera generada?", "Reemplazar", "Cancelar");
            if (!reemplazar) return;
            Undo.DestroyObjectImmediate(anterior.gameObject);
        }

        GameObject grupo = new GameObject("MontanasAndinas");
        Undo.RegisterCreatedObjectUndo(grupo, "Crear montañas andinas");
        grupo.transform.SetParent(escenario.transform, false);
        grupo.transform.localPosition = Vector3.zero;
        grupo.transform.localRotation = Quaternion.identity;
        grupo.transform.localScale = Vector3.one;
        int capa = LayerMask.NameToLayer("EscenarioAndino");
        if (capa >= 0) grupo.layer = capa;

        Material rocaOscura = MaterialColor("MAT_RocaOscura", new Color(0.24f, 0.22f, 0.26f));
        Material rocaMedia = MaterialColor("MAT_RocaMedia", new Color(0.43f, 0.34f, 0.29f));
        Material rocaClara = MaterialColor("MAT_RocaClara", new Color(0.55f, 0.46f, 0.37f));
        Material nieve = MaterialColor("MAT_NieveAndina", new Color(0.89f, 0.92f, 0.94f));

        // x, y base, z, radio, altura, semilla visual (rotación)
        CrearMontana(grupo.transform, "Pico_Oeste_Lejano", -37f, -5f, 64f, 20f, 27f, 11f, rocaOscura, nieve, capa);
        CrearMontana(grupo.transform, "Pico_Oeste", -23f, -5f, 48f, 18f, 25f, 33f, rocaMedia, nieve, capa);
        CrearMontana(grupo.transform, "Pico_Central", -2f, -7f, 67f, 24f, 34f, 5f, rocaClara, nieve, capa);
        CrearMontana(grupo.transform, "Pico_Este", 20f, -5f, 48f, 19f, 27f, 22f, rocaMedia, nieve, capa);
        CrearMontana(grupo.transform, "Pico_Este_Lejano", 37f, -6f, 64f, 21f, 29f, 43f, rocaOscura, nieve, capa);
        CrearMontana(grupo.transform, "Pico_Fondo_Izquierdo", -13f, -7f, 85f, 23f, 37f, 13f, rocaOscura, nieve, capa);
        CrearMontana(grupo.transform, "Pico_Fondo_Derecho", 13f, -7f, 87f, 25f, 36f, 27f, rocaOscura, nieve, capa);

        AssetDatabase.SaveAssets();
        EditorUtility.SetDirty(grupo);
        Selection.activeGameObject = grupo;
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(escenario.scene);
        EditorUtility.DisplayDialog("Charango Hero", "Cordillera creada. Revisa la vista Game y guarda la escena con Ctrl+S. Si las montañas no se ven, comprueba que la cámara de fondo incluya la capa EscenarioAndino.", "Aceptar");
    }

    private static Material MaterialColor(string nombre, Color color)
    {
        string ruta = GeneratedPath + "/" + nombre + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (material != null) return material;
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Unlit/Color");
        material = new Material(shader);
        material.name = nombre;
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        AssetDatabase.CreateAsset(material, ruta);
        return material;
    }

    private static void CrearMontana(Transform padre, string nombre, float x, float y, float z,
        float radio, float altura, float rotacion, Material roca, Material nieve, int capa)
    {
        GameObject objeto = new GameObject(nombre);
        Undo.RegisterCreatedObjectUndo(objeto, "Crear " + nombre);
        objeto.transform.SetParent(padre, false);
        objeto.transform.localPosition = new Vector3(x, y, z);
        objeto.transform.localRotation = Quaternion.Euler(0f, rotacion, 0f);
        if (capa >= 0) objeto.layer = capa;

        // Malla de ocho caras con una sección rocosa y otra nevada.
        const int lados = 9;
        float[] niveles = { 0f, 0.46f, 0.76f, 1f };
        float[] radios = { 1f, 0.67f, 0.32f, 0f };
        Vector3[] vertices = new Vector3[(lados + 1) * niveles.Length];
        for (int nivel = 0; nivel < niveles.Length; nivel++)
        {
            for (int i = 0; i <= lados; i++)
            {
                float angulo = (i % lados) * Mathf.PI * 2f / lados;
                float irregular = 1f + 0.08f * Mathf.Sin(i * 2.4f + rotacion);
                vertices[nivel * (lados + 1) + i] = new Vector3(
                    Mathf.Cos(angulo) * radio * radios[nivel] * irregular,
                    altura * niveles[nivel],
                    Mathf.Sin(angulo) * radio * radios[nivel] * irregular);
            }
        }
        Mesh mesh = new Mesh { name = "Malla_" + nombre };
        mesh.vertices = vertices;
        int[][] triangulos = { new int[2 * lados * 6], new int[lados * 6] };
        int[] offsets = { 0, 0 };
        for (int nivel = 0; nivel < niveles.Length - 1; nivel++)
        {
            int sub = nivel == 2 ? 1 : 0;
            for (int i = 0; i < lados; i++)
            {
                int a = nivel * (lados + 1) + i;
                int b = a + 1;
                int c = (nivel + 1) * (lados + 1) + i;
                int d = c + 1;
                int p = offsets[sub];
                triangulos[sub][p] = a;
                triangulos[sub][p + 1] = c;
                triangulos[sub][p + 2] = b;
                triangulos[sub][p + 3] = b;
                triangulos[sub][p + 4] = c;
                triangulos[sub][p + 5] = d;
                offsets[sub] += 6;
            }
        }
        mesh.subMeshCount = 2;
        mesh.SetTriangles(triangulos[0], 0);
        mesh.SetTriangles(triangulos[1], 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        string ruta = GeneratedPath + "/" + mesh.name + ".asset";
        AssetDatabase.CreateAsset(mesh, AssetDatabase.GenerateUniqueAssetPath(ruta));
        MeshFilter filtro = objeto.AddComponent<MeshFilter>();
        filtro.sharedMesh = mesh;
        MeshRenderer render = objeto.AddComponent<MeshRenderer>();
        render.sharedMaterials = new[] { roca, nieve };
    }
}
