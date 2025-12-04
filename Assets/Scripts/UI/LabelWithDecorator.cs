using TMPro;
using UnityEngine;

public class LabelWithDecorator : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label;

    [Tooltip("Write '_' where should be changing word")]
    [SerializeField] private string message;

    public void SetText(string text)
    {
        string formatedText = message.Replace("_", text);

        label.text = formatedText;
    }
}
