using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// Crea las galletas, el control del juego y la interfaz
public static class ConstructorGalletas
{
    // Posiciones (x, z) en el espacio local del escenario
    private static readonly Vector2[] posiciones =
    {
        new Vector2(0f, 1.1f),
        new Vector2(1.1f, 1.1f),
        new Vector2(-1.1f, 1.1f),
        new Vector2(1.1f, 0f),
        new Vector2(-1.1f, 0.1f),
        new Vector2(0f, -1.1f),
        new Vector2(1.1f, -1.1f),
        new Vector2(0f, 0f)
    };

    private const float Tamano = 0.16f;
    private const float Altura = 0.16f;

    public static void Construir(Transform escenario)
    {
        if (escenario == null)
        {
            Debug.LogError("ConstructorGalletas: falta el escenario.");
            return;
        }

        BorrarAnteriores(escenario);
        CrearGalletas(escenario);
        CrearControlEInterfaz(escenario);
    }

    private static void BorrarAnteriores(Transform escenario)
    {
        Transform anterior = escenario.Find("Galletas");
        while (anterior != null)
        {
            Undo.DestroyObjectImmediate(anterior.gameObject);
            anterior = escenario.Find("Galletas");
        }

        // Solo borra de la raíz los objetos que crea este constructor
        foreach (GameObject raiz in escenario.gameObject.scene.GetRootGameObjects())
        {
            bool esControl = raiz.name == "ControlJuego" && raiz.GetComponent<ControlJuego>() != null;
            bool esInterfaz = raiz.name == "Interfaz" && raiz.GetComponent<Canvas>() != null;
            if (esControl || esInterfaz)
            {
                Undo.DestroyObjectImmediate(raiz);
            }
        }
    }

    private static void CrearGalletas(Transform escenario)
    {
        GameObject grupo = new GameObject("Galletas");
        grupo.transform.SetParent(escenario, false);

        Material verde = ConstructorMateriales.Obtener("Galleta", new Color(0.2f, 0.8f, 0.25f));

        GameObject prefab = CrearPrefab(verde);

        for (int i = 0; i < posiciones.Length; i++)
        {
            GameObject galleta = (GameObject)PrefabUtility.InstantiatePrefab(prefab, grupo.transform);
            galleta.name = "Cookie (" + (i + 1) + ")";
            galleta.transform.localPosition = new Vector3(posiciones[i].x, Altura, posiciones[i].y);
        }

        // Al registrar el padre también se deshacen sus hijos
        Undo.RegisterCreatedObjectUndo(grupo, "Crear galletas");
    }

    // Prefab Cookie: esfera con collider y el script Cookie. Todas las galletas salen de aquí.
    private static GameObject CrearPrefab(Material material)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        GameObject modelo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        modelo.name = "Cookie";
        modelo.transform.localScale = Vector3.one * Tamano;
        modelo.GetComponent<Renderer>().sharedMaterial = material;
        // Colisión real (no trigger) para que funcione OnCollisionEnter
        modelo.GetComponent<SphereCollider>().isTrigger = false;
        modelo.AddComponent<Cookie>();

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(modelo, "Assets/Prefabs/Cookie.prefab");
        Object.DestroyImmediate(modelo);
        return prefab;
    }

    private static void CrearControlEInterfaz(Transform escenario)
    {
        // Canvas en la raíz: Vuforia no debe ocultarlo al perder la imagen
        GameObject interfaz = new GameObject("Interfaz", typeof(Canvas), typeof(CanvasScaler));
        interfaz.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler escalador = interfaz.GetComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;

        // Contador arriba a la izquierda
        GameObject fondoContador = CrearFondo("Contador", interfaz.transform, new Vector2(0f, 1f),
            new Vector2(40f, -40f), new Vector2(500f, 100f), 0.55f);
        Text contador = CrearTexto("Texto", fondoContador.transform, "Galletas: 0 / " + posiciones.Length,
            56, Color.white, Vector2.zero, new Vector2(500f, 100f));

        // Aviso centrado abajo
        GameObject aviso = CrearFondo("Aviso", interfaz.transform, new Vector2(0.5f, 0f),
            new Vector2(0f, 60f), new Vector2(900f, 100f), 0.55f);
        CrearTexto("Texto", aviso.transform, "Apunta la cámara a la imagen",
            48, Color.white, Vector2.zero, new Vector2(900f, 100f));
        aviso.SetActive(false);

        // Panel de victoria en el centro
        GameObject panel = CrearFondo("PanelVictoria", interfaz.transform, new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(900f, 360f), 0.75f);
        CrearTexto("Titulo", panel.transform, "¡Ganaste!",
            110, new Color(0.4f, 1f, 0.45f), new Vector2(0f, 60f), new Vector2(900f, 160f));
        CrearTexto("Instruccion", panel.transform, "Presiona R para reiniciar",
            48, Color.white, new Vector2(0f, -90f), new Vector2(900f, 100f));
        panel.SetActive(false);

        ConstructorJoystick.Construir(interfaz, escenario);

        Undo.RegisterCreatedObjectUndo(interfaz, "Crear interfaz");

        // Control del juego, también en la raíz
        GameObject objetoControl = new GameObject("ControlJuego");
        ControlJuego control = objetoControl.AddComponent<ControlJuego>();

        Transform suelo = escenario.Find("Suelo");
        Collider colliderSuelo = suelo != null ? suelo.GetComponent<Collider>() : null;
        if (colliderSuelo == null)
        {
            Debug.LogWarning("ConstructorGalletas: no se encontró el collider de \"Suelo\"; el aviso no funcionará.");
        }

        SerializedObject datos = new SerializedObject(control);
        datos.FindProperty("textoContador").objectReferenceValue = contador;
        datos.FindProperty("aviso").objectReferenceValue = aviso;
        datos.FindProperty("panelVictoria").objectReferenceValue = panel;
        datos.FindProperty("sueloReferencia").objectReferenceValue = colliderSuelo;
        datos.ApplyModifiedPropertiesWithoutUndo(); // el Undo se registra con el objeto completo

        Undo.RegisterCreatedObjectUndo(objetoControl, "Crear control del juego");
    }

    // Rectángulo negro semitransparente anclado a un punto de la pantalla
    private static GameObject CrearFondo(string nombre, Transform padre, Vector2 ancla,
        Vector2 posicion, Vector2 tamano, float opacidad)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        Colocar(objeto, padre, ancla, posicion, tamano);

        Image imagen = objeto.GetComponent<Image>();
        imagen.color = new Color(0f, 0f, 0f, opacidad);
        imagen.raycastTarget = false;
        return objeto;
    }

    private static Text CrearTexto(string nombre, Transform padre, string contenido,
        int tamanoLetra, Color color, Vector2 posicion, Vector2 tamano)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Text));
        Colocar(objeto, padre, new Vector2(0.5f, 0.5f), posicion, tamano);

        Text texto = objeto.GetComponent<Text>();
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.text = contenido;
        texto.fontSize = tamanoLetra;
        texto.color = color;
        texto.alignment = TextAnchor.MiddleCenter;
        texto.horizontalOverflow = HorizontalWrapMode.Overflow;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        texto.raycastTarget = false;
        return texto;
    }

    // Usa el mismo punto como ancla y como pivote
    private static void Colocar(GameObject objeto, Transform padre, Vector2 ancla,
        Vector2 posicion, Vector2 tamano)
    {
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.SetParent(padre, false);
        rect.anchorMin = ancla;
        rect.anchorMax = ancla;
        rect.pivot = ancla;
        rect.sizeDelta = tamano;
        rect.anchoredPosition = posicion;
    }
}
