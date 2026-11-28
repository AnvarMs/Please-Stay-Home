using UnityEngine;
using System.Collections;

namespace Stay_Home
{
    public class NpcDialogue : MonoBehaviour, IInteractable
    {
        [SerializeField] string[] lines;               // or a ScriptableObject
        [SerializeField] DialogueUI ui; [SerializeField] Animator anim;
        [SerializeField] Door exitDoor; [SerializeField] DialogueLook dialogueLook;
        public Collider npcCollider;
        public GameObject endCinematic;
        public Transform endSceneAnchor;
        public string Prompt => "Talk";
        public bool CanInteract { get; private set; } = true;
        public void Interact(PlayerInteractor who) {

           npcCollider.enabled = false;
            dialogueLook.enabled = true;
            dialogueLook.Begin();
            StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            CanInteract = false;
            GameManager.Instance.SetState(GameState.Dialogue);
            anim.SetTrigger("Talking");          // looping clip
            foreach (var line in lines) { yield return ui.Type(line); yield return new WaitForSeconds(1.2f); }
            ui.Clear();
            anim.SetTrigger("Disappointed");
            yield return WaitForState("Disappointed");

            
            GameManager.Instance.SetState(GameState.Cinematic);
            dialogueLook.ChangeAnchor(endSceneAnchor);
            dialogueLook.Begin();
            npcCollider.enabled = true;
            CinimaticController.Instance.PlayNewTimeline(endCinematic);
            
            
            
        }

        IEnumerator WaitForState(string name)
        {
            yield return null;                                    // let the Animator enter the state
            while (anim.GetCurrentAnimatorStateInfo(0).IsName(name) &&
                   anim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f) yield return null;
        }
    }
}
