using UnityEngine;
namespace Stay_Home
{
    public class DialogueLook : MonoBehaviour
    {
        [SerializeField] CameraRig rig; [SerializeField] Transform anchor;   // framed on the NPC
        [SerializeField] float maxYaw = 15f, maxPitch = 8f, sens = 0.05f, returnDelay = 0.3f, returnTime = 0.4f;
        Quaternion baseRot; float yaw, pitch, yawV, pitchV, idle; bool active; PlayerInputAction inputs;
        void Awake() => inputs = new PlayerInputAction();
        
        void OnEnable() => inputs.Enable();
        void OnDisable() => inputs.Disable();

        public void Begin() 
        { 
            baseRot = anchor.rotation; yaw = pitch = idle = 0f; active = true; rig.FocusOn(anchor, 0.8f);
            
          
        }

        public void ChangeAnchor(Transform t)
        {
            anchor = t;
            Begin();
        }
        public void End() 
        { 
            active = false; rig.ReturnToPlayer(0.8f);
            this.enabled = false;
        }

        void Update()
        {
            if (!active) return;
            Vector2 d = inputs.Player.Look.ReadValue<Vector2>();
            if (d.sqrMagnitude > 0.01f)
            {
                idle = 0f; yawV = pitchV = 0f;
                yaw = Mathf.Clamp(yaw + d.x * sens, -maxYaw, maxYaw);
                pitch = Mathf.Clamp(pitch - d.y * sens, -maxPitch, maxPitch);
            }
            else if ((idle += Time.deltaTime) > returnDelay)
            {
                yaw = Mathf.SmoothDampAngle(yaw, 0f, ref yawV, returnTime);
                pitch = Mathf.SmoothDampAngle(pitch, 0f, ref pitchV, returnTime);
            }
            anchor.rotation = baseRot * Quaternion.Euler(pitch, yaw, 0f);
        }
    }
}