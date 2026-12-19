using UnityEngine;
using UnityEngine.EventSystems;

// Joystick fijo en pantalla. Se arrastra la perilla con el mouse o con el dedo.
public class JoystickFijo : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] private RectTransform perilla;
    [SerializeField] private float zonaMuerta = 0.1f;

    // Dirección entre -1 y 1 en cada eje (cero cuando no se toca)
    public Vector2 Direccion { get; private set; }

    private RectTransform fondo;

    private void Awake()
    {
        fondo = GetComponent<RectTransform>();
    }

    private void OnDisable()
    {
        Soltar();
    }

    public void OnPointerDown(PointerEventData evento)
    {
        OnDrag(evento);
    }

    public void OnDrag(PointerEventData evento)
    {
        // Pasa la posición del puntero al espacio local del fondo
        Vector2 punto;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                fondo, evento.position, evento.pressEventCamera, out punto)) return;

        float radio = fondo.rect.width * 0.5f;
        Vector2 valor = Vector2.ClampMagnitude((punto - fondo.rect.center) / radio, 1f);

        Direccion = valor.magnitude < zonaMuerta ? Vector2.zero : valor;
        perilla.anchoredPosition = valor * radio;
    }

    public void OnPointerUp(PointerEventData evento)
    {
        Soltar();
    }

    private void Soltar()
    {
        Direccion = Vector2.zero;
        if (perilla != null) perilla.anchoredPosition = Vector2.zero;
    }
}
