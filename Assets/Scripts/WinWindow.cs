using UnityEngine;
using UnityEngine.UI;

public class WinWindow : MonoBehaviour
{
    [SerializeField] private LabelWithDecorator label;
    [SerializeField] private Button restartButton;

    private void Awake()
    {
        Events.OnEndGame += Show;
        restartButton.onClick.AddListener(Restart);

        Hide();
    }

    public void Show(string winnerName)
    {
        gameObject.SetActive(true);
        label.SetText(winnerName);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Restart()
    {
        Hide();
        Events.OnRestartGame?.Invoke();
    }
}
