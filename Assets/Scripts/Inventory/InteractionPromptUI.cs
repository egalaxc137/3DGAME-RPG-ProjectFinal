using TMPro;
using UnityEngine;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI promptText;

    private void Awake()
    {
        Show(null);
    }

    public void Show(string message)
    {
        bool hasMessage = !string.IsNullOrEmpty(message);
        promptText.gameObject.SetActive(hasMessage);

        if (hasMessage)
        {
            promptText.text = $"[E] {message}";
        }
    }
}
