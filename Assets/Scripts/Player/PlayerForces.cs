using System;
using UnityEngine;

/// <summary>
/// хранит силы и их методы
/// </summary>
public class PlayerForces : MonoBehaviour
{
    public static PlayerForces Instance { get; private set; }

    [SerializeField] private float _impulseDecayVelocity = 0.5f;
    [SerializeField] private float _jumpDecayVelocity = 0.5f;
    [SerializeField] private float _fastJumpDecayVelocity = 0.8f;

    private Vector2 _force;
    private Vector2 _impulse;
    private Vector2 _jumpImpulse;

    public Vector2 totalForce => _force + _impulse + _jumpImpulse;

    private void Awake()
    {
        Instance = this;
    }

    public void ApplyForce(Vector2 force, ForceMode2D forceMode) // увеличивает силу или импульс
    {
        switch (forceMode)
        {
            case ForceMode2D.Force:
                _force += force * Time.fixedDeltaTime;
                break;

            case ForceMode2D.Impulse:
                _impulse += force;
                break;
        }
    }

    public void ApplyJumpImpulse(Vector2 impulse) // увеличивает импульс прыжка
    {
        _jumpImpulse += impulse;
    }

    public void MultiplyJumpImpulse(float multiplyer) // умножает импульс прыжка
    {
        _jumpImpulse *= multiplyer;
    }

    public void ZeroForce()
    {
        _force = Vector2.zero;
    }


    public void DecayImpulses() // затухание импульсов и прыжка
    {
        // затухание обычных импульсов
        _impulse = Vector2.Lerp(_impulse, Vector2.zero, _impulseDecayVelocity);

        // затухание импульса прыжка
        if (!PlayerPhysics.Instance.IsFalling)
        {
            _jumpImpulse = Vector2.Lerp(_jumpImpulse, Vector2.zero, _jumpDecayVelocity);
        }
        else
        {
            _jumpImpulse = Vector2.Lerp(_jumpImpulse, Vector2.zero, _fastJumpDecayVelocity);
        }
    }
}
