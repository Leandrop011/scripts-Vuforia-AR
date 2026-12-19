using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Crea el joystick en pantalla, el EventSystem y los conecta con el jugador
public static class ConstructorJoystick
{
    private const string RutaCirculo = "Assets/Sprites/Circulo.png";

    public static void Construir(GameObject interfaz, Transform escenario)
    {
        // El Canvas necesita un GraphicRaycaster para recibir toques
        if (interfaz.GetComponent<GraphicRaycaster>() == null)
            interfaz.AddComponent<GraphicRaycaster>();

        Sprite circulo = CargarCirculo();

        // Fondo abajo a la izquierda: es la zona que recibe el toque
        RectTransform fondo = CrearImagen("Joystick", interfaz.transform, circulo,
            new Color(1f, 1f, 1f, 0.35f), 300f, true);
        fondo.anchorMin = fondo.anchorMax = Vector2.zero;
        fondo.anchoredPosition = new Vector2(230f, 230f);

        // Perilla en el centro del fondo
        RectTransform perilla = CrearImagen("Perilla", fondo, circulo,
            new Color(0.05f, 0.4f, 0.85f, 0.95f), 130f, false);

        JoystickFijo joystick = fondo.gameObject.AddComponent<JoystickFijo>();
        Asignar(joystick, "perilla", perilla);

        Transform jugador = escenario.Find("Jugador");
        if (jugador != null)
            Asignar(jugador.GetComponent<MovimientoJugador>(), "joystick", joystick);

        CrearEventSystem();
    }

    // El EventSystem envía los clics y toques a la interfaz (Input System nuevo)
    private static void CrearEventSystem()
    {
        if (Object.FindAnyObjectByType<EventSystem>() != null) return;
        GameObject objeto = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        Undo.RegisterCreatedObjectUndo(objeto, "Crear EventSystem");
    }

    private static Sprite CargarCirculo()
    {
        TextureImporter importador = AssetImporter.GetAtPath(RutaCirculo) as TextureImporter;
        if (importador != null && (importador.textureType != TextureImporterType.Sprite
            || importador.spriteImportMode != SpriteImportMode.Single))
        {
            importador.textureType = TextureImporterType.Sprite;
            importador.spriteImportMode = SpriteImportMode.Single;
            importador.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(RutaCirculo);
    }

    private static RectTransform CrearImagen(string nombre, Transform padre, Sprite sprite,
        Color color, float tamano, bool recibeToques)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.SetParent(padre, false);
        rect.sizeDelta = new Vector2(tamano, tamano);

        Image imagen = objeto.GetComponent<Image>();
        imagen.sprite = sprite;
        imagen.color = color;
        imagen.raycastTarget = recibeToques;
        return rect;
    }

    private static void Asignar(Object destino, string campo, Object valor)
    {
        SerializedObject datos = new SerializedObject(destino);
        datos.FindProperty(campo).objectReferenceValue = valor;
        datos.ApplyModifiedPropertiesWithoutUndo();
    }
}
