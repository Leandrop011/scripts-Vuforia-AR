using UnityEditor;
using UnityEngine;

// Construye el escenario del juego (suelo, paredes y obstáculos) sobre la imagen AR.
// Medidas en el espacio local de "Escenario": 1 unidad = ancho de la imagen.
public static class ConstructorEscenario
{
    const string NombreEscenario = "Escenario";

    const float LadoSuelo = 3f;
    const float AlturaSuelo = 0.02f;      // cara superior del suelo
    const float AltoPared = 0.3f;
    const float GrosorPared = 0.1f;
    const float AltoObstaculo = 0.2f;

    static readonly Color AmarilloClaro = new Color(1f, 0.93f, 0.6f);
    static readonly Color Naranja = new Color(1f, 0.55f, 0.1f);

    public static Transform Construir(Transform imageTarget, float anchoImagen)
    {
        // Si ya existía un escenario, se reemplaza
        Transform previo = imageTarget.Find(NombreEscenario);
        if (previo != null)
            Undo.DestroyObjectImmediate(previo.gameObject);

        Transform escenario = CrearVacio(NombreEscenario, imageTarget);
        escenario.localScale = EscalaCompensada(imageTarget.lossyScale, anchoImagen);

        CrearSuelo(escenario);
        CrearParedes(escenario);
        CrearObstaculos(escenario);

        // Se registra al final: así un solo Undo cubre el escenario con todos sus hijos
        Undo.RegisterCreatedObjectUndo(escenario.gameObject, "Crear Escenario");
        return escenario;
    }

    // Divide por la escala del padre para que la escala final sea igual al ancho de la imagen
    static Vector3 EscalaCompensada(Vector3 escalaPadre, float ancho)
    {
        return new Vector3(ancho / escalaPadre.x, ancho / escalaPadre.y, ancho / escalaPadre.z);
    }

    static void CrearSuelo(Transform escenario)
    {
        Material material = ConstructorMateriales.Obtener("Suelo", AmarilloClaro);
        GameObject suelo = CrearCubo("Suelo", escenario,
            new Vector3(0f, AlturaSuelo / 2f, 0f),
            new Vector3(LadoSuelo, AlturaSuelo, LadoSuelo), material);

        // Collider 10 veces más grueso hacia abajo, para que el jugador no atraviese el suelo.
        // La cara superior no cambia: -4.5 + 10 / 2 = 0.5
        BoxCollider collider = suelo.GetComponent<BoxCollider>();
        collider.size = new Vector3(1f, 10f, 1f);
        collider.center = new Vector3(0f, -4.5f, 0f);
    }

    static void CrearParedes(Transform escenario)
    {
        Transform paredes = CrearVacio("Paredes", escenario);
        Material material = ConstructorMateriales.Obtener("Pared", Naranja);

        // Las paredes van por fuera del borde del suelo
        float borde = LadoSuelo / 2f + GrosorPared / 2f;
        float y = AltoPared / 2f;

        // Norte y sur son más largas para tapar las cuatro esquinas
        Vector3 tamanoLargo = new Vector3(LadoSuelo + 2f * GrosorPared, AltoPared, GrosorPared);
        Vector3 tamanoLateral = new Vector3(GrosorPared, AltoPared, LadoSuelo);

        CrearCubo("ParedNorte", paredes, new Vector3(0f, y, borde), tamanoLargo, material);
        CrearCubo("ParedSur", paredes, new Vector3(0f, y, -borde), tamanoLargo, material);
        CrearCubo("ParedEste", paredes, new Vector3(borde, y, 0f), tamanoLateral, material);
        CrearCubo("ParedOeste", paredes, new Vector3(-borde, y, 0f), tamanoLateral, material);
    }

    // Tres bloques bajos, ubicados en los huecos entre las galletas
    static void CrearObstaculos(Transform escenario)
    {
        Transform obstaculos = CrearVacio("Obstaculos", escenario);
        Material material = ConstructorMateriales.Obtener("Pared", Naranja);
        float y = AlturaSuelo + AltoObstaculo / 2f;

        CrearCubo("Obstaculo1", obstaculos, new Vector3(0.55f, y, 0.55f),
            new Vector3(0.3f, AltoObstaculo, 0.3f), material);
        CrearCubo("Obstaculo2", obstaculos, new Vector3(-0.55f, y, 0.58f),
            new Vector3(0.4f, AltoObstaculo, 0.15f), material);
        CrearCubo("Obstaculo3", obstaculos, new Vector3(0.55f, y, -0.55f),
            new Vector3(0.15f, AltoObstaculo, 0.4f), material);
    }

    static Transform CrearVacio(string nombre, Transform padre)
    {
        Transform nuevo = new GameObject(nombre).transform;
        nuevo.SetParent(padre, false);   // false: posición y rotación local en cero
        return nuevo;
    }

    // CreatePrimitive ya incluye el BoxCollider
    static GameObject CrearCubo(string nombre, Transform padre, Vector3 posicion, Vector3 tamano, Material material)
    {
        GameObject cubo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cubo.name = nombre;
        cubo.transform.SetParent(padre, false);
        cubo.transform.localPosition = posicion;
        cubo.transform.localScale = tamano;
        cubo.GetComponent<Renderer>().sharedMaterial = material;
        return cubo;
    }
}
