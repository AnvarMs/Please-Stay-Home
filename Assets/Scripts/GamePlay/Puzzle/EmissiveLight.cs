using UnityEngine;
using System.Collections;

namespace Stay_Home
{
    public class EmissiveLight : MonoBehaviour
    {
        [SerializeField] Renderer rend; [SerializeField] Color color = Color.yellow;
        [SerializeField] float intensity = 3f, fadeTime = 0.25f;
        static readonly int Emission = Shader.PropertyToID("_EmissionColor");
        void Awake() { rend.material.EnableKeyword("_EMISSION"); rend.material.SetColor(Emission, Color.black); }
        public void On() => StartCoroutine(Fade());
        IEnumerator Fade()
        {
            for (float t = 0; t < 1f; t += Time.deltaTime / fadeTime)
            { rend.material.SetColor(Emission, color * (intensity * t)); yield return null; }
            rend.material.SetColor(Emission, color * intensity);
        }
    }
}
