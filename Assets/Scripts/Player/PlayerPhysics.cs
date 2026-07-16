using UnityEngine;

public class PlayerPhysics : MonoBehaviour
{
    public static PlayerPhysics Instance { get; private set; }

    private Rigidbody2D rb;

    private void Awake()
    {
        Instance = this;

        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        UpdatePhysics();
    }

    public bool IsFalling() // движется ли вниз
    {
        return false;
    }

    private void UpdatePhysics() // скорость игрока и гравитация
    {
        // гравитация
        PlayerForces.Instance.ApplyForce(100 * Vector2.down, ForceMode2D.Force);

        // применение сил
        rb.linearVelocity = PlayerForces.Instance.totalForce * 10;

        // затухание
        PlayerForces.Instance.DecayImpulses();

        // обнуление чтобы не накапливалось
        PlayerForces.Instance.ZeroForce();
    }
}
