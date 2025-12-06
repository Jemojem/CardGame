using TMPro;
using UnityEngine;

public class TurnView : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI nameLabel;

    public void OnTurnChange(string name)
    {
        nameLabel.text = name;
    }
}
