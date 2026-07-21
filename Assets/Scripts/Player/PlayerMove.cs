using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// обрабатывает движение, обрабатывает прыжок и хранит параметры управления игрока
/// </summary>
public class PlayerMove : MonoBehaviour
{
    public static PlayerMove Instance { get; private set; }

    [SerializeField] private float _moveSpeed = 33;
    [SerializeField] private float _jumpScale = 20;
    [SerializeField] private float _canceledJumpMultiplier = 0.3f; // какая часть импульса прыжка остается при досрочном отпускании кнопки прыжка

    private bool _isJustJump;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // не в onEnable из-за порядка выполнения
        PlayerInput.Instance.inp.Player.Jump.canceled += CancelJump;
    }

    private void OnDestroy()
    {
        // не в onDisable из-за порядка выполнения
        PlayerInput.Instance.inp.Player.Jump.canceled -= CancelJump;
    }

    private void FixedUpdate()
    {
        if (PlayerComfortJump.Instance.IsMustJump && PlayerComfortJump.Instance.IsCanJump && !_isJustJump)
        {
            // Debug.Log($"Coyote = {PlayerComfortJump.Instance._coyoteTimeCounter}");
            // Debug.Log($"Grounded = {PlayerPhysics.Instance.IsGrounded()}");

            StartJump();
        }
        else if (_isJustJump)
        {
            PlayerComfortJump.Instance.ZeroTimeCounters();
        }

        MoveHandle();
    }

    public void StartJump()
    {
        PlayerForces.Instance.ApplyJumpImpulse(_jumpScale * Vector2.up);

        PlayerComfortJump.Instance.ZeroTimeCounters();

        _isJustJump = true;
    }

    private void CancelJump(InputAction.CallbackContext context)
    {
        if (!PlayerPhysics.Instance.IsFalling)
        {
            PlayerForces.Instance.MultiplyJumpImpulse(_canceledJumpMultiplier);
        }

        PlayerComfortJump.Instance.ZeroTimeCounters(); // чтобы обнулить койот-тайм, иначе двойной прыжок будет

        _isJustJump = false;
    }

    private void MoveHandle() // передвижение (не прыжок)
    {
        Vector2 moveVector = PlayerInput.Instance.inp.Player.Move.ReadValue<Vector2>();

        PlayerForces.Instance.ApplyForce(moveVector * _moveSpeed, ForceMode2D.Force);
    }
}
