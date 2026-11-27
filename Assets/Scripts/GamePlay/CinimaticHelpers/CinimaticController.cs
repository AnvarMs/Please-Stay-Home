using System.Collections;
using UnityEngine;
using UnityEngine.Timeline;
namespace Stay_Home
{
    public class CinimaticController : MonoBehaviour
    {
        public static CinimaticController Instance;
       public GameObject timelineAsset;

        float duration = 0f;

        private void Awake()
        {
            if(Instance != null && Instance != this)
            {
                Destroy(this);
            }

            Instance = this;
        }
        public void PlayNewTimeline(GameObject newPlayeble)
        {
            timelineAsset.SetActive(false);
            timelineAsset = newPlayeble;
            timelineAsset.SetActive(true);
            StartCoroutine(StartCinimatic());
        }
       

        IEnumerator StartCinimatic()
        {
            GameManager.Instance.SetState(GameState.Cinematic);

            timelineAsset.SetActive(true);
            duration = (float)timelineAsset.GetComponent<TimelineAsset>().duration;

            yield return new WaitForSeconds(duration);

            GameManager.Instance.SetState(GameState.Gameplay);
            
            timelineAsset.SetActive(false);

        }

    }
}
