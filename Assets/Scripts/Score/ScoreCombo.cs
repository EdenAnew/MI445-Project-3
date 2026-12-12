using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreCombo : MonoBehaviour
{
    public float comboTimer = 2.5f;
    public int currentCombo = 0;
    float timer;

    private void OnEnable()
    {
        ScoreManager.OnScoreChanged += ScoreChange;
    }
    private void OnDisable()
    {
        ScoreManager.OnScoreChanged -= ScoreChange;
    }

    private void Update()
    {
        if (currentCombo == 0) return;

        timer -= Time.deltaTime;
        if (timer <= 0f) EndCombo();
    }

    void ScoreChange(int score)
    {
        currentCombo++;
        timer = comboTimer;

        AkUnitySoundEngine.SetRTPCValue("comboLevel", currentCombo - 1);
        AkUnitySoundEngine.PostEvent("score", gameObject);
    }

    void EndCombo()
    {
        currentCombo = 0;
        AkUnitySoundEngine.SetRTPCValue("comboLevel", currentCombo);
    }
}
