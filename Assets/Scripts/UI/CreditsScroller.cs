using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class CreditsScroller : MonoBehaviour
{
    [Tooltip("The credits lines to display.")]
    [SerializeField] private CreditsData credits;

    [Tooltip("Scroll speed in canvas units per second.")]
    [SerializeField] private float speed = 50f;

    [Tooltip("Seconds to wait after Play before scrolling starts.")]
    [SerializeField] private float startDelay = 1f;


    private TextMeshProUGUI text;
    private RectTransform rect;
    private RectTransform mask;
    private bool playing;
    private float delayLeft;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        rect = (RectTransform)transform;
        mask = (RectTransform)transform.parent;

        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(0f, rect.sizeDelta.y);

        text.text = string.Join("\n", credits.lines);
    }

    private void Start()
    {
        // Park below the mask so nothing shows until Play is called.
        ResetPosition();
    }

    // Restarts the credits from just below the mask.
    public void Play()
    {
        ResetPosition();
        delayLeft = startDelay;
        playing = true;
    }

    public void Stop() => playing = false;

    private void ResetPosition()
    {
        rect.sizeDelta = new Vector2(0f, text.preferredHeight);
        rect.anchoredPosition = new Vector2(0f, -mask.rect.height);
    }

    private void Update()
    {
        if (!playing) return;

        if (delayLeft > 0f)
        {
            delayLeft -= Time.unscaledDeltaTime;
            return;
        }

        rect.anchoredPosition += Vector2.up * (speed * Time.unscaledDeltaTime);

        if (rect.anchoredPosition.y >= rect.sizeDelta.y)
            playing = false;
    }
}
