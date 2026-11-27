using UnityEngine;

namespace Stay_Home
{
    public class FlickerLight : MonoBehaviour
    {
        [SerializeField] Light lamp; [SerializeField] float min = 0f, max = 1.5f, speed = 12f;
        public bool Active = true; float seed;
        void Awake() => seed = Random.value * 100f;
        void Update() => lamp.intensity = Active
            ? Mathf.Lerp(min, max, Mathf.PerlinNoise(seed, Time.time * speed)) : max;
    }
}