using UnityEngine;
using UnityEngine.InputSystem;

// Mueve al jugador sobre el escenario, aunque la imagen esté girada o escalada.
// Las medidas están en unidades del escenario (1 = ancho de la imagen).
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class MovimientoJugador : MonoBehaviour
{
    [SerializeField] private float velocidad = 1.2f;
    [SerializeField] private float velocidadGiro = 720f; // grados por segundo
    [SerializeField] private float gravedad = 9.81f;
    [SerializeField] private float alturaSalto = 0.15f;  // menor que las paredes (0.3)
    [SerializeField] private float margenSuelo = 0.04f;
    [SerializeField] private float alturaCaida = -1f;

    [SerializeField] private JoystickFijo joystick;      // joystick en pantalla (opcional)

    private Rigidbody rb;
    private CapsuleCollider capsula;
    private Vector3 posicionInicial;
    private Vector2 entrada;
    private bool quiereSaltar;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsula = GetComponent<CapsuleCollider>();
        posicionInicial = transform.localPosition;

        rb.useGravity = false; // usamos nuestra propia gravedad
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // Sin fricción para no quedarse pegado a las paredes
        capsula.material.dynamicFriction = 0f;
        capsula.material.staticFriction = 0f;
        capsula.material.frictionCombine = PhysicsMaterialCombine.Minimum;
    }

    private void Update()
    {
        LeerEntrada();
    }

    private void FixedUpdate()
    {
        // Vuforia desactiva el collider cuando pierde la imagen
        if (!capsula.enabled)
        {
            Congelar();
            return;
        }

        if (rb.isKinematic)
        {
            rb.isKinematic = false;
            rb.linearVelocity = Vector3.zero;
        }

        if (transform.localPosition.y < alturaCaida)
        {
            VolverAlInicio();
            return;
        }

        Mover();
    }

    private void LeerEntrada()
    {
        entrada = Vector2.zero;

        Keyboard teclado = Keyboard.current;
        if (teclado != null)
        {
            if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) entrada.y += 1f;
            if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) entrada.y -= 1f;
            if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) entrada.x += 1f;
            if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) entrada.x -= 1f;
            if (teclado.spaceKey.wasPressedThisFrame) quiereSaltar = true;
        }

        Gamepad mando = Gamepad.current;
        if (mando != null)
        {
            entrada += mando.leftStick.ReadValue();
            if (mando.buttonSouth.wasPressedThisFrame) quiereSaltar = true;
        }

        // Joystick en pantalla: se maneja con el mouse o con el dedo
        if (joystick != null) entrada += joystick.Direccion;

        // Evita ir más rápido en diagonal
        entrada = Vector2.ClampMagnitude(entrada, 1f);
    }

    private void Mover()
    {
        Transform escenario = transform.parent;
        if (escenario == null) return;

        Vector3 arriba = escenario.up;
        float escala = escenario.lossyScale.x;
        Vector3 direccion = CalcularDireccion(escenario);

        // Velocidad vertical: la que ya tenía, menos la gravedad
        float vertical = Vector3.Dot(rb.linearVelocity, arriba);
        vertical -= gravedad * escala * Time.fixedDeltaTime;

        if (quiereSaltar && TocaSuelo(arriba, escala))
        {
            // v = raíz(2 * g * h)
            vertical = Mathf.Sqrt(2f * gravedad * alturaSalto) * escala;
        }
        quiereSaltar = false;

        rb.linearVelocity = direccion * (velocidad * escala) + arriba * vertical;
        Girar(escenario, direccion);
    }

    // Convierte la entrada en una dirección sobre el plano del escenario, vista desde la cámara
    private Vector3 CalcularDireccion(Transform escenario)
    {
        Vector3 arriba = escenario.up;
        Vector3 adelante = escenario.forward;

        Camera camara = Camera.main;
        if (camara != null)
        {
            Vector3 frente = Vector3.ProjectOnPlane(camara.transform.forward, arriba);
            Vector3 arribaPantalla = Vector3.ProjectOnPlane(camara.transform.up, arriba);

            // Si la cámara mira de frente a la imagen, "frente" casi desaparece y se usa
            // el "arriba" de la cámara. Los dos nunca son cero a la vez.
            bool usarFrente = frente.sqrMagnitude > arribaPantalla.sqrMagnitude;
            adelante = (usarFrente ? frente : arribaPantalla).normalized;
        }

        Vector3 derecha = Vector3.Cross(arriba, adelante);
        return derecha * entrada.x + adelante * entrada.y;
    }

    // Gira solo sobre el eje Y local: la cápsula siempre queda erguida en el escenario
    private void Girar(Transform escenario, Vector3 direccion)
    {
        float angulo = transform.localEulerAngles.y;

        if (direccion.sqrMagnitude > 0.01f)
        {
            Vector3 local = escenario.InverseTransformDirection(direccion);
            float objetivo = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            angulo = Mathf.MoveTowardsAngle(angulo, objetivo, velocidadGiro * Time.fixedDeltaTime);
        }

        transform.localRotation = Quaternion.Euler(0f, angulo, 0f);
    }

    // Rayo desde el centro de la cápsula hacia el suelo (ignora los triggers)
    private bool TocaSuelo(Vector3 arriba, float escala)
    {
        float mitadAltura = capsula.height * 0.5f * transform.lossyScale.y;
        float distancia = mitadAltura + margenSuelo * escala;
        return Physics.Raycast(transform.position, -arriba, distancia,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    private void Congelar()
    {
        quiereSaltar = false;
        if (rb.isKinematic) return; // a un cuerpo kinematic no se le asigna velocidad

        rb.linearVelocity = Vector3.zero;
        rb.isKinematic = true;
    }

    private void VolverAlInicio()
    {
        quiereSaltar = false;
        rb.linearVelocity = Vector3.zero;
        transform.localPosition = posicionInicial;
        transform.localRotation = Quaternion.identity;
    }
}
