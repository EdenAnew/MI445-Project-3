using TMPro;
using UnityEngine;

/// <summary>
/// One challenge row: its description and an image shown only when completed.
/// </summary>
public class ChallengeRowUI : MonoBehaviour
{
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] GameObject completeImage;

    public void Set(Challenge challenge, bool completed)
    {
        descriptionText.text = challenge.DescriptionText;
        completeImage.SetActive(completed);
    }
}
