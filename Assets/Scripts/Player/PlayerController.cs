
using UnityEngine;

namespace Stay_Home
{
    public class PlayerController : MonoBehaviour   // only orchestrates
    {
        [SerializeField] PlayerMotor motor; [SerializeField] PlayerLook look;
        PlayerInputAction inputs;
        void Awake() => inputs = new PlayerInputAction();
        void OnEnable() => inputs.Enable();
        void OnDisable() => inputs.Disable();

        void Update()
        {
            if (GameManager.Instance.State != GameState.Gameplay) return;
            motor.Move(inputs.Player.Move.ReadValue<Vector2>());
            look.Look(inputs.Player.Look.ReadValue<Vector2>());
        }
    }
}