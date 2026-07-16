using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class PlayerInput : MonoBehaviour
{
    public static PlayerInput Instance { get; private set; }

    public InputSystem inp;

    private void Awake()
    {
        Instance = this;

        inp = new InputSystem();
    }

    private void OnEnable()
    {
        inp.Player.Enable();
    }

    private void OnDisable()
    {
        inp.Player.Disable();
    }
}
