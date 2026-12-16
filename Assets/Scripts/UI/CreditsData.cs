using UnityEngine;

[CreateAssetMenu(fileName = "CreditsData", menuName = "UI/Credits Data")]
public class CreditsData : ScriptableObject
{
    [Tooltip("One entry per line. Empty entries make blank lines. use <b> to bold sections")]
    [TextArea(1, 3)]
    public string[] lines;
}
