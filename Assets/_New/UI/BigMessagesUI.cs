using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BigMessagesUI : MonoBehaviour
{
    [SerializeField] private TMP_Text messageEntry;
    [SerializeField, Min(0f)] private float entryInterval = 0.5f;
    [SerializeField, Min(0f)] private float displayDuration = 2f;
    [SerializeField, Min(0f)] private float fadeInDuration = 0.2f;
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.3f;

    private readonly List<TMP_Text> _entries = new List<TMP_Text>();
    private CanvasGroup _containerGroup;

    private void Awake()
    {
        if (!TryGetComponent(out _containerGroup))
            _containerGroup = gameObject.AddComponent<CanvasGroup>();

        if (messageEntry != null)
            messageEntry.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        HideEntries();
    }

    public void ShowMessage(LocalizedString[] lines)
    {
        if (!isActiveAndEnabled || messageEntry == null)
            return;

        StopAllCoroutines();
        HideEntries();

        if (lines != null && lines.Length > 0)
            StartCoroutine(ShowEntries(lines));
    }

    private IEnumerator ShowEntries(LocalizedString[] lines)
    {
        _containerGroup.alpha = 1f;

        for (int i = 0; i < lines.Length; i++)
        {
            if (i > 0 && entryInterval > 0f)
                yield return new WaitForSecondsRealtime(entryInterval);

            if (i == _entries.Count)
                _entries.Add(Instantiate(messageEntry, messageEntry.transform.parent, false));

            TMP_Text entry = _entries[i];
            if (!entry.TryGetComponent(out CanvasGroup entryGroup))
                entryGroup = entry.gameObject.AddComponent<CanvasGroup>();

            entry.text = lines[i];
            entryGroup.alpha = fadeInDuration > 0f ? 0f : 1f;
            entry.gameObject.SetActive(true);
            if (fadeInDuration > 0f)
                StartCoroutine(Fade(entryGroup, 1f, fadeInDuration));
        }

        float timeBeforeFadeOut = Mathf.Max(displayDuration, fadeInDuration);
        if (timeBeforeFadeOut > 0f)
            yield return new WaitForSecondsRealtime(timeBeforeFadeOut);

        if (fadeOutDuration > 0f)
            yield return Fade(_containerGroup, 0f, fadeOutDuration);

        HideEntries();
    }

    private static IEnumerator Fade(CanvasGroup group, float targetAlpha, float duration)
    {
        float startAlpha = group.alpha;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            yield return null;
            elapsed += Time.unscaledDeltaTime;
            group.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
        }
    }

    private void HideEntries()
    {
        foreach (TMP_Text entry in _entries)
        {
            entry.gameObject.SetActive(false);
        }
    }
}
