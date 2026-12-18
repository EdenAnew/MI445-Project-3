using System;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Reports when the pointer enters or leaves this element, or when a controller selects or deselects it.
/// Added at runtime by screens that show panels on hover; not meant to be set up by hand.
/// </summary>
public class HoverRelay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    /// <summary>
    /// Raised with true when hovered or selected, false when the pointer leaves or selection moves away.
    /// </summary>
    public event Action<bool> HoverChanged;

    public void OnPointerEnter(PointerEventData eventData) => HoverChanged?.Invoke(true);

    public void OnPointerExit(PointerEventData eventData) => HoverChanged?.Invoke(false);

    public void OnSelect(BaseEventData eventData) => HoverChanged?.Invoke(true);

    public void OnDeselect(BaseEventData eventData) => HoverChanged?.Invoke(false);
}
