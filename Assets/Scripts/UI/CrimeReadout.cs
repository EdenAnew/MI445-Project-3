using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using TMPro;

/// <summary>
/// Shows a feed of recent crimes ("Crime Name: +9,999") in a vertical layout group,
/// newest on top. Lines fade after a while or when pushed out by newer ones.
/// </summary>
public class CrimeReadout : MonoBehaviour
{
    [Tooltip("The CrimeReadoutLine prefab spawned for each crime. TMP text can be on the root or any child.")]
    [SerializeField] GameObject linePrefab;
    [Tooltip("Seconds a line stays before fading out")]
    [SerializeField] float lifetime = 5f;
    [Tooltip("Seconds a line takes to fade out")]
    [SerializeField] float fadeDuration = 0.25f;
    [Tooltip("Max lines shown at once; the oldest fades when exceeded")]
    [SerializeField] int maxLines = 5;

    // Newest at index 0. Lines are removed from here as soon as they start fading.
    readonly List<CanvasGroup> lines = new List<CanvasGroup>();

    private void OnEnable()
    {
        Scorable.OnScored += AddLine;
    }

    private void OnDisable()
    {
        Scorable.OnScored -= AddLine;
    }

    void AddLine(ScoreInfo info)
    {
        if (!info.crime || linePrefab == null) return;

        GameObject lineObj = Instantiate(linePrefab, transform);
        lineObj.transform.SetAsFirstSibling();

        TextMeshProUGUI text = lineObj.GetComponentInChildren<TextMeshProUGUI>();
        if (text != null)
            text.text = info.description + ": +" + info.points.ToString("N0", CultureInfo.InvariantCulture);

        // CanvasGroup fades the whole line, whatever it's made of
        CanvasGroup line = lineObj.GetComponent<CanvasGroup>();
        if (line == null) line = lineObj.AddComponent<CanvasGroup>();

        lines.Insert(0, line);
        StartCoroutine(LifetimeRoutine(line));

        while (lines.Count > maxLines)
            StartFade(lines[lines.Count - 1]);
    }

    IEnumerator LifetimeRoutine(CanvasGroup line)
    {
        yield return new WaitForSeconds(lifetime);
        if (lines.Contains(line)) StartFade(line);
    }

    void StartFade(CanvasGroup line)
    {
        lines.Remove(line);
        StartCoroutine(FadeRoutine(line));
    }

    IEnumerator FadeRoutine(CanvasGroup line)
    {
        float t = 0f;
        while (t < fadeDuration && line != null)
        {
            t += Time.deltaTime;
            line.alpha = 1f - t / fadeDuration;
            yield return null;
        }
        if (line != null) Destroy(line.gameObject);
    }
}
