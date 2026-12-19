using UnityEditor;
using UnityEngine;

// Crea al jugador (cápsula negra con dos ojos) dentro del escenario.
public static class ConstructorPersonaje
{
    private const string Nombre = "Jugador";

    public static GameObject Construir(Transform escenario)
    {
        BorrarAnterior(escenario);

        // La cápsula de Unity ya trae su CapsuleCollider
        GameObject jugador = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        Undo.RegisterCreatedObjectUndo(jugador, "Crear Jugador");
        jugador.name = Nombre;
        jugador.tag = "Player";

        jugador.transform.SetParent(escenario, false);
        jugador.transform.localPosition = new Vector3(-0.9f, 0.27f, -0.9f);
        jugador.transform.localRotation = Quaternion.identity;
        jugador.transform.localScale = Vector3.one * 0.25f;

        jugador.GetComponent<Renderer>().sharedMaterial =
            ConstructorMateriales.Obtener("Jugador", Color.black, 0.5f);

        Rigidbody rb = jugador.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.None;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        jugador.AddComponent<MovimientoJugador>();

        // Los ojos indican el frente (+Z local)
        Material blanco = ConstructorMateriales.Obtener("Ojos", Color.white);
        CrearOjo(jugador.transform, "OjoIzquierdo", -0.18f, blanco);
        CrearOjo(jugador.transform, "OjoDerecho", 0.18f, blanco);

        return jugador;
    }

    private static void CrearOjo(Transform jugador, string nombre, float x, Material material)
    {
        GameObject ojo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ojo.name = nombre;
        Object.DestroyImmediate(ojo.GetComponent<Collider>()); // es solo visual

        ojo.transform.SetParent(jugador, false);
        ojo.transform.localPosition = new Vector3(x, 0.7f, 0.4f);
        ojo.transform.localScale = Vector3.one * 0.2f;
        ojo.GetComponent<Renderer>().sharedMaterial = material;
    }

    // Recorre al revés porque se borran hijos durante el bucle
    private static void BorrarAnterior(Transform escenario)
    {
        for (int i = escenario.childCount - 1; i >= 0; i--)
        {
            GameObject hijo = escenario.GetChild(i).gameObject;
            if (hijo.name == Nombre) Undo.DestroyObjectImmediate(hijo);
        }
    }
}
