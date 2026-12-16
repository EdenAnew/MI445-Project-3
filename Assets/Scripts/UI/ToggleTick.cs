using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

//shows the tick while this button is toggled on
public class ToggleTick : MonoBehaviour
{
    [SerializeField] GameObject tick;
    [SerializeField] bool isOn;

    [Tooltip("Raised with the new state when the player clicks this toggle.")]
    public UnityEvent<bool> onValueChanged = new UnityEvent<bool>();

    public bool IsOn { get { return isOn; } }

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Toggle);
        tick.SetActive(isOn);
    }

    public void SetIsOn(bool value, bool notify = true)
    {
        isOn = value;
        if (tick != null)
            tick.SetActive(isOn);
        if (notify)
            onValueChanged.Invoke(isOn);
    }

    void Toggle()
    {
        SetIsOn(!isOn);
    }
}
