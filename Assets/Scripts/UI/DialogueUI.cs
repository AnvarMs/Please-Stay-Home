using TMPro;
using UnityEngine;
using System.Collections;
namespace Stay_Home
{
    public class DialogueUI : MonoBehaviour
    {
        [SerializeField] TMP_Text label; [SerializeField] float charsPerSecond = 40f;
        public IEnumerator Type(string text)
        {
            label.text = text; label.ForceMeshUpdate();
            int total = label.textInfo.characterCount; float shown = 0f;
            label.maxVisibleCharacters = 0;
            while (label.maxVisibleCharacters < total)
            {
                shown += charsPerSecond * Time.deltaTime;
                label.maxVisibleCharacters = Mathf.Min(total, (int)shown);
                yield return null;
            }
        }
        public void Clear() => label.text = "";
    }
}