using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[DisallowMultipleComponent]
public sealed class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance;

    [SerializeField] GameObject panel;
    [SerializeField] Text messageText;

    void Awake()
    {
        Instance = this;
        SetupCanvas();
        StretchPanel();
    }

    void SetupCanvas()
    {
        var canvas = GetComponentInParent<Canvas>();
        if (canvas)
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 1000; 
        }
    }
    void StretchPanel()
    {
        if (panel && panel.TryGetComponent(out RectTransform rt))
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }

    public void Lose(string reason) => Show($"KAYBETTÝNÝZ\n{reason}");
    public void Win(string reason) => Show($"KAZANDINIZ\n{reason}");

    void Show(string message) => StartCoroutine(ShowWithDelay(message));

    IEnumerator ShowWithDelay(string message)
    {
        yield return new WaitForSecondsRealtime(1f);

        if (panel) panel.SetActive(true);
        if (messageText) messageText.text = message;

        Time.timeScale = 0f;
    }
}
