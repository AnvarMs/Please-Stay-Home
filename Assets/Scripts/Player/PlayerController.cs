using Stay_Home;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float rotSpeed = 2f;
    public float rotConstrain = 30f;
    public float gravity = -20f;

    [Header("Cutscene")]
    public Transform cutsceneTarget;   // assign the object to focus on
    public float cutsceneMoveSpeed = 1.5f; // slower movement during cutscene

    public Camera mainCamera;

    private PlayerInputAction inputs;
    private CharacterController controller;
    private Vector2 moveInput;
    private Vector2 rotInput;
    private Vector3 velocity;

    private float lookX;  // accumulated pitch (camera)
    private float lookY;  // accumulated yaw (body)

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        inputs = new PlayerInputAction();

        inputs.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputs.Player.Move.canceled += ctx => moveInput = Vector2.zero;
        inputs.Player.Look.performed += ctx => rotInput = ctx.ReadValue<Vector2>();
        inputs.Player.Look.canceled += ctx => rotInput = Vector2.zero;
    }

    private void OnEnable()
    {
        inputs.Enable();
        GameManager.Instance.OnStateChanged += OnStateChange;
    }

    private void OnDisable()
    {
        inputs.Disable();
        GameManager.Instance.OnStateChanged -= OnStateChange;
    }

    private void OnStateChange(GameState newState, GameState oldState)
    {
        Time.timeScale = (newState == GameState.Paused) ? 0f : 1f;

        // Playing: full control
        // Cutscene: allow movement but lock look
        // Paused: fully disabled
        enabled = (newState == GameState.Playing || newState == GameState.Cutscene);
    }

    private void Update()
    {
        if (!enabled) return;

        bool inCutscene = GameManager.Instance.currentState == GameState.Cutscene;
        float currentSpeed = inCutscene ? cutsceneMoveSpeed : speed;

        // Camera-relative movement
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        move = Vector3.ClampMagnitude(move, 1f);

        // Gravity
        velocity.y += gravity * Time.deltaTime;
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;

        Vector3 final = move * currentSpeed + Vector3.up * velocity.y;
        controller.Move(final * Time.deltaTime);
    }

    private void LateUpdate()
    {
        bool inCutscene = GameManager.Instance.currentState == GameState.Cutscene;

        if (inCutscene)
        {
            // Camera focuses on target, smooth lerp
            if (cutsceneTarget != null)
            {
                Vector3 dir = cutsceneTarget.position - mainCamera.transform.position;
                Quaternion targetRot = Quaternion.LookRotation(dir);
                mainCamera.transform.rotation = Quaternion.Slerp(
                    mainCamera.transform.rotation, targetRot, 5f * Time.deltaTime);
            }
        }
        else
        {
            // Free look with pitch constraint
            lookY += rotInput.x * rotSpeed;
            lookX -= rotInput.y * rotSpeed;
            lookX = Mathf.Clamp(lookX, -rotConstrain, rotConstrain);

            // Body yaw
            transform.Rotate(0, lookY, 0);
            // Camera pitch
            mainCamera.transform.localEulerAngles = new Vector3(lookX, 0, 0);
        }
    }
}