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
        [SerializeField] private InteractionPromptUI promptUI;
        private PuzzleButton hoveredButton;
        PlayerInteractor interactor;
        public event Action Solved;
        bool active, busy, done;

        public string Prompt => "Use panel";
        public bool CanInteract => !done;

        public void Interact(PlayerInteractor who)
        {
            interactor = who;
            active = true;
            GameManager.Instance.SetState(GameState.Puzzle);
            rig.FocusOn(puzzleView, 0.7f);
            interactor.GetComponent<CharacterController>().enabled = false;
             
        }



       

        void Update()
        {
            if (!active || busy || rig.IsBlending)
            {
                hoveredButton = null;
                
                return;
            }

            hoveredButton = null;

            var ray = cam.ScreenPointToRay(
                Mouse.current.position.ReadValue()
            );

            if (Physics.Raycast(ray, out var hit, 5f))
            {
                var b = hit.collider.GetComponentInParent<PuzzleButton>();

                if (b != null && !b.IsPressed)
                    hoveredButton = b;
            }

            if (hoveredButton != null)
            {
                promptUI.Show("PRESS TO ACTIVATE");

                if (Mouse.current.leftButton.wasPressedThisFrame)
                {
                    promptUI.Hide();
                    StartCoroutine(Press(hoveredButton));
                }
            }
            else
            {
                promptUI.Hide();
            }
        }



        IEnumerator Press(PuzzleButton b)
        {
            busy = true;

            // Move hand towards button
            yield return hand.Engage(b.hover);

            // Finger touches and presses button
            yield return hand.MoveTo(b.contact, 0.12f);

            b.SetPressed(true);

            // Pull hand back slightly
            yield return hand.MoveTo(b.hover, 0.12f);

            // Return hand to resting position
            yield return hand.Release();

            busy = false;

            if (buttons.All(x => x.IsPressed))
            {
                done = true;
                active = false;

                Solved?.Invoke();

                interactor.GetComponent<CharacterController>().enabled = true;
            }
        }
    }
}