using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menú "Juego AR": arma todo el juego dentro del ImageTarget de Vuforia.
// Si Vuforia aún no está en la escena, usa un ImageTarget de prueba
// para poder jugar con la cámara normal.
public static class ConstructorJuegoAR
{
    const string NombrePrueba = "ImageTarget (prueba)";

    [MenuItem("Juego AR/Construir juego")]
    public static void Construir()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Sal del modo Play antes de construir el juego.");
            return;
        }

        Component targetVuforia = BuscarComponente("ImageTargetBehaviour");
        GameObject prueba = GameObject.Find(NombrePrueba);
        Transform imageTarget;
        float ancho = 1f;

        if (targetVuforia != null)
        {
            imageTarget = targetVuforia.transform;
            // Debe estar en la raíz: si es hijo de ARCamera se movería con ella
            if (imageTarget.parent != null) Undo.SetTransformParent(imageTarget, null, "Sacar ImageTarget");
            AsignarMarcador(targetVuforia);
            ancho = LeerAncho(targetVuforia);
            if (prueba != null) Undo.DestroyObjectImmediate(prueba);
        }
        else
        {
            if (prueba == null)
            {
                prueba = new GameObject(NombrePrueba);
                Undo.RegisterCreatedObjectUndo(prueba, "Crear ImageTarget de prueba");
            }
            imageTarget = prueba.transform;
        }

        // 1. Escenario, 2. Personaje, 3. Galletas e interfaz
        Transform escenario = ConstructorEscenario.Construir(imageTarget, ancho);
        ConstructorPersonaje.Construir(escenario);
        ConstructorGalletas.Construir(escenario);

        PrepararCamaras();

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(escenario.gameObject.scene);
        EditorSceneManager.SaveOpenScenes();

        Debug.Log(targetVuforia != null
            ? "Juego AR construido sobre el ImageTarget de Vuforia (ancho " + ancho + ")."
            : "Juego construido en modo de prueba, sin Vuforia. Cuando agregues ARCamera e ImageTarget, vuelve a ejecutar Juego AR > Construir juego.");
    }

    // Si el ImageTarget es "From Image" y no tiene imagen, usa Assets/Marcador/MarcadorAR.jpg.
    // Si ya elegiste otra imagen o una base de datos de Vuforia, no cambia nada.
    static void AsignarMarcador(Component target)
    {
        const string ruta = "Assets/Marcador/MarcadorAR.jpg";
        const int tipoDesdeImagen = 3;

        SerializedObject datos = new SerializedObject(target);
        SerializedProperty tipo = datos.FindProperty("mImageTargetType");
        SerializedProperty textura = datos.FindProperty("mRuntimeTexture");
        if (tipo == null || textura == null) return;
        if (tipo.intValue != tipoDesdeImagen || textura.objectReferenceValue != null) return;

        // Vuforia necesita una textura legible y sin comprimir (RGBA32)
        TextureImporter importador = AssetImporter.GetAtPath(ruta) as TextureImporter;
        if (importador == null) return;
        importador.isReadable = true;
        importador.mipmapEnabled = false;
        importador.npotScale = TextureImporterNPOTScale.None;
        TextureImporterPlatformSettings ajustes = importador.GetDefaultPlatformTextureSettings();
        ajustes.format = TextureImporterFormat.RGBA32;
        importador.SetPlatformTextureSettings(ajustes);
        importador.SaveAndReimport();

        Texture2D imagen = AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
        float proporcion = (float)imagen.height / imagen.width;
        textura.objectReferenceValue = imagen;
        datos.FindProperty("mTrackableName").stringValue = "MarcadorAR";
        datos.FindProperty("mWidth").floatValue = 1f;
        datos.FindProperty("mHeight").floatValue = proporcion;
        datos.FindProperty("mAspectRatio").floatValue = proporcion;
        datos.ApplyModifiedProperties();
    }

    // Con ARCamera se apaga la Main Camera para no tener dos cámaras ni dos AudioListener.
    static void PrepararCamaras()
    {
        Component vuforia = BuscarComponente("VuforiaBehaviour");
        foreach (Camera camara in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
        {
            if (camara.name != "Main Camera") continue;
            Undo.RecordObject(camara.gameObject, "Preparar cámara");
            Undo.RecordObject(camara.transform, "Preparar cámara");
            camara.gameObject.SetActive(vuforia == null);
            if (vuforia == null)
            {
                camara.transform.position = new Vector3(0f, 3.6f, -2.6f);
                camara.transform.LookAt(Vector3.zero);
            }
        }
    }

    // Se busca por nombre para que el proyecto compile aunque Vuforia no esté instalado.
    static Component BuscarComponente(string nombreTipo)
    {
        foreach (MonoBehaviour c in UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
            if (c != null && c.GetType().Name == nombreTipo) return c;
        return null;
    }

    // Ancho de la imagen en unidades de Unity (ImageTargetBehaviour.GetSize()).
    static float LeerAncho(Component target)
    {
        try
        {
            MethodInfo metodo = target.GetType().GetMethod("GetSize", Type.EmptyTypes);
            object valor = metodo != null ? metodo.Invoke(target, null) : null;
            if (valor is Vector2 v2 && v2.x > 0f) return v2.x;
            if (valor is Vector3 v3 && v3.x > 0f) return v3.x;
        }
        catch (Exception e)
        {
            Debug.LogWarning("No se pudo leer el tamaño de la imagen: " + e.Message);
        }

        // Alternativa: medir la vista previa de la imagen.
        MeshFilter malla = target.GetComponent<MeshFilter>();
        if (malla != null && malla.sharedMesh != null)
        {
            float x = malla.sharedMesh.bounds.size.x * target.transform.lossyScale.x;
            if (x > 0f) return x;
        }
        return 1f;
    }
}
