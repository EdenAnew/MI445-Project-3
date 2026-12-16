using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadBank : MonoBehaviour
{
    private void Awake()
    {
        AkUnitySoundEngine.LoadBank("SoundBank", out uint bankID);
        AkUnitySoundEngine.LoadBank("Ambience", out uint ambienceID);
        AkUnitySoundEngine.LoadBank("Props", out uint propID);
    }
}
