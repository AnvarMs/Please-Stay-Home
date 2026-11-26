using UnityEngine;
namespace Stay_Home{
    public class CameraRig : MonoBehaviour
    {
        [SerializeField] Transform cam, gameplayAnchor;
        [SerializeField] AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1);

        Transform target; Vector3 startPos; Quaternion startRot;
        float elapsed = 1f, duration = 1f;
        public bool IsBlending => elapsed < duration;

        void Start() => Snap(gameplayAnchor);
        public void Snap(Transform t) { target = t; elapsed = duration = 1f; }
        public void ReturnToPlayer(float time = 0.8f) => FocusOn(gameplayAnchor, time);

        public void FocusOn(Transform t, float time = 0.8f)
        {
            target = t; startPos = cam.position; startRot = cam.rotation;
            elapsed = 0f; duration = Mathf.Max(0.0001f, time);
        }

        void LateUpdate()   // after PlayerLook has rotated the anchor
        {
            elapsed += Time.deltaTime;
            float k = ease.Evaluate(Mathf.Clamp01(elapsed / duration));
            cam.SetPositionAndRotation(Vector3.Lerp(startPos, target.position, k),
                                       Quaternion.Slerp(startRot, target.rotation, k));
        }
    }
}