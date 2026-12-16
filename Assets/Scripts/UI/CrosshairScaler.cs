using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CrosshairScaler : MonoBehaviour
{
    [Tooltip("Crosshair scale when an interactable is targeted")]
    [SerializeField] private float hoverScale = 1.5f;

    [Tooltip("How fast the crosshair grows/shrinks")]
    [SerializeField] private float lerpSpeed = 15f;

    private bool lookingAtInteractable = false;

    void Update()
    {
        Vector3 target = Vector3.one * (lookingAtInteractable ? hoverScale : 1f);
        transform.localScale = Vector3.Lerp(transform.localScale, target, lerpSpeed * Time.unscaledDeltaTime);

        lookingAtInteractable = false;
    }

    void ScaleCrosshair()
    {
        lookingAtInteractable = true;        
    }

    private void OnEnable()
    {
        PlayerInteractor.onViewInteractable += ScaleCrosshair;
    }

    private void OnDisable()
    {
        PlayerInteractor.onViewInteractable -= ScaleCrosshair;
    }
}
