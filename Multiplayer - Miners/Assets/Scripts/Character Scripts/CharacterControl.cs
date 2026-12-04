using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterControl : MonoBehaviour
{
    public Vector2 moveInput { get; private set; }
    public Vector2 attackInput { get; private set; }
    
    private Inputs _inputs;

    private void Awake()
    {
        _inputs = new Inputs();

        _inputs.Player.Movement.performed += OnMove;
        _inputs.Player.Movement.canceled += OnMove;

        _inputs.Player.Attack.performed += OnAttack;
        _inputs.Player.Attack.canceled += OnAttack;
    }

    public void SetLocalInputEnabled(bool enabled)
    {
        if (enabled)
            _inputs.Player.Enable();
        else
        {
            _inputs.Player.Disable();
            moveInput = Vector2.zero;
            attackInput = Vector2.zero;
        }
    }

    public void SetNetworkInput(Vector2 movement, Vector2 attack)
    {
        moveInput = movement;
        attackInput = attack;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
        
    }

    private void OnAttack(InputAction.CallbackContext ctx)
    {
        attackInput = ctx.ReadValue<Vector2>();
    }

    private void OnDestroy()
    {
        _inputs?.Dispose();
    }
}
