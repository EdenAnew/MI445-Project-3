using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEnvironmentCheck : MonoBehaviour
{
    public enum Environment
    {
        Outside,
        Inside
    }
    public Environment env;
    public int LPFVal = 0;
    GameObject gameManager;

    [SerializeField] GameObject groundSensorGO;

    private void Awake()
    {
        gameManager = GameObject.FindGameObjectWithTag("GameManager");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("BuildingTrigger")) return;
        AkUnitySoundEngine.SetSwitch("Environment", "Inside", groundSensorGO);
        LPFVal = 1;
        AkUnitySoundEngine.SetRTPCValue("Outside", LPFVal, gameManager);
        env = Environment.Inside;
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("BuildingTrigger")) return;
        AkUnitySoundEngine.SetSwitch("Environment", "Outside", groundSensorGO);
        LPFVal = 0;
        AkUnitySoundEngine.SetRTPCValue("Outside",LPFVal, gameManager);
        env = Environment.Outside;
    }
}
