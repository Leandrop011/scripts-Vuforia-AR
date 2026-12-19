using UnityEngine;

public class Cookie : MonoBehaviour
{
    // Evita contar dos veces la misma galleta (Destroy no es inmediato)
    private bool recogida = false;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            if (recogida) return;
            recogida = true;

            // Avisa al contador, si existe en la escena
            if (ControlJuego.Instancia != null)
            {
                ControlJuego.Instancia.GalletaRecogida();
            }

            Destroy(gameObject);
        }
    }
}
