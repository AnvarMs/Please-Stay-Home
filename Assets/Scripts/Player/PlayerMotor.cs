using UnityEngine;
namespace Stay_Home{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        [SerializeField] float speed = 4f, gravity = -20f;
        CharacterController cc; float vy;
        void Awake() => cc = GetComponent<CharacterController>();

        public void Move(Vector2 input)
        {
            Vector3 dir = Vector3.ClampMagnitude(transform.right * input.x + transform.forward * input.y, 1f);
            if (cc.isGrounded && vy < 0f) vy = -2f;   // check BEFORE adding gravity
            vy += gravity * Time.deltaTime;
            cc.Move((dir * speed + Vector3.up * vy) * Time.deltaTime);
        }
    }
}