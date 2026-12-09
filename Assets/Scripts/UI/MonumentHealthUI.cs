using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MonumentHealthUI : MonoBehaviour
{
    [SerializeField]
    private Health health;

    [SerializeField]
    [Tooltip("The text UI we want to display")]
    private TextMeshProUGUI healthText;

    [SerializeField]
    [Tooltip("The slider/healthbar we want to display")]
    private Slider healthBar;

    int startingAmount = 0;
    // Start is called before the first frame update
    void Start()
    {
        startingAmount = health.GetStartingHealth();
        healthText.text = FormatHealthText(startingAmount);
        healthBar.maxValue = startingAmount;
        healthBar.value = startingAmount;
    }

    public void HandleHealthChange(int health)
    {
        healthText.text = FormatHealthText(health);
        healthBar.value = health;
    }

    string FormatHealthText(int health)
    {
        return health + " / " + startingAmount;
    }
}
