using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class FormatTimerText : MonoBehaviour
{
    private TextMeshProUGUI text;
    // Start is called before the first frame update
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        if(double.TryParse(text.text, out double result))
        {
            //translates in game time to text mesh pro to be displayed
            int minutes = Mathf.FloorToInt((int)result / 60f);
            int seconds = Mathf.FloorToInt((int)result % 60f);
            text.text = $"{minutes:00}:{seconds:00}";
        }
    }
}
