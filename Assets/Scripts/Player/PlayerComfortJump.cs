using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>
/// буфер и койот-тайм прыжка
/// </summary>
public class PlayerComfortJump : MonoBehaviour
{
    public static PlayerComfortJump Instance { get; private set; }

    [SerializeField] private float _bufferTime = 0.08f;
    [SerializeField] private float _coyoteTime = 0.09f;

    private float _bufferTimeCounter;
    public float _coyoteTimeCounter; // jjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjjj

    public bool IsMustJump => _bufferTimeCounter > 0; // хочет прыгнуть
    public bool IsCanJump => _coyoteTimeCounter > 0 || PlayerPhysics.Instance.IsGrounded(); // может прыгнуть

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        PlayerInput.Instance.inp.Player.Jump.started += OnJumpButton;
        PlayerInput.Instance.inp.Player.Jump.canceled += OnJumpButton;

        // PlayerPhysics.Instance.OnJustBeginFalling += OnJustNotIsGrounded;
    }

    private void FixedUpdate()
    {
        UpdateBufferTimeCounter();
        UpdateCoyoteTimeCounter();
    }

    private void OnDestroy()
    {
        PlayerInput.Instance.inp.Player.Jump.started -= OnJumpButton;
        PlayerInput.Instance.inp.Player.Jump.canceled -= OnJumpButton;

        // PlayerPhysics.Instance.OnJustBeginFalling -= OnJustNotIsGrounded;
    }

    public void ZeroTimeCounters()
    {
        _bufferTimeCounter = 0;
        _coyoteTimeCounter = 0;
    }

    private void OnJumpButton(InputAction.CallbackContext context) // нажатие кнопки прыжка
    {
        if (context.started)
        {
            _bufferTimeCounter = _bufferTime;
        }
        // else if (context.canceled)
        // {
        //     _bufferTimeCounter = 0;
        // }
    }

    private void UpdateBufferTimeCounter() // уменьшает таймер буфера
    {
        _bufferTimeCounter -= Time.fixedDeltaTime;
    }

    private void UpdateCoyoteTimeCounter() // обновляет таймер койота
    {
        if (PlayerPhysics.Instance.IsGrounded())
        {
            _coyoteTimeCounter = _coyoteTime;
        }
        else
        {
            _coyoteTimeCounter -= Time.fixedDeltaTime;
        }
    }
}
