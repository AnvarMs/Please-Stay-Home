using UnityEngine;
using System.Collections;
namespace Stay_Home {
    public class Cabinet : MonoBehaviour
    {
        [SerializeField] ControlPanelPuzzle puzzle; [SerializeField] CameraRig rig;
        [SerializeField] Transform cabinetView; [SerializeField] Animator anim;
        [SerializeField] KeyPickup key; [SerializeField] float openTime = 1.5f;

        void OnEnable() => puzzle.Solved += OnSolved;
        void OnDisable() => puzzle.Solved -= OnSolved;
        void OnSolved() => StartCoroutine(OpenSequence());

        IEnumerator OpenSequence()
        {
            GameManager.Instance.SetState(GameState.Cinematic);   // panel view blends straight to the cabinet
            rig.FocusOn(cabinetView, 0.8f);
            yield return new WaitUntil(() => !rig.IsBlending);
            anim.SetTrigger("Open");
            yield return new WaitForSeconds(openTime);
            key.CanInteract = true;
            rig.ReturnToPlayer(0.8f);
            yield return new WaitUntil(() => !rig.IsBlending);
            GameManager.Instance.SetState(GameState.Gameplay);
        }
    }

  
}

