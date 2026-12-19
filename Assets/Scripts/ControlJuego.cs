using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Cuenta las galletas, actualiza la interfaz y permite reiniciar
public class ControlJuego : MonoBehaviour
{
    // Acceso sencillo desde las galletas
    public static ControlJuego Instancia { get; private set; }

    [SerializeField] private Text textoContador;
    [SerializeField] private GameObject aviso;
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private Collider sueloReferencia;

    private int total = 0;
    private int recogidas = 0;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    void Start()
    {
        // Cuenta todas las galletas de la escena, también las inactivas
        foreach (GameObject raiz in gameObject.scene.GetRootGameObjects())
        {
            total += raiz.GetComponentsInChildren<Cookie>(true).Length;
        }

        if (panelVictoria != null) panelVictoria.SetActive(false);
        ActualizarContador();
    }

    void Update()
    {
        // Vuforia desactiva el collider del suelo cuando pierde la imagen
        bool imagenPerdida = sueloReferencia != null && !sueloReferencia.enabled;
        if (aviso != null && aviso.activeSelf != imagenPerdida)
        {
            aviso.SetActive(imagenPerdida);
        }

        // Keyboard.current es null si no hay teclado (por ejemplo, en un celular)
        Keyboard teclado = Keyboard.current;
        if (teclado != null && teclado.rKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // La llama cada galleta cuando el jugador la toca
    public void GalletaRecogida()
    {
        recogidas++;
        ActualizarContador();

        if (recogidas >= total && panelVictoria != null)
        {
            panelVictoria.SetActive(true);
        }
    }

    private void ActualizarContador()
    {
        if (textoContador != null)
        {
            textoContador.text = "Galletas: " + recogidas + " / " + total;
        }
    }
}
