using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 33;
    [SerializeField] private float _jumpScale = 100;
    [SerializeField] private float _canceledJumpMultiplier = 0.3f; // как сильно замедляется игрок при досрочном отпускании кнопки прыжка

    private void Start()
    {
        // не в onEnable из-за порядка выполнения
        PlayerInput.Instance.inp.Player.Jump.started += OnJump;
        PlayerInput.Instance.inp.Player.Jump.canceled += OnJump;
    }

    private void OnDestroy()
    {
        // не в onDisable из-за порядка выполнения
        PlayerInput.Instance.inp.Player.Jump.started -= OnJump;
        PlayerInput.Instance.inp.Player.Jump.canceled -= OnJump;
    }

    private void FixedUpdate()
    {
        MoveHandle();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            PlayerForces.Instance.ApplyJumpImpulse(_jumpScale * Vector2.up);
        }
        else if (context.canceled)
        {
            PlayerForces.Instance.MultiplyJumpImpulse(_canceledJumpMultiplier);
        }
    }

    private void MoveHandle() // передвижение (не прыжок)
    {
        Vector2 moveVector = PlayerInput.Instance.inp.Player.Move.ReadValue<Vector2>();

        PlayerForces.Instance.ApplyForce(moveVector * _moveSpeed, ForceMode2D.Force);
    }
}
