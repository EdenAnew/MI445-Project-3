using UnityEngine;

public class CrosshairScaler : MonoBehaviour
{
    [Tooltip("The player's PlayerInteractor")]
    [SerializeField] private PlayerInteractor interactor;

    [Tooltip("Crosshair scale when an interactable is targeted")]
    [SerializeField] private float hoverScale = 1.5f;

    [Tooltip("How fast the crosshair grows/shrinks")]
    [SerializeField] private float lerpSpeed = 15f;

    void Update()
    {
        Vector3 target = Vector3.one * (interactor.LookingAtInteractable ? hoverScale : 1f);
        transform.localScale = Vector3.Lerp(transform.localScale, target, lerpSpeed * Time.unscaledDeltaTime);
    }
}
