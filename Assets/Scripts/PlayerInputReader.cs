using UnityEngine;

[DefaultExecutionOrder(-10)]
public class PlayerInputReader : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public float ZoomInput { get; private set; }
    public bool SprintHeld { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool AttackPressed { get; private set; }
    public bool InteractPressed { get; private set; }

    private GameInput _gameInput;

    private void Awake()
    {
        _gameInput = new GameInput();
    }

    private void OnEnable()
    {
        _gameInput.Player.Enable();
    }

    private void OnDisable()
    {
        _gameInput.Player.Disable();
    }

    private void Update()
    {
        MoveInput = _gameInput.Player.Move.ReadValue<Vector2>();
        LookInput = _gameInput.Player.Look.ReadValue<Vector2>();
        ZoomInput = _gameInput.Player.Zoom.ReadValue<float>();
        SprintHeld = _gameInput.Player.Sprint.IsPressed();
        JumpPressed = _gameInput.Player.Jump.WasPressedThisFrame();
        AttackPressed = _gameInput.Player.Attack.WasPressedThisFrame();
        InteractPressed = _gameInput.Player.Interact.WasPressedThisFrame();
    }
}