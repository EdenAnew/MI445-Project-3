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

    [SerializeField] GameObject groundSensorGO;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("BuildingTrigger")) return;
        AkUnitySoundEngine.SetSwitch("Environment", "Inside", groundSensorGO);
        env = Environment.Inside;
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("BuildingTrigger")) return;
        AkUnitySoundEngine.SetSwitch("Environment", "Outside", groundSensorGO);
        env = Environment.Outside;
    }
}
