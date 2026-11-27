using TMPro;
using UnityEngine;

namespace Stay_Home
{
    public class InteractionPromptUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private TMP_Text promptText;

        [Header("Animation")]
        [SerializeField] private float fadeSpeed = 8f;

        private bool isVisible;

        private void Update()
        {
            float targetAlpha = isVisible ? 1f : 0f;

            canvasGroup.alpha = Mathf.MoveTowards(
                canvasGroup.alpha,
                targetAlpha,
                fadeSpeed * Time.deltaTime
            );
        }

        public void Show(string prompt)
        {
            promptText.text = prompt;
            isVisible = true;
        }

        public void Hide()
        {
            isVisible = false;
        }
    }
}
