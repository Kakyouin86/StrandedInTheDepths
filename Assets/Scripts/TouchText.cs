using TMPro;
using UnityEngine;

/// <summary>(2026-12-25 #TOUCH1) A text that names keys says something else when the game is played with fingers.</summary>
[RequireComponent(typeof(TMP_Text))]
public class TouchText : MonoBehaviour
{
    [Tooltip("The words about the keys, as they are in the text.")]
    public string keysWords;
    [Tooltip("What they say when the game is played with fingers.")]
    public string fingersWords;

    private void Start()
    {
        TMP_Text text = GetComponent<TMP_Text>();
        if (TouchRocket.InUse && !string.IsNullOrEmpty(keysWords))
            text.text = text.text.Replace(keysWords, fingersWords);
    }
}
