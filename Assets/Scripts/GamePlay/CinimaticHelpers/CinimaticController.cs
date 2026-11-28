using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;
namespace Stay_Home
{
    public class CinimaticController : MonoBehaviour
    {
        public static CinimaticController Instance;
        private PlayableDirector director;
       public GameObject timelineAsset;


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
            director = timelineAsset.GetComponent<PlayableDirector>();
            StartCoroutine(StartCinematic());
        }


        

      public  IEnumerator StartCinematic()
        {
            GameManager.Instance.SetState(GameState.Cinematic);

            director.gameObject.SetActive(true);

            director.Play();

            double duration = director.duration;

            yield return new WaitForSeconds((float)duration);

            GameManager.Instance.SetState(GameState.Gameplay);

            director.gameObject.SetActive(false);
        }

    }
}
