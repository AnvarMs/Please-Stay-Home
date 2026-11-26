using UnityEngine;
namespace Stay_Home
{
    public class KeyPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] string keyId = "DoorKey";
        public string Prompt => "Take key";
        public bool CanInteract { get; set; }
        public void Interact(PlayerInteractor who) { who.Inventory.Add(keyId); gameObject.SetActive(false); }
    }
}

