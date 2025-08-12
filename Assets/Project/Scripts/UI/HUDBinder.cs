using TMPro;
using UnityEngine;
using System.Collections;

public sealed class HUDBinder : MonoBehaviour
{
    [SerializeField] CurrencySystem currency;
    [SerializeField] WaveRunner waveRunner;
    [SerializeField] TMP_Text goldText;
    [SerializeField] TMP_Text waveText; 

    [Header("Toast/Warning")]
    [SerializeField] TMP_Text toastText;                
    [SerializeField, Min(0.3f)] float toastDuration = 1.5f;
    Coroutine toastCR;

    public static HUDBinder Instance { get; private set; }

    void Awake()
    {
        Instance = this;

        if (!currency) currency = FindFirstObjectByType<CurrencySystem>(FindObjectsInactive.Include);
        if (!waveRunner) waveRunner = FindFirstObjectByType<WaveRunner>(FindObjectsInactive.Include);

        if (currency && goldText)
        {
            goldText.text = $"Gold: {currency.Gold}";
            currency.OnGoldChanged.AddListener(g => goldText.text = $"Gold: {g}");
        }

        if (waveRunner && waveText)
        {
            waveText.text = $"Wave: {Mathf.Max(1, waveRunner.CurrentWave)}";
            waveRunner.OnWaveChanged.AddListener(w => waveText.text = $"Wave: {w}");
        }

        if (toastText) toastText.gameObject.SetActive(false);
    }

    public void ShowToast(string message, float duration = -1f)
    {
        if (!toastText) return;

        if (duration <= 0f) duration = toastDuration;
        if (toastCR != null) StopCoroutine(toastCR);
        toastCR = StartCoroutine(ToastCR(message, duration));
    }

    IEnumerator ToastCR(string msg, float dur)
    {
        toastText.text = msg;
        toastText.gameObject.SetActive(true);
        yield return new WaitForSecondsRealtime(dur);
        toastText.gameObject.SetActive(false);
        toastCR = null;
    }
}
