using UnityEngine;

namespace Stay_Home
{
    public class PuzzleButton : MonoBehaviour
    {
        public Transform hover, contact;           // empty children above/at the button surface
        [SerializeField] Animator anim; [SerializeField] EmissiveLight topLight;
        public bool IsPressed { get; private set; }
        public void SetPressed(bool v) { IsPressed = v; anim.SetBool("Pressed", v); if (v) topLight.On(); }
    }
}
