using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Lê movimento, mira, tiro e dodge (seção 8 da spec + passos 4 e 7).
/// </summary>
public class PlayerInputReader : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] float aimStickDeadzone = 0.25f;

    enum AimSource { Pointer, Stick }

    InputAction move;
    InputAction aimStick;
    InputAction pointerPosition;
    InputAction pointerDelta;
    InputAction shoot;
    InputAction dodge;
    InputAction parry;

    AimSource aimSource = AimSource.Pointer;
    Vector2 lastStickAim = Vector2.right;
    Vector2 lastPointerAim = Vector2.right;

    public event System.Action OnShoot;
    public event System.Action OnDodge;
    public event System.Action OnParry;

    public Vector2 Move => move.ReadValue<Vector2>();

    void Awake()
    {
        move = new InputAction("Move", InputActionType.Value);
        move.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        move.AddBinding("<Gamepad>/leftStick");

        aimStick = new InputAction("AimStick", InputActionType.Value, "<Gamepad>/rightStick");
        pointerPosition = new InputAction("PointerPosition", InputActionType.Value, "<Mouse>/position");
        pointerDelta = new InputAction("PointerDelta", InputActionType.Value, "<Mouse>/delta");
        
        shoot = new InputAction("Shoot", InputActionType.Button, "<Mouse>/leftButton");
        shoot.AddBinding("<Gamepad>/rightTrigger");
        
        dodge = new InputAction("Dodge", InputActionType.Button, "<Keyboard>/space");
        dodge.AddBinding("<Gamepad>/buttonSouth");

        parry = new InputAction("Parry", InputActionType.Button, "<Mouse>/rightButton");
        parry.AddBinding("<Keyboard>/e");
        parry.AddBinding("<Gamepad>/buttonEast");
    }

    void OnEnable()
    {
        move.Enable();
        aimStick.Enable();
        pointerPosition.Enable();
        pointerDelta.Enable();
        shoot.Enable();
        dodge.Enable();
        parry.Enable();
    }

    void OnDisable()
    {
        move.Disable();
        aimStick.Disable();
        pointerPosition.Disable();
        pointerDelta.Disable();
        shoot.Disable();
        dodge.Disable();
        parry.Disable();
    }

    void OnDestroy()
    {
        move.Dispose();
        aimStick.Dispose();
        pointerPosition.Dispose();
        pointerDelta.Dispose();
        shoot.Dispose();
        dodge.Dispose();
        parry.Dispose();
    }

    void Update()
    {
        Vector2 stick = aimStick.ReadValue<Vector2>();
        if (stick.sqrMagnitude >= aimStickDeadzone * aimStickDeadzone)
        {
            aimSource = AimSource.Stick;
            lastStickAim = stick.normalized;
        }
        else if (pointerDelta.ReadValue<Vector2>().sqrMagnitude > 0f)
        {
            aimSource = AimSource.Pointer;
        }

        if (shoot.WasPerformedThisFrame())
            OnShoot?.Invoke();
            
        if (dodge.WasPerformedThisFrame())
            OnDodge?.Invoke();

        if (parry.WasPerformedThisFrame())
            OnParry?.Invoke();
    }

    public Vector2 GetAimDirection(Vector2 origin, Camera cam)
    {
        if (aimSource == AimSource.Stick)
            return lastStickAim;

        Vector3 world = cam.ScreenToWorldPoint(pointerPosition.ReadValue<Vector2>());
        Vector2 toCursor = (Vector2)world - origin;
        if (toCursor.sqrMagnitude > 0.0001f)
            lastPointerAim = toCursor.normalized;
        return lastPointerAim;
    }
}
