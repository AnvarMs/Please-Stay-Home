using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Stay_Home
{
    public class ControlPanelPuzzle : MonoBehaviour, IInteractable
    {
        [SerializeField] CameraRig rig; [SerializeField] Camera cam;
        [SerializeField] Transform puzzleView; [SerializeField] HandReach hand;
        [SerializeField] PuzzleButton[] buttons;
        public event Action Solved;
        bool active, busy, done;

        public string Prompt => "Use panel";
        public bool CanInteract => !done;

        public void Interact(PlayerInteractor who)
        {
            active = true;
            GameManager.Instance.SetState(GameState.Puzzle);
            rig.FocusOn(puzzleView, 0.7f);
        }

        void Update()
        {
            if (!active || busy || rig.IsBlending) return;
            if (!Mouse.current.leftButton.wasPressedThisFrame) return;
            var ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out var hit, 5f))
            {
                var b = hit.collider.GetComponentInParent<PuzzleButton>();
                if (b != null && !b.IsPressed) StartCoroutine(Press(b));
            }
        }

        IEnumerator Press(PuzzleButton b)
        {
            busy = true;
            yield return hand.Engage(b.hover);        // reach
            yield return hand.MoveTo(b.contact, 0.12f);
            b.SetPressed(true);                       // button down + its light on
            yield return hand.MoveTo(b.hover, 0.12f);
            yield return hand.Release();
            busy = false;
            if (buttons.All(x => x.IsPressed)) { done = true; active = false; Solved?.Invoke(); }
        }
    }
}