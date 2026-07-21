using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class PlayerPhysics : MonoBehaviour
{
    private const string PLATFORM_TAG = "Platform";

    public static PlayerPhysics Instance { get; private set; }

    [SerializeField] private float _gravityScale;
    [SerializeField] private float _gravityAccelerationMultiplier = 1f;

    private float _currentGravity;
    private bool _wasGrounded; /// в прошлом шаге <see cref="IsGrounded"/> было true
    private bool _wasFaling; /// в прошлом шаге <see cref="IsFalling"/> было true

    private BoxCollider2D col;
    private Rigidbody2D rb;

    public bool IsFalling => rb.linearVelocityY < -0.1f;

    public Action OnJustBeginFalling; // в прошлом шаге симуляции был на земле, а в этом нет

    private void Awake()
    {
        Instance = this;

        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<BoxCollider2D>();
    }

    public bool IsGrounded()
    {
        RaycastHit2D hit1 = Physics2D.Raycast(new Vector3(col.bounds.min.x, col.bounds.min.y - 0.01f, col.bounds.min.z), Vector2.down, 0.01f);
        RaycastHit2D hit2 = Physics2D.Raycast(new Vector3(col.bounds.min.x + col.size.x * 0.25f, col.bounds.min.y - 0.01f, col.bounds.min.z), Vector2.down, 0.01f);
        RaycastHit2D hit3 = Physics2D.Raycast(new Vector3(col.bounds.min.x + col.size.x * 0.5f, col.bounds.min.y - 0.01f, col.bounds.min.z), Vector2.down, 0.01f);
        RaycastHit2D hit4 = Physics2D.Raycast(new Vector3(col.bounds.min.x + col.size.x * 0.75f, col.bounds.min.y - 0.01f, col.bounds.min.z), Vector2.down, 0.01f);
        RaycastHit2D hit5 = Physics2D.Raycast(new Vector3(col.bounds.min.x + col.size.x, col.bounds.min.y - 0.01f, col.bounds.min.z), Vector2.down, 0.01f);

        Debug.DrawRay(new Vector3(col.bounds.min.x, col.bounds.min.y - 0.01f, col.bounds.min.z), Vector2.down * 0.01f, Color.red);

        bool isGrounded = false;

        if (hit1.collider != null && hit1.collider.gameObject.CompareTag(PLATFORM_TAG))
        {
            isGrounded = true;
        }
        else if (hit2.collider != null && hit2.collider.gameObject.CompareTag(PLATFORM_TAG))
        {
            isGrounded = true;
        }
        else if (hit3.collider != null && hit3.collider.gameObject.CompareTag(PLATFORM_TAG))
        {
            isGrounded = true;
        }
        else if (hit4.collider != null && hit4.collider.gameObject.CompareTag(PLATFORM_TAG))
        {
            isGrounded = true;
        }
        else if (hit5.collider != null && hit5.collider.gameObject.CompareTag(PLATFORM_TAG))
        {
            isGrounded = true;
        }

        return isGrounded;
    }

    private void FixedUpdate()
    {
        UpdatePhysics();

        // HandleWasGrounded();
        // UpdateWasGrounded();



        // if (IsGrounded())
        // {
        //     Debug.Log("GROUNDED");
        // }
    }

    private void UpdatePhysics() // скорость игрока и гравитация
    {
        // гравитация
        if (IsFalling) // TODO: переработать. возможно будут проблемы с ветрами вверх
        {
            _currentGravity += _gravityScale * Time.fixedDeltaTime * _gravityAccelerationMultiplier;
        }
        else
        {
            _currentGravity = _gravityScale;
        }

        PlayerForces.Instance.ApplyForce(_currentGravity * Vector2.down, ForceMode2D.Force);

        // применение сил
        rb.linearVelocity = PlayerForces.Instance.totalForce * 10; // * 10 чтобы не вводить большие числа

        // затухание
        PlayerForces.Instance.DecayImpulses();

        // обнуление чтобы не накапливалось
        PlayerForces.Instance.ZeroForce();
    }

    // private void HandleWasGrounded() /// обрабатывает <see cref="_wasGrounded"/>
    // {
    //     if (_wasGrounded && !IsGrounded())
    //     {
    //         OnJustBeginFalling?.Invoke();
    //     }
    // }

    // private void UpdateWasGrounded() /// обновляет <see cref="_wasGrounded"/>
    // {
    //     if (IsGrounded())
    //     {
    //         _wasGrounded = true;
    //     }
    //     else
    //     {
    //         _wasGrounded = false;
    //     }
    // }

    // private void UpdateWasFalling() /// обновляет <see cref="_wasGrounded"/>
    // {
    //     if (IsFalling)
    //     {
    //         _wasFaling = true;
    //     }
    //     else
    //     {
    //         _wasFaling = false;
    //     }
    // }
}
