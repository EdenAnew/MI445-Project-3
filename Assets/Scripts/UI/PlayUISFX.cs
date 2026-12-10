using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayUISFX : MonoBehaviour
{
    public enum SFX
    {
        sirenFadeInAndOut,
        SwooshUp,
        SwooshDown,
        ClickCartoon,
        ClickDeep,
        ClickNormal
    }
    public SFX sFX;
    string sfxString;

    private void Start()
    {
        switch (sFX)
        {
            case (SFX.sirenFadeInAndOut):
                sfxString = "sirenFade";
                break;
            case (SFX.SwooshUp):
                sfxString = "swooshUp";
                break;
            case (SFX.SwooshDown):
                sfxString = "swooshDown";
                break;
            case (SFX.ClickCartoon):
                sfxString = "clickCartoon";
                break;
            case (SFX.ClickDeep):
                sfxString = "clickDeep";
                break;
            case (SFX.ClickNormal):
                sfxString = "clickNormal";
                break;
        }
    }

    public void PlaySFX()
    {
        AkUnitySoundEngine.PostEvent(sfxString, gameObject);
    }
}
