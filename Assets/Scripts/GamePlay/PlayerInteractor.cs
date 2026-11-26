
using UnityEngine;

namespace Stay_Home
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] Transform eye;            // the gameplay anchor
        [SerializeField] float range = 2.5f;
        public Inventory Inventory { get; } = new();
        PlayerInputAction inputs; IInteractable current;

        private Vector3 hitPos;
        void Awake() => inputs = new PlayerInputAction();
        void OnEnable() => inputs.Enable();
        void OnDisable() => inputs.Disable();

        void Update()
        {
            current = null;
            if (GameManager.Instance.State != GameState.Gameplay) return;
            if (Physics.Raycast(eye.position, eye.forward, out var hit, range))
            {
                hitPos = hit.point;
                var i = hit.collider.GetComponent<IInteractable>();

                if (i != null && i.CanInteract) current = i;
            }
            // show current?.Prompt in your UI
            if (current != null && inputs.Player.Interact.WasPressedThisFrame()) current.Interact(this);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;           
            Gizmos.DrawLine(eye.position, hitPos);
        }
    }
}