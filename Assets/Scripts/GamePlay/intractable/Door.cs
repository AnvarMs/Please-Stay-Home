using UnityEngine;
using System.Collections;
namespace Stay_Home
{
    public class Door : MonoBehaviour, IInteractable
    {
        public enum DoorState { Locked, Unlocking, Closed, Opening, Open, Closing }
        [SerializeField] string requiredKey = "DoorKey";
        [SerializeField] Animator doorAnim, lockAnim;
        [SerializeField] HandReach hand; [SerializeField] Transform handle;
        [SerializeField] float unlockTime = 1.2f, swingTime = 1f;

        public DoorState State { get; private set; } = DoorState.Locked;
        public string Prompt => State switch { DoorState.Locked => "Unlock", DoorState.Closed => "Open", DoorState.Open => "Close", _ => "" };
        public bool CanInteract => State is DoorState.Locked or DoorState.Closed or DoorState.Open;

        public void Interact(PlayerInteractor who)
        {
            if (State == DoorState.Locked) { if (who.Inventory.Has(requiredKey)) StartCoroutine(Unlock()); }
            else StartCoroutine(Swing(State == DoorState.Closed));
        }

        IEnumerator Unlock()
        {
            State = DoorState.Unlocking;
            lockAnim.SetTrigger("Unlock");            // key goes in and turns, no hand
            yield return new WaitForSeconds(unlockTime);
            State = DoorState.Closed;
        }

        IEnumerator Swing(bool open)
        {
            State = open ? DoorState.Opening : DoorState.Closing;
            yield return hand.Engage(handle);         // hand enters view, sticks to the handle
            doorAnim.SetBool("Open", open);
            yield return new WaitForSeconds(swingTime);
            yield return hand.Release();
            State = open ? DoorState.Open : DoorState.Closed;
        }
    }
}
