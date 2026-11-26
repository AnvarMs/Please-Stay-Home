
using UnityEngine;

namespace Stay_Home{
    public class PlayerLook : MonoBehaviour
    {
        [SerializeField] Transform body, eye;   // eye = "GameplayAnchor" at eye height
        [SerializeField] float sensitivity = 0.1f, pitchMin = -80f, pitchMax = 80f;
        float yaw, pitch;

        public void Look(Vector2 delta)    // mouse delta: NO deltaTime
        {
            yaw += delta.x * sensitivity;
            pitch = Mathf.Clamp(pitch - delta.y * sensitivity, pitchMin, pitchMax);
            body.localRotation = Quaternion.Euler(0f, yaw, 0f);
            eye.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }

}